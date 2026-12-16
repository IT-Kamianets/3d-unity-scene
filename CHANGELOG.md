# Changelog

All notable changes to this package are documented in this file. Since 0.2.0 the entries are written by
[Changesets](https://github.com/changesets/changesets) when the release pull request is merged; do not edit
the new sections by hand. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/) and
the package adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.2.0

Fixes from the November 2026 code review:

- Objects with a missing or repeated id are built and placed like the others, with a new unique id (`SceneIds`).
- Saved transforms are relative to the parent SceneObject; SceneObjects that came inside an asset are not saved as objects of the document.
- Surface meshes are destroyed with the scene. `updatedAt` is culture-invariant, the origin scale is kept, and a missing rotation is no rotation.
- Scene fields this version does not know are kept and written back (`Extra` on scene, object, transform and metadata), and a scene is saved in the schema version it was read in. A missing or newer-major `schemaVersion` is logged (`SchemaVersions`).
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## 0.1.0

### Added

- `SceneLoadOptions.SurfaceMaterialFor`: a material per surface (falls back to `SurfaceMaterial`).
- C# model of 3d-scene-schema, `SceneJson`, `CoordinateConversion`.
- Schema 1.1.0: `SceneObjectData.Asset`, `GROUP`, `MARKER`, `PROP`; writes `schemaVersion` 1.1.0, reads 1.0.0.
- `SceneLoader`, `LoadedScene`, `SceneObject`, `SceneLoadOptions`, `ISceneAssetResolver`, `PolygonTriangulator`, `SceneSaver`.

### Changed

- Model classes are no longer `[Serializable]` (they are JSON-only), which removes two Unity serialization warnings.
