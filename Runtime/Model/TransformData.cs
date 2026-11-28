using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ITKamianets.Engine.Scene.Model
{
    /// <summary>
    /// Mirrors transform.schema.json#/$defs/Transform. "scale" is omitted (schema-optional)
    /// unless explicitly set.
    /// </summary>
    public class TransformData
    {
        /// <summary>Fields this version does not know (from a newer schema or another tool). Kept as they are and written back on save.</summary>
        [JsonExtensionData] public IDictionary<string, JToken> Extra;

        [JsonProperty("position")] public Vector3Data Position;
        [JsonProperty("rotation")] public QuaternionData Rotation;

        [JsonProperty("scale", NullValueHandling = NullValueHandling.Ignore)]
        public Vector3Data? Scale;

        public static TransformData Identity => new TransformData
        {
            Position = Vector3Data.Zero,
            Rotation = QuaternionData.Identity
        };
    }
}
