# Face shapes

Each sheet uses the imported, baked LOD0 GLB. The first four rows compare a neutral face, wink, puff and laugh at 0°, 45°, 90° and ±30° pitch. The final two rows show synchronized blink, smile, side glance, panic, focus, mouth opening and the four iris directions. [Whole characters and extreme poses](../topology).

The table isolates the cost of adding shape keys to the articulated meshes before baking. Rest positions, UVs, skin, triangle indices and color maps agree. Blender export normals differ by less than 0.0001 per component. Each mesh remains a single primitive sharing one material.

| Face sheet | Tris (both) | No keys, bytes | 14 keys, bytes | Delta, bytes |
|---|---:|---:|---:|---:|
| [cat_inkwell](cat_inkwell.png) | 10,848 | 470,156 | 853,532 | 383,376 |
| [cat_orange](cat_orange.png) | 10,848 | 489,552 | 879,296 | 389,744 |
| [cat_snow](cat_snow.png) | 11,328 | 500,112 | 901,492 | 401,380 |
| [cat_teal](cat_teal.png) | 10,848 | 518,628 | 900,416 | 381,788 |
| [matcha_cat](matcha_cat.png) | 10,736 | 479,632 | 861,988 | 382,356 |
| [naiwa_classic](naiwa_classic.png) | 9,208 | 394,140 | 751,176 | 357,036 |
| [naiwa_dapper](naiwa_dapper.png) | 10,940 | 503,048 | 900,212 | 397,164 |
| [naiwa_naidan](naiwa_naidan.png) | 9,444 | 373,272 | 732,508 | 359,236 |
| [naiwa_naidou](naiwa_naidou.png) | 10,936 | 436,448 | 807,820 | 371,372 |
| [naiwa_naifen](naiwa_naifen.png) | 9,320 | 395,764 | 751,712 | 355,948 |
| [naiwa_naishu](naiwa_naishu.png) | 10,900 | 449,072 | 839,560 | 390,488 |
| [naiwa_youth](naiwa_youth.png) | 9,380 | 388,420 | 754,388 | 365,968 |
| Total | 124,736 | 5,398,244 | 9,934,100 | 4,535,856 |

[LOD0](LOD0.json) · [LOD1](LOD1.json) · [LOD2](LOD2.json)

All 36 reimports retained the same ordered names and zero initial weights. The smallest normalized coefficient of the signed area of a blended triangle was positive for every tested face. This check targets local folds.

The C# mixer and driver ran in a .NET 10 harness with Unity transform and renderer test doubles. The run used the actual names from the 36 GLBs. 21,600 renderer steps tested transitions, voice input, camera priority and recovery. The editor audit also exercises reversed shape order and full weights of 1 and 100. One million warm mixer steps allocated zero managed bytes in the harness. This excludes GPU work, glTFast loading, renderers and Unity's frame loop.
