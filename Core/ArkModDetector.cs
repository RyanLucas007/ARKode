using ARKode.Models;

namespace ARKode.Core
{
    public static class ArkModDetector
    {
        public static ArkModInfo Detect(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("The mod folder was not specified.");

            string root = Path.GetFullPath(folderPath);

            if (!Directory.Exists(root))
                throw new DirectoryNotFoundException("The selected folder does not exist.");

            // Allow selecting either the plugin folder or its Content subfolder.
            if (Path.GetFileName(Path.TrimEndingDirectorySeparator(root))
                .Equals("Content", StringComparison.OrdinalIgnoreCase))
            {
                string? parent = Directory.GetParent(root)?.FullName;
                if (parent is not null &&
                    (Directory.EnumerateFiles(parent, "*.uplugin", SearchOption.TopDirectoryOnly).Any()
                     || Normalize(parent).Contains("/shootergame/mods/")))
                {
                    root = parent;
                }
            }

            string normalizedPath = Normalize(root);
            ArkGameType gameType;

            if (normalizedPath.Contains("/content/mods/"))
            {
                gameType = ArkGameType.SurvivalEvolved;
            }
            else if (normalizedPath.Contains("/shootergame/mods/") ||
                     Directory.EnumerateFiles(root, "*.uplugin", SearchOption.TopDirectoryOnly).Any())
            {
                gameType = ArkGameType.SurvivalAscended;
            }
            else
            {
                gameType = ArkGameType.Unknown;
            }

            string modName = Path.GetFileName(Path.TrimEndingDirectorySeparator(root));

            // ASA plugins mount under /<PluginName>/, which can differ from the display name.
            if (gameType == ArkGameType.SurvivalAscended)
            {
                string? descriptor = Directory
                    .EnumerateFiles(root, "*.uplugin", SearchOption.TopDirectoryOnly)
                    .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                    .FirstOrDefault();

                if (descriptor is not null)
                    modName = Path.GetFileNameWithoutExtension(descriptor);
            }

            return new ArkModInfo
            {
                RootPath = root,
                ModName = modName,
                GameType = gameType
            };
        }

        private static string Normalize(string value) => value.Replace('\\', '/').ToLowerInvariant();

        public static string GetGameTypeName(ArkGameType gameType) => gameType switch
        {
            ArkGameType.SurvivalEvolved => "ARK: Survival Evolved",
            ArkGameType.SurvivalAscended => "ARK: Survival Ascended",
            _ => "Unknown (using ASE-style paths)"
        };
    }
}
