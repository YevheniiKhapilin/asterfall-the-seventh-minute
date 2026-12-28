# Mac fly-through | current

1920x1080 Apple M4, Medium, uncapped, VSync off. Launch to first rendered title frame took about 1.55 s. Peak sampled process RSS was 582.7 MiB.

| Scene | Frames | Mean FPS | 1% low FPS | Mean ms | Construction ms | Managed bytes/frame |
|---|---:|---:|---:|---:|---:|---:|
| Islands | 904 | 129.13 | 79.58 | 7.74 | 71.16 | 0 |
| Quay | 1123 | 160.39 | 54.56 | 6.23 | 89.86 | 0 |
| Guardian | 780 | 111.40 | 49.71 | 8.98 | 75.07 | 0 |

Non-development build with a test-only camera path. Each scene warms up for 1.5 s, then runs for 7 s. 1% low uses the reciprocal of the slowest percentile’s mean duration. Construction measures synchronous scene setup. Managed memory counts allocations on the main thread including instrumentation. RSS sampled about every 100 ms.

Islands changed by -146.73 FPS from the original build.

Quay changed by -112.02 FPS from the original build.

Guardian changed by -240.29 FPS from the original build.
