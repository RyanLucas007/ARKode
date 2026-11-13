using ARKode.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ARKode.Core
{
    public class SpawnCodeScanner
    {
        public List<SpawnEntry> Scan(
            ArkModInfo modInfo,
            int itemQuantity,
            int itemQuality,
            int dinoLevel,
            bool excludeBaseAssets)
        {
            List<SpawnEntry> entries = new List<SpawnEntry>();

            // ASA plugin assets normally live inside the plugin's physical Content folder.
            // Scan there to avoid treating non-content plugin files as spawnable assets.
            string contentFolder = Path.Combine(modInfo.RootPath, "Content");
            string scanRoot = modInfo.GameType == ArkGameType.SurvivalAscended &&
                              Directory.Exists(contentFolder)
                ? contentFolder
                : modInfo.RootPath;

            string[] assetFiles = Directory.GetFiles(
                scanRoot,
                "*.uasset",
                SearchOption.AllDirectories
            );

            foreach (string file in assetFiles)
            {
                string className = Path.GetFileNameWithoutExtension(file);

                if (string.IsNullOrWhiteSpace(className))
                    continue;

                if (excludeBaseAssets && className.Contains("Base", StringComparison.OrdinalIgnoreCase))
                    continue;

                string blueprintPath = BlueprintPathBuilder.Build(modInfo, file);

                string originalFolder = GetOriginalFolder(modInfo.RootPath, file);
                FolderGroups groups = GetFolderGroups(originalFolder);

                if (className.StartsWith("EngramEntry", StringComparison.OrdinalIgnoreCase))
                {
                    entries.Add(CreateEngramEntry(className, blueprintPath, groups, originalFolder));
                    continue;
                }

                if (className.StartsWith("PrimalItem", StringComparison.OrdinalIgnoreCase))
                {
                    entries.Add(CreateItemEntry(className, blueprintPath, itemQuantity, itemQuality, groups, originalFolder));
                    continue;
                }

                if (className.Contains("Character_BP", StringComparison.OrdinalIgnoreCase))
                {
                    entries.Add(CreateCreatureEntry(className, blueprintPath, dinoLevel, groups, originalFolder));
                    continue;
                }
            }

            return entries
                .OrderBy(x => x.Type)
                .ThenBy(x => x.ClassGroup)
                .ThenBy(x => x.ClassName)
                .ToList();
        }

        private static string GetOriginalFolder(string modRootPath, string assetFilePath)
        {
            string? folder = Path.GetDirectoryName(assetFilePath);

            if (string.IsNullOrWhiteSpace(folder))
                return string.Empty;

            if (folder.StartsWith(modRootPath, StringComparison.OrdinalIgnoreCase))
            {
                folder = folder.Substring(modRootPath.Length);
            }

            return folder
                .TrimStart('\\', '/')
                .Replace("\\", "/");
        }

        private static FolderGroups GetFolderGroups(string originalFolder)
        {
            if (string.IsNullOrWhiteSpace(originalFolder))
            {
                return new FolderGroups
                {
                    ClassGroup = "(No Class)",
                    SubGroup = string.Empty
                };
            }

            string[] parts = originalFolder
                .Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (parts.Length == 0)
            {
                return new FolderGroups
                {
                    ClassGroup = "(No Class)",
                    SubGroup = string.Empty
                };
            }

            string[] ignoredFolders =
            {
                "Content"
            };

            parts = parts
                .Where(x => !ignoredFolders.Any(y => string.Equals(x, y, StringComparison.OrdinalIgnoreCase)))
                .ToArray();

            if (parts.Length == 0)
            {
                return new FolderGroups
                {
                    ClassGroup = "(No Class)",
                    SubGroup = string.Empty
                };
            }

            string[] knownRootFolders =
            {
                "Dinos",
                "Creatures",
                "Items",
                "Structures",
                "Weapons",
                "Armor",
                "Resources",
                "Consumables",
                "Engrams",
                "Buffs",
                "Effects",
                "Blueprints",
                "Systems"
            };

            bool startsWithKnownRoot = knownRootFolders
                .Any(x => string.Equals(x, parts[0], StringComparison.OrdinalIgnoreCase));

            if (startsWithKnownRoot && parts.Length >= 2)
            {
                return new FolderGroups
                {
                    ClassGroup = parts[1],
                    SubGroup = parts.Length >= 3 ? parts[2] : string.Empty
                };
            }

            return new FolderGroups
            {
                ClassGroup = parts[0],
                SubGroup = parts.Length >= 2 ? parts[1] : string.Empty
            };
        }

        private SpawnEntry CreateEngramEntry(
            string className,
            string blueprintPath,
            FolderGroups groups,
            string originalFolder)
        {
            return new SpawnEntry
            {
                Type = SpawnAssetType.Engram,
                ClassName = className,
                BlueprintPath = blueprintPath,
                EngramClass = $"{className}_C",
                ClassGroup = groups.ClassGroup,
                SubGroup = groups.SubGroup,
                OriginalFolder = originalFolder
            };
        }

        private SpawnEntry CreateItemEntry(
            string className,
            string blueprintPath,
            int itemQuantity,
            int itemQuality,
            FolderGroups groups,
            string originalFolder)
        {
            string giveItemCode =
                $"admincheat GiveItem \"Blueprint'{blueprintPath}'\" {itemQuantity} {itemQuality} 0";

            return new SpawnEntry
            {
                Type = SpawnAssetType.Item,
                ClassName = className,
                BlueprintPath = blueprintPath,
                GiveItemCode = giveItemCode,
                // GFI is convenient, but full GiveItem is more precise if names collide.
                GfiCode = $"admincheat GFI {className}_C {itemQuantity} {itemQuality} 0",
                ClassGroup = groups.ClassGroup,
                SubGroup = groups.SubGroup,
                OriginalFolder = originalFolder
            };
        }

        private SpawnEntry CreateCreatureEntry(
            string className,
            string blueprintPath,
            int dinoLevel,
            FolderGroups groups,
            string originalFolder)
        {
            string wildSpawnCode =
                $"admincheat SpawnDino \"Blueprint'{blueprintPath}'\" 500 0 0 {dinoLevel}";

            string gmSummonCode =
                $"admincheat GMSummon \"{className}_C\" {dinoLevel}";

            return new SpawnEntry
            {
                Type = SpawnAssetType.Creature,
                ClassName = className,
                BlueprintPath = blueprintPath,
                WildSpawnCode = wildSpawnCode,
                // Summon uses a short class name and spawns a random-level wild creature.
                SummonCode = $"admincheat Summon {className}_C",
                GmSummonCode = gmSummonCode,
                ClassGroup = groups.ClassGroup,
                SubGroup = groups.SubGroup,
                OriginalFolder = originalFolder
            };
        }

        private class FolderGroups
        {
            public string ClassGroup { get; set; } = string.Empty;

            public string SubGroup { get; set; } = string.Empty;
        }
    }
}