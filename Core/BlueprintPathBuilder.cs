using ARKode.Models;

namespace ARKode.Core
{
    public static class BlueprintPathBuilder
    {
        /// <summary>
        /// Converts a physical .uasset filename into its Unreal package object path.
        /// ASE: Content/Mods/MyMod/Dinos/... -> /Game/Mods/MyMod/Dinos/...
        /// ASA: Mods/MyMod/Content/Dinos/... -> /MyMod/Dinos/...
        /// </summary>
        public static string Build(ArkModInfo modInfo, string assetFilePath)
        {
            string relativePath = Path.GetRelativePath(
                Path.GetFullPath(modInfo.RootPath),
                Path.GetFullPath(assetFilePath));

            if (Path.IsPathRooted(relativePath) || relativePath.Equals("..") ||
                relativePath.StartsWith(".." + Path.DirectorySeparatorChar) ||
                relativePath.StartsWith(".." + Path.AltDirectorySeparatorChar))
                throw new ArgumentException("The asset is outside the selected mod folder.", nameof(assetFilePath));

            string normalized = relativePath.Replace('\\', '/');

            if (!normalized.EndsWith(".uasset", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("The asset must be a .uasset file.", nameof(assetFilePath));

            normalized = normalized[..^".uasset".Length];

            if (modInfo.GameType == ArkGameType.SurvivalAscended &&
                normalized.StartsWith("Content/", StringComparison.OrdinalIgnoreCase))
            {
                normalized = normalized["Content/".Length..];
            }

            string assetName = Path.GetFileNameWithoutExtension(assetFilePath);
            string mountPoint = modInfo.GameType == ArkGameType.SurvivalAscended
                ? $"/{modInfo.ModName}"
                : $"/Game/Mods/{modInfo.ModName}";

            return $"{mountPoint}/{normalized}.{assetName}";
        }
    }
}
