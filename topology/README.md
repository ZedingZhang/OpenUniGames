# Cast topology and shipping assets

Each actor name opens a Cycles sheet of the actual packaged GLB at eight angles, a face close-up and four stress views. The percentage opens a wireframe of each editable cage, before triangulation. The outside caps on separate limbs and the hair, flower and tails are intentional.

| Actor | Before | LOD0 quads | Old bytes | New bytes | Old tris | LOD0 tris | LOD1 tris | LOD2 tris |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| [cat_inkwell](turntable/cat_inkwell.png) | [original](../baseline/cat_inkwell.png) | [91.8%](wires/cat_inkwell.png) | 844,904 | 1,380,056 | 13,790 | 10,848 | 4,822 | 1,448 |
| [cat_orange](turntable/cat_orange.png) | [original](../baseline/cat_orange.png) | [91.8%](wires/cat_orange.png) | 830,752 | 1,406,632 | 13,790 | 10,848 | 4,822 | 1,408 |
| [cat_snow](turntable/cat_snow.png) | [original](../baseline/cat_snow.png) | [91.2%](wires/cat_snow.png) | 912,820 | 1,455,872 | 13,790 | 11,328 | 5,102 | 1,488 |
| [cat_teal](turntable/cat_teal.png) | [original](../baseline/cat_teal.png) | [91.8%](wires/cat_teal.png) | 828,680 | 1,421,456 | 13,790 | 10,848 | 4,902 | 1,408 |
| [matcha_cat](turntable/matcha_cat.png) | [original](../baseline/matcha_cat.png) | [91.7%](wires/matcha_cat.png) | 2,609,464 | 1,384,828 | 19,700 | 10,736 | 4,902 | 1,408 |
| [naiwa_classic](turntable/naiwa_classic.png) | [original](../baseline/naiwa_classic.png) | [92.5%](wires/naiwa_classic.png) | 2,309,056 | 1,171,932 | 21,670 | 9,208 | 4,090 | 1,188 |
| [naiwa_dapper](turntable/naiwa_dapper.png) | [original](../baseline/naiwa_dapper.png) | [91.9%](wires/naiwa_dapper.png) | 3,262,612 | 1,399,212 | 21,670 | 10,940 | 4,850 | 1,408 |
| [naiwa_naidan](turntable/naiwa_naidan.png) | [original](../baseline/naiwa_naidan.png) | [95.3%](wires/naiwa_naidan.png) | 2,037,140 | 1,027,628 | 21,670 | 9,444 | 4,650 | 1,532 |
| [naiwa_naidou](turntable/naiwa_naidou.png) | [original](../baseline/naiwa_naidou.png) | [94.5%](wires/naiwa_naidou.png) | 1,135,800 | 1,140,408 | 33,936 | 10,936 | 5,386 | 1,796 |
| [naiwa_naifen](turntable/naiwa_naifen.png) | [original](../baseline/naiwa_naifen.png) | [92.6%](wires/naiwa_naifen.png) | 2,389,068 | 1,171,000 | 21,670 | 9,320 | 4,090 | 1,188 |
| [naiwa_naishu](turntable/naiwa_naishu.png) | [original](../baseline/naiwa_naishu.png) | [91.8%](wires/naiwa_naishu.png) | 2,301,520 | 1,338,552 | 21,670 | 10,900 | 4,902 | 1,488 |
| [naiwa_youth](turntable/naiwa_youth.png) | [original](../baseline/naiwa_youth.png) | [92.7%](wires/naiwa_youth.png) | 1,908,300 | 1,158,512 | 21,670 | 9,380 | 4,170 | 1,188 |
| Total | | | 21,370,116 | 15,456,088 | 238,816 | 124,736 | 56,688 | 16,948 |

The combined runtime change includes 14 shape keys, a 30 or 33 joint rig, color, normal and surface mask. The five cats and seven Naiwa share the same shader contract. Four of the cats and Naidou are larger than their previous GLBs. The overall LOD0 payload falls 27.7%, with one draw per character per pass. LOD1 and LOD2 are generated separately and only LOD0 replaces Unity resources.

- [GLB validator](validators.json) · [UV bakes](bakes) · [WebGL LOD0](turntable/report.json) · [LOD1](res1/report.json) · [LOD2](res2/report.json).
- [100 LOD0 tests](poses-0.json) · [100 LOD1 tests](poses-1.json) · [100 LOD2 tests](poses-2.json). Lean and bow replace limb poses on the round actors that lack those limbs.
- [Before and after measurements](turntable/benchmark.md). Median per-file Blender import and CPU pose time across this batch changed from 117.18 to 47.50 ms and from 0.443 to 0.342 ms. The times are machine- and load-dependent. They do not measure the Unity player or GPU.
