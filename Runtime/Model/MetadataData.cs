using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ITKamianets.Engine.Scene.Model
{
    /// <summary>Mirrors common.schema.json#/$defs/Metadata.</summary>
    public class MetadataData
    {
        /// <summary>Fields this version does not know (from a newer schema or another tool). Kept as they are and written back on save.</summary>
        [JsonExtensionData] public IDictionary<string, JToken> Extra;

        [JsonProperty("tags", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Tags;

        [JsonProperty("properties", NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, object> Properties;
    }
}
