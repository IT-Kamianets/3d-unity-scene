using System;

namespace ITKamianets.Engine.Scene
{
    /// <summary>
    /// Compares a document's <c>schemaVersion</c> ("1.1.0") with the one this code knows. A newer minor or patch only adds optional
    /// fields, which are kept (<c>Extra</c>); a newer major may change meaning, so it is reported.
    /// </summary>
    public static class SchemaVersions
    {
        /// <summary>The major number of a version such as <c>1.1.0</c>, or -1 when it cannot be read.</summary>
        public static int Major(string version)
        {
            if (string.IsNullOrWhiteSpace(version)) return -1;
            var text = version.Trim().TrimStart('v', 'V');
            var dot = text.IndexOf('.');
            return int.TryParse(dot >= 0 ? text.Substring(0, dot) : text, out var major) ? major : -1;
        }

        /// <summary>
        /// Null when a document of <paramref name="version"/> can be read by code that knows <paramref name="known"/>;
        /// otherwise why not (missing, unreadable, or a newer major).
        /// </summary>
        public static string Problem(string version, string known)
        {
            var major = Major(version);
            if (major < 0) return string.IsNullOrWhiteSpace(version) ? "it has no schemaVersion" : $"its schemaVersion '{version}' cannot be read";
            var knownMajor = Major(known);
            return major > knownMajor ? $"it uses schema {version}, newer than {known}" : null;
        }
    }
}
