# Mac fly-through | current

1920x1080 Apple M4, Medium, uncapped, VSync off. Launch to first rendered title frame took about 4.40 s. Peak sampled process RSS was 298.0 MiB.

| Scene | Frames | Mean FPS | 1% low FPS | Mean ms | Construction ms | Managed bytes/frame |
|---|---:|---:|---:|---:|---:|---:|
| Islands | 808 | 115.43 | 47.63 | 8.66 | 27.20 | 0 |
| Quay | 478 | 68.25 | 35.74 | 14.65 | 33.04 | 0 |
| Guardian | 1061 | 151.56 | 45.73 | 6.60 | 16.96 | 0 |

Non-development build with a test-only camera path. Each scene warms up for 1.5 s, then runs for 7 s. 1% low uses the reciprocal of the slowest percentile’s mean duration. Construction measures synchronous scene setup. Managed memory counts allocations on the main thread including instrumentation. RSS sampled about every 100 ms.

Islands changed by -160.43 FPS from the original build.

Quay changed by -204.16 FPS from the original build.

Guardian changed by -200.13 FPS from the original build.

Snapshot at 573bbaf before the scale pass. 3,526 campaign assertions and 14 Mac runtime checks passed. The managed counter is unreliable here. These 7-second samples varied significantly between sessions under different system loads. Keep Docs/baseline.md as historical pre-ink evidence. Test the M1 and GTX 1650 separately.
