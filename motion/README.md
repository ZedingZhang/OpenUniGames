# Campus locomotion and foot contact

| Character | Turntable, face and pose detail | Ground contact, sofa, emotes and photo poses |
| --- | --- | --- |
| Classic Naiwa, upstream rig | [Eight views](classic_naiwa_classic-views.png) | [Motion sheet](classic_naiwa_classic-motion.png) |
| Classic Naiwa, articulated rig | [Eight views](LOD0_naiwa_classic-views.png) | [Motion sheet](LOD0_naiwa_classic-motion.png) |
| Orange cat, articulated rig | | [Motion sheet](LOD0_cat_orange-motion.png) |
| A-Jian, optional 3D rig | | [Motion sheet](student_student_ajian-motion.png) |

## Replay

The local .NET harness ran the C# pose solver with System.Numerics transform substitutes. The independent branch ran 12 original characters through 18 sequences each (48,960 frames). The combined replay included those 12 rigs, 12 articulated characters at three levels of detail and one student (49 rigs, 882 sequences, 199,920 frames). All transforms stayed finite. The contact counts matched across the 30, 60 and 120 Hz walks. The in-project regression check and manual scene steps are in `unity/Atelier/CreatureMotion.md`.

[Combined measurements](gait.csv) use metres for lengths and degrees for joint rotation. The walk case is repeated at three frame rates. The remaining cases use 60 Hz. The contact marker is a virtual sole for a one-segment leg. The legless egg uses body support. The marker is not a measurement of every vertex on the foot.

| 60 Hz case, characters with legs | Largest displacement of a marker planted across adjacent frames |
| --- | ---: |
| Walk | 0.001 mm |
| Run | 0.002 mm |
| Grass incline | 0.001 mm |
| Folded deck, crest and valley | <0.001 mm |
| 111 mm steps up | <0.001 mm |
| 111 mm steps down | 1.461 mm |
| Abrupt full-speed reversal | 37.841 mm on the original Classic Naiwa |

The terrain cases above had no measured centre penetration on characters with legs. Contact on an edge can raise the centre as the heel or toe clears it. The rapid reversal exceeds the normal stride reach. During emotes the solver blends out most ground correction to preserve the authored pose. The separate transition sequence includes six emotes and its lowest marker reached 88.212 mm below the plane on LOD2 Dapper. This is a remaining limitation for extreme poses.

Blender Cycles rendered measured joint transforms with CPU skinning, reconstructed slope and step profiles, and the club sofa. These sheets are offline replays. In-game camera, collision, material response, timing and device performance still need review in Unity. This change edits no mesh data. The 12 original bodies stay at 238,816 triangles and 21,370,116 bytes in total. The optional 12 articulated LOD0 bodies stay at 124,736 triangles and 15,456,088 bytes.
