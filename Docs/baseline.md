# Mac fly-through | baseline

1920x1080 Apple M4, Medium, uncapped, VSync off. Launch to first rendered title frame took about 4.00 s. Peak sampled process RSS was 253.0 MiB.

| Scene | Frames | Mean FPS | 1% low FPS | Mean ms | Construction ms | Managed bytes/frame |
|---|---:|---:|---:|---:|---:|---:|
| Islands | 1932 | 275.86 | 96.19 | 3.63 | 12.04 | 0 |
| Quay | 1907 | 272.41 | 102.94 | 3.67 | 20.86 | 0 |
| Guardian | 2462 | 351.69 | 53.60 | 2.84 | 7.62 | 0 |

Non-development build with a test-only camera path. Each scene warms up for 1.5 s, then runs for 7 s. 1% low uses the reciprocal of the slowest percentile’s mean duration. Construction measures synchronous scene setup. Managed memory counts allocations on the main thread including instrumentation. RSS sampled about every 100 ms.
