# People and predators of the quay

The Wayfarer carries a brass weight in a grain pouch opposite a short rain mantle. A pale sling runs diagonally across the back. The two uneven hems flex independently to leave the boots visible on a wall. A folded storm hood replaces the wide hat. The four travelling clothes and coat choices keep their existing costs, bonuses and save indices.

| Earlier models | New profiles |
|---|---|
| ![Earlier bodies in profile](art/cast/earlier.png) | ![The hound, Wayfarer and moth in profile](art/cast/profile.png) |

| Preparing to attack | Releasing |
|---|---|
| ![The hound braces and the moth folds its wings](art/cast/fold.png) | ![The jaw opens and the wax wings spread](art/cast/fan.png) |

[Back and split tails](art/cast/back.png) · [Wall walk](art/cast/scale-side.png) · Silhouettes at [160](art/cast/outline160.png), [80](art/cast/outline80.png) and [40](art/cast/outline40.png) pixels per standing capsule.

## What drives the motion

- The body under `Body.art` still uses the traveller’s 1.96 m capsule with radius 0.43 m. The existing stride, support raycasts, leg solver, recoil and stroke clock drive the rig. The pelvis and shoulders counterrotate. A long thrust rolls the arm forward with bounded shoulder travel. The grip follows the forearm. The first-person arms retain their own draw and release timing.
- A Wick Mother carries the light beneath its abdomen. Its split, ragged wax wings fold in anticipation and spread on release. A Toll Hound shifts its chest back into a crouch before it rushes. Its collar carries the prisoner’s bell. The jaw opens on release. Its stride uses measured displacement, gravity-relative paws and two-link joints.
- Only ordinary `foe.moth.0` and `foe.hound.0` use the new rigs. Each has three morphs. The same windup, attack duration, volley selection, sphere collider and host movement govern all of them. Wardens keep their toll and halo rigs. The other 58 entries still use their earlier family shapes.
- The mesh builder uses authored cross sections, UVs and vertex pigment. Its shader distinguishes cloth fibres, scuffed hide, hair, brass, warm skin and wax. All three use opaque surfaces. There is no imported texture atlas or simulated cloth. A shared mesh is built on first use of a coat and crew colour or a creature morph. No gameplay state refers to bones or mesh indices.

## Mac inspection

The player rendered the same seed 71407, quay location, starting weapon and light at 1280×720 and 1920×1080. The turntable uses a separate inspection camera. The two attack views set the existing timers to compare poses without projectiles or particles. The north road and wall use the normal gameplay camera and fixed movement. The turntable is separate from tests of actual combat damage.

| Default outfit or morph | Earlier renderers | Current renderers | Current triangles |
|---|---:|---:|---:|
| Wayfarer with keel knife | 95 | 16 | 10,376 |
| Wick Mother | 40 | 1 | 6,504 |
| Toll Hound | 30 | 1 | 3,946 |

One skinned renderer carries each body. The knife uses the remaining 15 renderers. Renderer counts alone do not measure draw calls or GPU time. During development, swapping several different coat meshes within one diagnostic frame triggered a Unity skinning warning and missing bodies. The study now advances a player frame between changes. All four coat views were present and the capture tool fails on a rendering stop.

The two new road runs used 30, 60 and 120 frame caps in both motion modes. Contact remained at tick 26, with the same 13 stability and 0.85 s recovery. The obstructed route recorded 662 frames and no blocked near-plane corners. The ordinary camera still hides the rig in close view. The original instruction crossed the upper body on the wall. The revised third-person cue sits under the compass. In compressed and first-person views the prompt stays below the reticle.

## Timing and memory

Three 1920×1080 Medium fly-throughs per build on one Apple M4, uncapped with VSync off. Each scene warms up for 1.5 s and runs for seven seconds. Figures show median mean FPS, the three 1% lows, median 95th percentile frame time and maximum sampled process RSS over the three whole launches. The 1% low is the reciprocal of the mean of the slowest percentile of frames.

| Scene | Build | FPS | 1% lows | p95 ms | Peak MiB |
|---|---|---:|---|---:|---:|
| Islands | before | 104.45 | 65.84, 58.95, 61.34 | 12.95 | 486.8 |
| Islands | after | 113.14 | 67.86, 64.39, 58.73 | 12.01 | 507.1 |
| Quay | before | 150.82 | 63.40, 60.45, 59.03 | 11.27 | 486.8 |
| Quay | after | 171.09 | 63.17, 73.85, 71.80 | 9.47 | 507.1 |
| Guardian | before | 97.10 | 65.25, 65.21, 68.24 | 13.36 | 486.8 |
| Guardian | after | 107.78 | 73.79, 70.78, 67.50 | 11.85 | 507.1 |

A separate warmed 60 s causeway run at 1920×1080 with the new cast travelled through nine reversals and 8,790 frames. Mean 146.49 FPS, 1% low 86.20 FPS, p95 frame time 9.36 ms, sampled peak RSS 446.3 MiB. Unity’s render counter averaged 2,298 draw calls per frame across the scene. The body update loop including equipment, rig poses, foe animation and projectiles took 0.0560 ms at p95. The current-thread managed allocation counter reported zero bytes across those updates. This is a light route. The measurement excludes asynchronous skinning jobs, render submission, the interface and other threads. A matched earlier draw count and an isolated GPU skinning cost are unavailable.

## Reproduce

From the repository root, run one build or player test at a time. The inspection player uses the game entry point with disposable campaigns. Ordinary play has no inspection camera. The two road passes record gameplay, and the turntable freezes simulation for pose comparisons. Keep a separate copy of the earlier captures before changing model code.

```sh
Tools/build.sh QA
python3 Tools/caststudy.py after --road
python3 Tools/playtest.py
python3 Tools/crewtest.py
python3 Tools/caststudy.py after --minute
for n in 1 2 3; do
    python3 Tools/benchmark.py --report "Logs/Cast/after/perf-$n.md"
    grep 'BENCH P95' Logs/bench-current.log
done
python3 Tools/ferrycrew.py
Tools/build.sh LocalMac
```

The study saves raw captures under `Logs/Cast/after`. The two neutral silhouette sets use the same camera and sizes. Optional views at the quay include props in the foreground. Use the plain backdrop for leg and wing clearance.

## Regression results

The character build passed 725 Unity checks, including the 180 distinct enemy layouts, all 60 attack pairs, gravity, ward, harvest and old-save probes. The local four-player test synchronized equipment, meals and wildlife. Four separate two-player ferry disconnect trials passed 153 checks across host, client and returning client processes, including reopening the disposable saves. The new rigs have no gameplay colliders. There was no human play session.

## Outstanding review

Inspect full weapon sweeps on irregular slopes and the largest coats up close. Check fast quadruped foot slip, head and collar intersections and the readability of silhouettes with human players. The hound currently assumes a local support plane beneath its sphere. Test crowds and distant level of detail before expanding to all families. This run does not establish a sustained frame-rate guarantee, human comprehension, internet connectivity, other platforms or campaign duration.
