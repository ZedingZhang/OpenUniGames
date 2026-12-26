# Local avatar compatibility and upload checks

[Eight generated rigs and their measurements](matrix.md) · [Eight views and portraits](turntable.png) · [Pose tests](poses.png) · [Before and after](normalization.png) · [Upload results](privacy.txt)

## Additional static import checks

[Full numerical report](external.json) for 13 external files and two locally generated Rigify probes. The test uses the C# preflight and rig mapping with .NET transform substitutes. It mirrors X at import and measures skinned vertices in the corrected rest pose. It does not run a Unity scene or play any animation from these files. The last three samples have no skin weights and exercise metadata and static geometry only.

All 15 passed the manual path. Each produced six sockets, faced −Z and measured 1.600 m tall, with the lowest vertex within 0.0002 mm of the floor. Two lacked the optional upper chest joint. The strict generated-avatar path accepted 13. Both Mixamo-compatible mannequins have 86 collapsed triangles at torso poles with distinct indices. These trigger a manual warning within the per-primitive 0.5% tolerance. The strict check rejects them. The `Error` field in the report refers to that strict check. Bindings and spring entries are metadata counts. Spring dynamics and full material fidelity were not tested.

| File | Container | Triangles | Skin | Bones | Morph bindings | Spring entries | Strict |
| --- | --- | ---: | --- | ---: | ---: | ---: | --- |
| `astronaut.vrm` | VRM 0.x | 4,350 | yes | 18/18 | 6 | 0 | pass |
| `mannequin-man.glb` | glTF 2.0 | 41,068 | yes | 18/18 | 0 | 0 | degenerate face |
| `mannequin-woman.glb` | glTF 2.0 | 40,532 | yes | 18/18 | 0 | 0 | degenerate face |
| `polybot.vrm` | VRM 0.x | 2,130 | yes | 18/18 | 6 | 0 | pass |
| `quaternius-ual.glb` | glTF 2.0 | 13,743 | yes | 18/18 | 0 | 0 | pass |
| `rigify_basic_human.glb` | glTF 2.0 | 280 | yes | 18/18 | 0 | 0 | pass |
| `rigify_human.glb` | glTF 2.0 | 1,280 | yes | 18/18 | 0 | 0 | pass |
| `Seed-san.vrm` | VRM 1.0 | 45,058 | yes | 17/18 | 18 | 28 | pass |
| `skinnie1_5.vrm` | VRM 0.x | 20,872 | yes | 18/18 | 0 | 0 | pass |
| `skinnie4.vrm` | VRM 0.x | 16,044 | yes | 18/18 | 0 | 0 | pass |
| `teddy.vrm` | VRM 0.x | 3,068 | yes | 18/18 | 6 | 0 | pass |
| `VRM1_Constraint_Twist_Sample.vrm` | VRM 1.0 | 36,470 | yes | 18/18 | 14 | 79 | pass |
| `VRMC_materials_mtoon_UV_Animation_Test.vrm` | VRM 1.0 | 6 | no | 17/18 | 0 | 0 | pass |
| `VRMC_vrm_expressions_isBinary_Overridden.vrm` | VRM 1.0 | 8 | no | 18/18 | 0 | 0 | pass |
| `VRMC_vrm_expressions_isBinary_Overrides.vrm` | VRM 1.0 | 8 | no | 18/18 | 0 | 0 | pass |

### Sample sources

Only measurements and sources are included for the external files.

- [Mannequin Man and Woman by vinish.dev](https://vinish.dev/free-3d-models/character-animations) use Mixamo-compatible skeletons (CC BY 4.0).
- [Astronaut and Teddy, 100 Avatars R1 by Polygonal Mind](https://github.com/ToxSam/open-source-avatars/blob/0f9a1b2fd99894736563d55b2c9dc9125700d081/data/avatars/100avatars-r1.json) are VRM 0.x samples (CC0).
- [Polybot by Polygonal Mind and Universal Animation Library by Quaternius](https://github.com/ekza-space/ekza-studio/blob/0dc9309967654fc28bf8a351edc00450797f30cf/fixtures/LICENSES.md) cover VRM 0.x and Rigify naming (CC0).
- [Two Skinnie files by MJMoonbow](https://github.com/MJMoonbow/VRMavatars/tree/6af59479c61ab13b6caa96a9b915498489f2b9cd) were checked locally. Their metadata prohibits redistribution.
- [VRM 1.0 specification samples](https://github.com/vrm-c/vrm-specification/tree/94e82dd346fa6cf0337c4421728640e5252dd38e/samples) include Seed-san by VirtualCast, Inc., the twist sample and three material and expression fixtures by pixiv Inc.
- [Rigify probe script](rigify_probes.py) uses Blender 5.3's Basic Human and Human metarigs and builds a small original mesh on their deform bones. Run `blender -b --factory-startup --python-exit-code 1 -P rigify_probes.py` in a writable copy to generate both files.

## Consent and local distribution

[Harness](upload-audit) · [60 checks](privacy.txt). Set `OPENUNIGAMES_ASSETS` to the checkout's absolute `unity/Assets` directory and `UNITY_NEWTONSOFT_DLL` to the absolute path to the package's `Newtonsoft.Json.dll`. Run `dotnet run -c Release` from a copy of the harness with .NET 10. The gateway and image codec are test doubles. Peer transfer uses TCP loopback. No real selfies, credentials or paid requests were used. These checks exercise request boundaries and package access. Native image transcoding and the actual gateway still need separate verification.
