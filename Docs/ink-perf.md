# Mac fly-through | current

1920x1080 Apple M4, Medium, uncapped, VSync off. Launch to first rendered title frame took about 0.86 s. Peak sampled process RSS was 305.9 MiB.

| Scene | Frames | Mean FPS | 1% low FPS | Mean ms | Construction ms | Managed bytes/frame |
|---|---:|---:|---:|---:|---:|---:|
| Islands | 3275 | 467.84 | 164.70 | 2.14 | 8.03 | 0 |
| Quay | 2056 | 293.71 | 150.53 | 3.40 | 8.67 | 0 |
| Guardian | 4145 | 592.03 | 204.19 | 1.69 | 2.80 | 0 |

Non-development build with a test-only camera path. Each scene warms up for 1.5 s, then runs for 7 s. 1% low uses the reciprocal of the slowest percentile’s mean duration. Construction measures synchronous scene setup. Managed memory counts allocations on the main thread including instrumentation. RSS sampled about every 100 ms.

Islands changed by +191.98 FPS from the original build.

Quay changed by +21.30 FPS from the original build.

Guardian changed by +240.34 FPS from the original build.
