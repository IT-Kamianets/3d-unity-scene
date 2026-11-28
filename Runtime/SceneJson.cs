using ITKamianets.Engine.Core;
using Newtonsoft.Json;
using ITKamianets.Engine.Scene.Model;

namespace ITKamianets.Engine.Scene
{
    /// <summary>Converts SceneData to/from the JSON shape defined by 3d-scene-schema (v1).</summary>
    public static class SceneJson
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            Formatting = Formatting.None
        };

        public static string Serialize(SceneData scene)
        {
            return JsonConvert.SerializeObject(scene, Settings);
        }

        /// <summary>
        /// Reads a scene. Fields this version does not know are kept and written back. A missing or newer-major
        /// <c>schemaVersion</c> is reported in the log; the scene still loads, since unknown fields are kept rather than lost.
        /// </summary>
        public static SceneData Deserialize(string json)
        {
            var scene = JsonConvert.DeserializeObject<SceneData>(json, Settings);
            var problem = scene != null ? SchemaVersions.Problem(scene.SchemaVersion, SceneData.CurrentSchemaVersion) : null;
            if (problem != null)
            {
                EngineLog.Warning("Scene", $"Scene '{scene.SceneId}': {problem}.");
            }

            return scene;
        }
    }
}
