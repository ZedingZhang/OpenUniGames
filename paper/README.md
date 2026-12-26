# Paper cast and optional articulated Ajian

[Original views](before-views.png) · [Updated views](views.png) · [Original silhouettes](before-silhouettes.png) · [Updated silhouettes](silhouettes.png)

The optional 3D version is a new selectable reader. It leaves the classic paper Ajian and existing profile IDs accessible. Select an actor below for eight views, a portrait and posed close-ups. Measurements use the paper geometry before and after the fold changes. Byte counts refer to the exported folio for paper models or the GLB for the additional 3D version. They do not include the Unity player's build-time compression.

| Actor | Old tris | New tris | Old bytes | New bytes | Height (m) | Min Y (m) |
|---|---:|---:|---:|---:|---:|---:|
| [Ajian](motion/Ajian.png) | 2,183 | 4,648 | 63,989 | 112,382 | 1.1040 | 0.0000 |
| [Lion](motion/Lion.png) | 10,528 | 11,040 | 198,850 | 211,636 | 1.1110 | 0.0000 |
| [Deer](motion/Deer.png) | 7,312 | 7,820 | 151,799 | 165,807 | 1.1227 | 0.0000 |
| [Lotus](motion/Lotus.png) | 7,928 | 9,024 | 188,865 | 215,841 | 1.1194 | 0.0000 |
| [Fox](motion/Fox.png) | 4,360 | 5,018 | 95,793 | 112,218 | 1.0870 | 0.0000 |
| [Panda](motion/Panda.png) | 5,652 | 6,084 | 117,027 | 129,299 | 1.0964 | 0.0000 |
| [Pilot](motion/Pilot.png) | 6,592 | 7,232 | 132,076 | 150,272 | 1.1280 | 0.0000 |
| Seven paper readers | 44,555 | 50,866 | 948,399 | 1,097,455 | | |
| [Ajian 3D](motion/Ajian3D.png) | — | 3,926 | — | 495,040 | 1.1000 | 0.0000 |

[Changed hinges and floor checks](folds.json) · [Optional GLB checks](report.json) · [Khronos results](validators.json)

The shared-floor comparisons are Blender staging renders from project assets, with identical positions and scale. [Street with the existing vinyl figures](street-dev.png) · [Club with the existing vinyl figures](club-dev.png) · [Street with proposed LOD0](street.png) · [Club with proposed LOD0](club.png). They show proportion and foot height, not Unity gameplay.

The catalog and player-profile code ran in a .NET 10 harness with local test doubles. It exercised 13 selectable cards, 6,656 legal LAN looks, 104 disk reloads, avatar switches in both directions, 12 version-1 backups and the mask boundaries. A separate hierarchy fixture matched 17 humanoid slots and six sockets over 120 stepped frames on the new 3D mesh.
