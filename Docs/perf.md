# Mac fly-through | current

1920x1080 Apple M4, Medium, uncapped, VSync off. Launch to first rendered title frame took about 0.87 s. Peak sampled process RSS was 556.2 MiB.

| Scene | Frames | Mean FPS | 1% low FPS | Mean ms | Construction ms | Managed bytes/frame |
|---|---:|---:|---:|---:|---:|---:|
| Islands | 3332 | 475.98 | 344.25 | 2.10 | 32.35 | 0 |
| Quay | 3629 | 518.34 | 221.56 | 1.93 | 29.06 | 0 |
| Guardian | 2200 | 314.27 | 232.11 | 3.18 | 28.44 | 0 |

Non-development build with a test-only camera path. Each scene warms up for 1.5 s, then runs for 7 s. 1% low uses the reciprocal of the slowest percentile’s mean duration. Construction measures synchronous scene setup. Managed memory counts allocations on the main thread including instrumentation. RSS sampled about every 100 ms.

Islands changed by +200.12 FPS from the original build.

Quay changed by +245.93 FPS from the original build.

Guardian changed by -37.42 FPS from the original build.
