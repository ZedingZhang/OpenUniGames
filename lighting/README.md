# Character lighting

[Four lighting setups](lighting.png) · [Material and shadow controls](response.png) · [Per-frame measurements](lighting.json) · [Shader variants](matrix.log) · [GPU response checks](response.log)

Both rows use the same meshes, textures and camera. The first uses the original shader, the second reads the packed maps and adjusts the lighting. Noon, sunset and evening use a directional light. The room uses four point lights with the studio's source colors, positions and ranges and analytic attenuation. These previews include the contact disc. They omit cast shadows.

The project shader entries and Unity 6000.7.1f1 includes were compiled with DXC. SPIRV-Cross generated desktop GLSL, GLSL ES 3.00 and Metal source. Desktop GLSL and the ES compatibility profile linked on an RTX 3060. Each target had 28 vertex/fragment pairs covering gamma and linear rendering, directional lights, cookies, point and spot lights, shadows, fog and instancing. This is a standalone GPU fixture. It does not replace a Unity player build on WebGL or Metal.

The three-pass shader keeps the same draw budget. All 12 actors retain their existing mesh data across this comparison (124,736 triangles, 15,456,088 GLB bytes on the candidate cast). The shared contact mesh changes from 24 to 100 triangles. [Turntables, face views, poses and per-actor costs](../topology).
