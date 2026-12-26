# Campus accessories

[Eight equipped views and face close-ups](views) · [Original cast, all 12 actors](legacy_cast.png) · [Original Snow](legacy_cat_snow.png) · [Original Classic](legacy_naiwa_classic.png) · [Mortarboard before and after](mortarboard.png)

The full-size sheets linked below use the articulated LOD0 bodies, baked materials and expression targets. The original cast uses the existing single-segment rigs. The accessory update replaces only the mortarboard asset. The sign retains its original mesh. Glasses, scarf and backpack use procedural geometry.

## Fit probes

Distances are percentages of standing height. Lower brim, grip and temple gaps are better. Lens clearance is the minimum over the rest pose and 14 individual face targets. The original bodies have no face targets. See the raw reports for the [original](fits-original.json) and [articulated](fits-campus.json) cast.

| Articulated actor | Median brim gap | Temple gap | Lens clearance | Grip to skin | Back gap | Seated back gap |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [cat_inkwell](cat_inkwell.png) | 0.2273% | 0.0989% | 0.8152% | 0.3544% | 0.0004% | 0.0000% |
| [cat_orange](cat_orange.png) | 0.2232% | 0.0958% | 0.6605% | 0.9867% | 0.0004% | 0.0006% |
| [cat_snow](cat_snow.png) | 0.2983% | 0.1000% | 0.6150% | 1.4558% | 0.0001% | 0.0000% |
| [cat_teal](cat_teal.png) | 0.2313% | 0.0971% | 0.7035% | 0.9863% | 0.0004% | 0.0006% |
| [matcha_cat](matcha_cat.png) | 0.2455% | 0.0990% | 0.6963% | 0.9868% | 0.0002% | 0.0001% |
| [naiwa_classic](naiwa_classic.png) | 0.2155% | 0.0964% | 0.3355% | 0.0097% | 0.0002% | 0.0000% |
| [naiwa_dapper](naiwa_dapper.png) | 0.2698% | 0.0949% | 0.9764% | 0.6453% | 0.0003% | 0.0005% |
| [naiwa_naidan](naiwa_naidan.png) | 0.1490% | 0.0836% | 0.5307% | 2.0285% | 0.0000% | 0.0000% |
| [naiwa_naidou](naiwa_naidou.png) | 0.1934% | 0.0977% | 1.4199% | 1.7893% | 0.0002% | 0.0006% |
| [naiwa_naifen](naiwa_naifen.png) | 0.2033% | 0.0971% | 0.7147% | 0.1764% | 0.0003% | 0.0006% |
| [naiwa_naishu](naiwa_naishu.png) | 1.2350% | 0.0980% | 1.5993% | 0.5747% | 0.0005% | 0.0003% |
| [naiwa_youth](naiwa_youth.png) | 0.1474% | 0.0976% | 1.9383% | 1.1861% | 0.0001% | 0.0000% |

The 24 bind meshes passed the brim, grip, temple, lens, back and seated anchor checks. No sampled vertex was inside the cap plate or sign badge probes. Seated anchor checks use a raised contact point on the rest surface.

## Motion replay

A local .NET harness ran the C# rig mapper, locomotion, socket and secondary-motion code with a lightweight transform implementation. Each run covered both casts at 24 and 60 Hz, 19,728 updates in total. It exercised walking, abrupt stops, jumping, turning, sitting, six emotes, a 500 ms frame and a 6 m teleport. The tests checked swing limits, finite velocities and reset after time and position discontinuities.

We tested the articulated locomotion changes alone and together with the in-progress ground contact changes. Both runs sampled 2,640 deformed poses each. The plate, lens, badge, pack exterior and scarf tail probes were clear at all 5,280 samples. These probes are geometric approximations. They cannot exclude an intersection between samples or test custom headphones and sofa geometry.

Blender 5.3.1 rendered these sheets in Cycles using model-space transforms, linear skinning, and matching face targets where available. The procedural rods have flat ends in the preview. The final correction to the local swing axes for asynchronous prop loading changed two secondary angles by less than 0.5° relative to the displayed replay. All holder transforms stayed the same. The probes were rerun with the correction. The preview does not include Unity material response, furniture, or the scene camera.

## Mortarboard

| Mesh | Triangles | GLB bytes | Open or non-manifold edges |
| --- | ---: | ---: | ---: |
| Original | 38,412 | 926,432 | 1,856 |
| Separate tassel | 6,400 | 182,412 | 0 |

The original texture is retained. The new detachable geometry includes 5,624 triangles in the board and 776 in the tassel. Edge counts use a 2 µm weld after reimport to remove split normals and UV seams.
