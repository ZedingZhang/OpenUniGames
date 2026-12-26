# Avatar fixture results

The figures are original generated test data. [Normalization](normalization.png) compares the source and corrected poses. [Turntable](turntable.png) includes facial detail. [Pose samples](poses.png) show the same rig under motion and the VRM morph weights. [Measurements](fixtures.json) include source floors, corrected heights, arm angles, socket counts and file sizes.

| Input | Source height | Applied yaw | Final height (m) | Sole error (mm) | Morph binds | Spring entries | File bytes before and after |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| VRM 0.x A | 1.759 | 0° | 1.60000 | 0.0000 | 4 | 1 | 335,660 |
| VRM 0.x B | 1.31925 | 0° | 1.60000 | 0.0000 | 4 | 1 | 335,700 |
| VRM 1.0 A | 1.759 | 180° | 1.60000 | 0.0000 | 4 | 2 | 335,408 |
| VRM 1.0 B | 1.31925 | 180° | 1.60000 | 0.0000 | 4 | 2 | 335,452 |
| Mixamo A | 1.759 | 180° | 1.60000 | 0.0000 | 0 | 0 | 201,660 |
| Mixamo B | 175.9 | −90° | 1.60000 | 0.0001 | 0 | 0 | 201,672 |
| Rigify A | 1.759 | 180° | 1.60000 | 0.0000 | 0 | 0 | 201,552 |
| Rigify B | 0.01759 | 145° | 1.59999 | 0.0035 | 0 | 0 | 201,960 |

Each fixture had 5,376 triangles before and after. Each mapped 18 bones, synthesized six sockets and completed 120 finite idle, walk and sit frames. Both upper arms settled 58° below horizontal. All four VRM fixtures drove happy, angry, sad and blink, then returned to neutral. A separate fixture covered the binary threshold and blink overrides. Spring metadata was read without simulating secondary motion.

The Khronos glTF validator found zero errors and one extension naming warning for each legacy VRM 0.x file. All 26 malformed inputs failed both strict and manual checks. One coincident triangle in 200 passed the manual check with a warning and failed the generated-avatar check. Two coincident triangles in one primitive failed both checks. Across 4,620 structured JSON mutations the preflight returned a result or diagnostic every time.

The managed tests used the project validator and glTFast schema classes with a public-field JSON reader. C# rig and locomotion tests used .NET transform and renderer substitutes for the one-joint-per-vertex meshes. OpenGL rendered the measured geometry and morph deltas on an RTX 3060. Native Unity import, in-game capture and on-device performance still require a licensed Editor. The project guide in `unity/Atelier/AvatarImport.md` includes the command for `AvatarImportAudit.Check`.
