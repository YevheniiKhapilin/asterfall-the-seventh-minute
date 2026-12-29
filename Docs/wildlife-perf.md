# Mac fly-through | current

1920x1080 Apple M4, Medium, uncapped, VSync off. Launch to first rendered title frame took about 1.66 s. Peak sampled process RSS was 581.8 MiB.

| Scene | Frames | Mean FPS | 1% low FPS | Mean ms | Construction ms | Managed bytes/frame |
|---|---:|---:|---:|---:|---:|---:|
| Islands | 759 | 108.37 | 23.64 | 9.23 | 77.47 | 0 |
| Quay | 1226 | 175.13 | 53.69 | 5.71 | 103.54 | 0 |
| Guardian | 865 | 123.57 | 50.79 | 8.09 | 79.33 | 0 |

Non-development build with a test-only camera path. Each scene warms up for 1.5 s, then runs for 7 s. 1% low uses the reciprocal of the slowest percentile’s mean duration. Construction measures synchronous scene setup. Managed memory counts allocations on the main thread including instrumentation. RSS sampled about every 100 ms.

Islands changed by -167.49 FPS from the original build.

Quay changed by -97.28 FPS from the original build.

Guardian changed by -228.12 FPS from the original build.
