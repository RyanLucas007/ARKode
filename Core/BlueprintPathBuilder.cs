using System;
using System.Collections.Generic;
using System.Text;

namespace ARKode.Core
{
    public static class BlueprintPathBuilder
    {
        public static string Build(string modRootPath, string modName, string assetFilePath)
        {
            string className = Path.GetFileNameWithoutExtension(assetFilePath);
            string relativePath = assetFilePath;

            if (assetFilePath.StartsWith(modRootPath, StringComparison.OrdinalIgnoreCase))
            {
                relativePath = assetFilePath.Substring(modRootPath.Length);
            }

            relativePath = relativePath.TrimStart('\\', '/');
            relativePath = relativePath.Replace('\\', '/');

            if (relativePath.EndsWith(".uasset", StringComparison.OrdinalIgnoreCase))
            {
                relativePath = relativePath.Substring(0, relativePath.Length - ".uasset".Length);
            }

            return $"/Game/Mods/{modName}/{relativePath}.{className}";
        }
    }
}
