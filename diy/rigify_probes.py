"""Export a fully generated Rigify skeleton with a faceted deform-bone test mesh."""
from pathlib import Path

import bpy
from mathutils import Vector

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.preferences.addon_enable(module="rigify")
for index, name in enumerate(("basic_human", "human")):
    if index:
        bpy.ops.object.select_all(action="SELECT")
        bpy.ops.object.delete(use_global=False)
    getattr(bpy.ops.object, f"armature_{name}_metarig_add")()
    assert "FINISHED" in bpy.ops.pose.rigify_generate()
    rig = bpy.context.object
    if not any(b.name.startswith("DEF-") for b in rig.data.bones):
        rig = next(ob for ob in bpy.data.objects if ob.type == "ARMATURE"
                   and any(b.name.startswith("DEF-") for b in ob.data.bones))
    mesh = bpy.data.meshes.new("Articulation probes")
    vertices, triangles, groups = [], [], {}
    for bone in rig.data.bones:
        if not bone.use_deform or not bone.name.startswith("DEF-") or bone.length < .001:
            continue
        head, tail = bone.head_local, bone.tail_local
        midpoint = (head + tail) / 2
        axis = (tail - head).normalized()
        u = axis.orthogonal().normalized()
        v = axis.cross(u).normalized()
        radius = min(.043, bone.length * .22)
        start = len(vertices)
        groups[bone.name] = list(range(start, start + 6))
        vertices.extend([head.copy(), tail.copy()] + [midpoint + w * radius for w in (u, v, -u, -v)])
        for j in range(4):
            a, b = start + 2 + j, start + 2 + (j + 1) % 4
            triangles += [(start, b, a), (start + 1, a, b)]
    mesh.from_pydata(vertices, [], triangles)
    mesh.update()
    obj = bpy.data.objects.new("Rigify_" + name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.parent = rig
    for bone, ids in groups.items():
        obj.vertex_groups.new(name=bone).add(ids, 1., "REPLACE")
    obj.modifiers.new("Skin", "ARMATURE").object = rig
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    rig.select_set(True)
    bpy.context.view_layer.objects.active = rig
    path = Path(__file__).parent / f"rigify_{name}.glb"
    bpy.ops.export_scene.gltf(filepath=str(path), use_selection=True, export_format="GLB",
                              export_skins=True, export_def_bones=True, export_animations=False)
    print(f"Exported {path.name} {len(groups)} deform groups, {len(triangles)} triangles")
