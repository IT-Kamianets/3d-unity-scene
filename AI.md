# AI.md: 3d-unity-scene (for coding agents)

`com.itkamianets.3d-unity-scene` is the scene runtime of the IT-Kamianets 3D Engine: it builds live Unity scenes
from `3d-scene-schema` documents and saves them back (`Scene Schema > Unity Scene > Scene Changes > Scene Schema`).
Unity is not the permanent source of truth; the shared scene document is. It holds a C# model and JSON conversion
of the schema (version 1.1.0; 1.0.0 documents are read too). Namespace `ITKamianets.Engine.Scene`, assemblies
`ITKamianets.Engine.Scene` (Runtime) and `ITKamianets.Engine.Scene.Editor` (Editor, no code yet). Unity 6000.6.
Version in `package.json`. Dependencies: `3d-unity-core`, `com.unity.nuget.newtonsoft-json`,
`com.unity.modules.physics`.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/SceneLoader.cs` | static `SceneLoader.Load(json or SceneData, parent = null, options = null)` returns a `LoadedScene`: one GameObject per scene object in the document's hierarchy, a `SceneObject` on each, surfaces from boundaries, colliders from volumes, triggers for markers. |
| `Runtime/LoadedScene.cs` | `LoadedScene : MonoBehaviour`: `Data`, `SceneId`, `Objects`, `FindById`, `FindByTag`, `FindByType`, `Unload()`. |
| `Runtime/SceneObject.cs` | `SceneObject : MonoBehaviour`: `Id`, `Type`, `Asset`, `Tags`, `Data`, `HasTag("spawn")`, `TryGetTag("team", out var team)` (tag `team:a`). |
| `Runtime/SceneLoadOptions.cs` | `SceneLoadOptions`: `BuildSurfaces`, `SurfaceMaterial`, `SurfaceMaterialFor` (a material per surface, falls back to `SurfaceMaterial`), `BuildColliders`, `MarkerVolumesAsTriggers`, `AssetResolver`; `interface ISceneAssetResolver` (implemented by `3d-unity-assets`). |
| `Runtime/SceneSaver.cs` | static `SceneSaver.Capture(LoadedScene)` and `CaptureJson(LoadedScene)`: the objects as they are now. |
| `Runtime/SceneJson.cs` | static `SceneJson.Serialize(SceneData)`, `Deserialize(json)` (Newtonsoft.Json, exact schema field names). |
| `Runtime/Model/*.cs` | The C# mirror of the schema: `SceneData`, `SceneObjectData`, `TransformData`, `MetadataData`, `BoundsData`, `SemanticLabel`, `Vector2Data`, `Vector3Data`, `QuaternionData`. |
| `Runtime/CoordinateConversion.cs` | `ToSchema` / `FromSchema` between the schema's right-handed space and Unity's. |
| `Runtime/PolygonTriangulator.cs`, `SceneIds.cs`, `SchemaVersions.cs` | Triangulation of concave outlines; unique ids for objects with a missing or repeated id; schema major version checks. |
| `Tests/Editor`, `Tests/Runtime` | `SceneLoaderTests` (EditMode) and the test assemblies. |

## Usage rules

- Load with `SceneLoader.Load(json, parent, options)`, find objects with `FindById`, `FindByTag` and `FindByType`,
  and save with `SceneSaver.CaptureJson(level)`. A game never edits `SceneData` by hand to change what is shown.
- Assets are not known here: give an `ISceneAssetResolver` (from `3d-unity-assets`) in the options, so this package
  never learns how assets are stored.
- Objects added at runtime are saved only when they carry a `SceneObject` component. Removed objects are left out.
- Keep the schema field names exact (`SceneJson`); the schema in `3d-scene-schema` is the contract. A new schema
  version is a change to the model, `SceneData.CurrentSchemaVersion` and the README together.
- Depend only on `3d-unity-core`; no game or product concepts belong here.

## Traps

- Coordinates: the schema is right-handed with Y up in meters; Unity is left-handed. Always go through
  `CoordinateConversion`.
- Saved transforms are relative to the parent `SceneObject`. A `SceneObject` that came inside an asset (asset
  content) is not saved as an object of the document.
- A scene is saved in the schema version it was read in. A missing or newer-major `schemaVersion` is logged
  (`SchemaVersions`). Fields this version does not know are kept in `Extra` and written back.
- Objects with a missing or repeated id are given a new unique id (`SceneIds`); do not rely on the original id then.
- Surface meshes belong to the scene and are destroyed with it (`Unload`).
- Model classes are JSON-only (not `[Serializable]`); do not put them in Unity serialized fields.
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files in
  Unity, or copy the guid format by hand and check with `node .release/check-package.mjs`. Never rename a file
  without its `.meta`: references use the guid.

## Verification honesty

CI does not run Unity (no license): C# is not compiled and `Tests/` do not run there. CI checks the changeset,
`package.json`, the `.meta` pairs and the release step. Compile and run the Test Runner (EditMode) in Unity 6000.6
before opening a pull request and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.
