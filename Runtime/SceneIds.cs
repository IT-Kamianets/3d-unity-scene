using System.Collections.Generic;
using ITKamianets.Engine.Scene.Model;

namespace ITKamianets.Engine.Scene
{
    /// <summary>
    /// Makes every object id of a document unique before it is built. The first holder of an id keeps it; a repeated id
    /// becomes <c>id~2</c>, <c>id~3</c>…, and a missing one becomes <c>object-1</c>, <c>object-2</c>…, skipping ids already taken.
    /// </summary>
    public static class SceneIds
    {
        /// <summary>The id to use for each object, in document order. <paramref name="renamed"/> lists each change as (old id, new id).</summary>
        public static List<string> Assign(IReadOnlyList<SceneObjectData> objects, out List<KeyValuePair<string, string>> renamed)
        {
            renamed = new List<KeyValuePair<string, string>>();
            var result = new List<string>(objects?.Count ?? 0);
            if (objects == null) return result;

            var taken = new HashSet<string>();
            foreach (var objectData in objects)
            {
                var id = objectData?.Id;
                if (!string.IsNullOrEmpty(id)) taken.Add(id);
            }

            var firstSeen = new HashSet<string>();
            var unnamed = 0;
            foreach (var objectData in objects)
            {
                var id = objectData?.Id;
                if (!string.IsNullOrEmpty(id) && firstSeen.Add(id))
                {
                    result.Add(id);
                    continue;
                }

                string fresh;
                if (string.IsNullOrEmpty(id))
                {
                    do fresh = "object-" + ++unnamed; while (taken.Contains(fresh));
                }
                else
                {
                    var n = 1;
                    do fresh = id + "~" + ++n; while (taken.Contains(fresh));
                }

                taken.Add(fresh);
                renamed.Add(new KeyValuePair<string, string>(id, fresh));
                result.Add(fresh);
            }

            return result;
        }
    }
}
