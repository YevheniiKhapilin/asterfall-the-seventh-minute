# Mac fly-through | current

1920x1080 Apple M4, Medium, uncapped, VSync off. Launch to first rendered title frame took about 1.87 s. Peak sampled process RSS was 484.7 MiB.

| Scene | Frames | Mean FPS | 1% low FPS | Mean ms | Construction ms | Managed bytes/frame |
|---|---:|---:|---:|---:|---:|---:|
| Islands | 807 | 115.11 | 61.93 | 8.69 | 77.42 | 0 |
| Quay | 1076 | 153.67 | 59.34 | 6.51 | 106.51 | 0 |
| Guardian | 720 | 102.85 | 55.87 | 9.72 | 87.84 | 0 |

Non-development build with a test-only camera path. Each scene warms up for 1.5 s, then runs for 7 s. 1% low uses the reciprocal of the slowest percentile’s mean duration. Construction measures synchronous scene setup. Managed memory counts allocations on the main thread including instrumentation. RSS sampled about every 100 ms.

Islands changed by -160.75 FPS from the original build.

Quay changed by -118.74 FPS from the original build.

Guardian changed by -248.84 FPS from the original build.
