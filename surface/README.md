# Normal, occlusion and material bakes

This comparison isolates the bake on unanimated faces. Both columns use the same 12 articulated low meshes and the same source color maps. The right column adds a 1024 px tangent normal and the 256 px packed linear mask. The production builds also have morphs and a slightly revised mouth and eyelid layout.

[Neutral, side and back light](palette.png) · [Swatches](swatches.json) · [Channels](surface.png) · [Classic turntable and poses](naiwa_classic.png) · [Snow turntable and poses](cat_snow.png) · [Geometry report](report.json) · [Separate UV repair of the older fused classic](legacy-recovery.json)

| Mesh | Tris (both) | Base GLB bytes | Baked GLB bytes | Charts | Edge px | Front density | Projection misses | Unfilled after bleed |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| [cat_inkwell](charts/cat_inkwell_bake.json) | 10,848 | 469,580 | 999,840 | 11 | 8.0 | 1.243× | 0.69% | 0 |
| [cat_orange](charts/cat_orange_bake.json) | 10,848 | 488,720 | 1,018,544 | 11 | 8.0 | 1.246× | 0.74% | 0 |
| [cat_snow](charts/cat_snow_bake.json) | 11,328 | 499,400 | 1,055,308 | 12 | 8.0 | 1.256× | 0.87% | 0 |
| [cat_teal](charts/cat_teal_bake.json) | 10,848 | 517,764 | 1,042,572 | 11 | 8.0 | 1.261× | 0.81% | 0 |
| [matcha_cat](charts/matcha_cat_bake.json) | 10,736 | 478,776 | 1,003,948 | 11 | 8.0 | 1.257× | 0.85% | 0 |
| [naiwa_classic](charts/naiwa_classic_bake.json) | 9,208 | 393,384 | 813,684 | 8 | 8.0 | 1.267× | 0.20% | 0 |
| [naiwa_dapper](charts/naiwa_dapper_bake.json) | 10,940 | 502,116 | 1,002,512 | 9 | 8.0 | 1.173× | 0.45% | 0 |
| [naiwa_naidan](charts/naiwa_naidan_bake.json) | 9,444 | 372,432 | 668,036 | 4 | 8.0 | 1.263× | 0.09% | 0 |
| [naiwa_naidou](charts/naiwa_naidou_bake.json) | 10,936 | 435,488 | 769,428 | 6 | 8.0 | 1.228× | 0.02% | 0 |
| [naiwa_naifen](charts/naiwa_naifen_bake.json) | 9,320 | 394,840 | 813,624 | 8 | 8.0 | 1.271× | 0.06% | 0 |
| [naiwa_naishu](charts/naiwa_naishu_bake.json) | 10,900 | 448,720 | 947,412 | 11 | 8.0 | 1.238× | 0.09% | 0 |
| [naiwa_youth](charts/naiwa_youth_bake.json) | 9,380 | 387,412 | 792,392 | 8 | 8.0 | 1.248× | 0.01% | 0 |
| Total | 124,736 | 5,388,632 | 10,927,300 | | | | | |
