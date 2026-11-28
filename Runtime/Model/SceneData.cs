using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ITKamianets.Engine.Scene.Model
{
    /// <summary>
    /// Mirrors scene.schema.json (v1, 1.1.0) exactly; reads 1.0.0 documents too. This is the engine-only data model --
    /// it has no concept of interiors, floors, or spaces; the application storing scenes
    /// (e.g. vroom-sync) owns that identity, not this type.
    /// </summary>
    public class SceneData
    {
        /// <summary>Fields this version does not know (from a newer schema or another tool). Kept as they are and written back on save.</summary>
        [JsonExtensionData] public IDictionary<string, JToken> Extra;

        public const string CurrentSchemaVersion = "1.1.0";
        public const string Meters = "meters";
        public const string RightHandedYUp = "right-handed-y-up";

        [JsonProperty("schemaVersion")] public string SchemaVersion = CurrentSchemaVersion;
        [JsonProperty("sceneId")] public string SceneId;
        [JsonProperty("createdAt", NullValueHandling = NullValueHandling.Ignore)] public string CreatedAt;
        [JsonProperty("updatedAt", NullValueHandling = NullValueHandling.Ignore)] public string UpdatedAt;
        [JsonProperty("units")] public string Units = Meters;
        [JsonProperty("coordinateSystem")] public string CoordinateSystem = RightHandedYUp;
        [JsonProperty("origin")] public TransformData Origin = TransformData.Identity;
        [JsonProperty("objects")] public List<SceneObjectData> Objects = new List<SceneObjectData>();
        [JsonProperty("metadata", NullValueHandling = NullValueHandling.Ignore)] public MetadataData Metadata;

        public static SceneData CreateEmpty(string sceneId = null)
        {
            var nowIso = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            return new SceneData
            {
                SceneId = sceneId ?? Guid.NewGuid().ToString(),
                CreatedAt = nowIso,
                UpdatedAt = nowIso
            };
        }
    }
}
