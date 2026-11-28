using System;
using System.Collections.Generic;
using System.Globalization;
using ITKamianets.Engine.Scene.Model;
using UnityEngine;

namespace ITKamianets.Engine.Scene
{
    /// <summary>
    /// Turns a <see cref="LoadedScene"/> back into a <see cref="SceneData"/>: the objects as they
    /// are now. Moved objects get their new transforms, removed ones are left out, and objects
    /// added at runtime with a <see cref="SceneObject"/> are included; inactive objects are left out. Boundaries, volumes and
    /// metadata properties come from the loaded document, since they are not edited in Unity.
    /// </summary>
    public static class SceneSaver
    {
        public static SceneData Capture(LoadedScene scene)
        {
            var source = scene.Data ?? SceneData.CreateEmpty(scene.name);
            var root = scene.transform;

            var data = new SceneData
            {
                // Written in the version it was read in, with the fields this version does not know kept.
                SchemaVersion = string.IsNullOrEmpty(source.SchemaVersion) ? SceneData.CurrentSchemaVersion : source.SchemaVersion,
                Extra = source.Extra,
                SceneId = source.SceneId,
                CreatedAt = source.CreatedAt,
                // Invariant: in some cultures ':' in a format is replaced by the local time separator.
                UpdatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH':'mm':'ss'Z'", CultureInfo.InvariantCulture),
                Origin = ToTransformData(root, includeScale: true),
                Metadata = source.Metadata,
                Objects = new List<SceneObjectData>(),
            };

            foreach (var sceneObject in scene.Objects)
            {
                // Inactive objects are not part of the scene (e.g. deleted in an editor, kept for undo).
                if (!sceneObject.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (string.IsNullOrEmpty(sceneObject.Id))
                {
                    sceneObject.Id = Guid.NewGuid().ToString();
                }

                var loaded = sceneObject.Data;
                var parent = sceneObject.transform.parent;
                var parentObject = parent != null && parent != root ? parent.GetComponentInParent<SceneObject>() : null;

                // A SceneObject that came with an asset's content (a prefab or model that carries its own SceneObjects) is
                // part of that asset, not an object of the document.
                if (IsInsideAssetContent(sceneObject, parentObject))
                {
                    continue;
                }

                // The document's transform is relative to the parent object (or the scene root), whatever lies between.
                var relativeTo = parentObject != null ? parentObject.transform : root;

                data.Objects.Add(new SceneObjectData
                {
                    Id = sceneObject.Id,
                    // Unnamed objects got a placeholder name when loaded; keep them unnamed.
                    Name = loaded != null && loaded.Name == null && sceneObject.name == $"{sceneObject.Type} {sceneObject.Id}" ? null : sceneObject.name,
                    Type = sceneObject.Type,
                    ParentId = parentObject != null ? parentObject.Id : null,
                    Transform = RelativeTransformData(sceneObject.transform, relativeTo),
                    Boundary = loaded?.Boundary,
                    Volume = loaded?.Volume,
                    Asset = string.IsNullOrEmpty(sceneObject.Asset) ? null : sceneObject.Asset,
                    Metadata = MetadataFor(sceneObject, loaded),
                    Extra = loaded?.Extra,
                });
                if (loaded?.Transform?.Extra != null)
                {
                    data.Objects[data.Objects.Count - 1].Transform.Extra = loaded.Transform.Extra;
                }
            }

            return data;
        }

        public static string CaptureJson(LoadedScene scene)
        {
            return SceneJson.Serialize(Capture(scene));
        }

        internal static bool IsInsideAssetContent(SceneObject sceneObject, SceneObject parentObject)
        {
            return parentObject != null
                && !string.IsNullOrEmpty(parentObject.Asset)
                && sceneObject.transform.parent != parentObject.transform;
        }

        /// <summary>The transform of <paramref name="transform"/> as seen from <paramref name="relativeTo"/>, in schema coordinates.</summary>
        internal static TransformData RelativeTransformData(Transform transform, Transform relativeTo)
        {
            if (transform.parent == relativeTo)
            {
                return ToTransformData(transform, includeScale: true);
            }

            var position = relativeTo.InverseTransformPoint(transform.position);
            var rotation = Quaternion.Inverse(relativeTo.rotation) * transform.rotation;
            var parentScale = relativeTo.lossyScale;
            var scale = transform.lossyScale;
            scale = new Vector3(
                parentScale.x != 0f ? scale.x / parentScale.x : scale.x,
                parentScale.y != 0f ? scale.y / parentScale.y : scale.y,
                parentScale.z != 0f ? scale.z / parentScale.z : scale.z);

            var data = new TransformData
            {
                Position = CoordinateConversion.ToSchema(position),
                Rotation = CoordinateConversion.ToSchema(rotation),
            };
            if ((scale - Vector3.one).sqrMagnitude > 1e-10f)
            {
                data.Scale = new Vector3Data(scale.x, scale.y, scale.z);
            }

            return data;
        }

        private static TransformData ToTransformData(Transform transform, bool includeScale)
        {
            var data = new TransformData
            {
                Position = CoordinateConversion.ToSchema(transform.localPosition),
                Rotation = CoordinateConversion.ToSchema(transform.localRotation),
            };

            var scale = transform.localScale;
            if (includeScale && scale != Vector3.one)
            {
                data.Scale = new Vector3Data(scale.x, scale.y, scale.z);
            }

            return data;
        }

        private static MetadataData MetadataFor(SceneObject sceneObject, SceneObjectData loaded)
        {
            var properties = loaded?.Metadata?.Properties;
            var extra = loaded?.Metadata?.Extra;
            if (sceneObject.Tags.Count == 0 && properties == null && extra == null)
            {
                return null;
            }

            return new MetadataData
            {
                Tags = sceneObject.Tags.Count > 0 ? new List<string>(sceneObject.Tags) : null,
                Properties = properties,
                Extra = extra,
            };
        }
    }
}
