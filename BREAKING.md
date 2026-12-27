# Breaking changes

What games must change when they move to a new version of this package. Newest first. While the package is
`0.x`, a breaking change is a `minor` bump; list it here in the same pull request.

## 0.3.0

Needs Unity 6000.7 or newer. Upgrade the project first, or stay on the previous tag. No API was removed.

## 0.2.0

Saved transforms are now relative to the parent `SceneObject`, and `SceneObject`s that came inside an asset are no
longer saved as objects of the document: code that read the saved JSON for those must change. Objects with a
missing or repeated id get a new unique id (`SceneIds`). Engine dependencies are now declared in `package.json`.

## 0.1.0

First release; nothing to migrate. Model classes are not `[Serializable]` (JSON only).
