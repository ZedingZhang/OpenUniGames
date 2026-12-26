# CampusRig verification

The two Blender 5.3.1 exports use the same twelve LOD0 cages and materials. Only the rig, sockets and weights change. The original column uses the single-segment analytical binder.

| Actor | Triangles, either export | Original joints | CampusRig joints | Original GLB bytes | CampusRig bytes |
|---|---:|---:|---:|---:|---:|
| [cat_inkwell](cat_inkwell.png) | 10,848 | 12 | 33 | 463,160 | 469,580 |
| [cat_orange](cat_orange.png) | 10,848 | 12 | 33 | 482,568 | 488,720 |
| [cat_snow](cat_snow.png) | 11,328 | 12 | 33 | 492,980 | 499,400 |
| [cat_teal](cat_teal.png) | 10,848 | 12 | 33 | 511,772 | 517,764 |
| [matcha_cat](matcha_cat.png) | 10,736 | 12 | 33 | 472,756 | 478,776 |
| [naiwa_classic](naiwa_classic.png) | 9,208 | 9 | 30 | 388,440 | 393,384 |
| [naiwa_dapper](naiwa_dapper.png) | 10,940 | 9 | 30 | 496,384 | 502,116 |
| [naiwa_naidan](naiwa_naidan.png) | 9,444 | 9 | 30 | 367,072 | 372,432 |
| [naiwa_naidou](naiwa_naidou.png) | 10,936 | 9 | 30 | 429,276 | 435,488 |
| [naiwa_naifen](naiwa_naifen.png) | 9,320 | 9 | 30 | 389,432 | 394,840 |
| [naiwa_naishu](naiwa_naishu.png) | 10,900 | 9 | 33 | 442,336 | 448,720 |
| [naiwa_youth](naiwa_youth.png) | 9,380 | 9 | 30 | 382,600 | 387,412 |
| **Total** | **124,736** | | | **5,318,776** | **5,388,632** |

## Reimported skin measurements

All 36 GLBs passed socket parenting, pivot, chain ownership and normalized four-influence checks. Each LOD covers nine poses per full-bodied actor plus six for Naidou and four for Naidan. Lean and bow replace absent limb movements. The PNG sheets show the LOD0 meshes rendered in Cycles.

| Level | Poses | Min local skin determinant | Min at elbow 120° | Max edge stretch P99.5 | Max single edge stretch |
|---|---:|---:|---:|---:|---:|
| [LOD0](poses-0.json) | 100 | 0.70254 | 0.75000 | 2.16895× | 3.57738× |
| [LOD1](poses-1.json) | 100 | 0.70255 | 0.76865 | 2.27645× | 3.57738× |
| [LOD2](poses-2.json) | 100 | 0.70256 | 0.75000 | 2.08860× | 2.76015× |

The determinant measures the local linear skin transform. Use the pose sheets to check the silhouette and visible contact between parts.
