using ARKode.Core;
using System;
using System.Collections.Generic;
using System.Text;
using ARKode.Models;

namespace ARKode.Exporters
{
    public static class TxtExporter
    {
        public static void Export(
            string outputPath,
            ArkModInfo modInfo,
            List<SpawnEntry> entries
            )
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("ARKode - ARK Spawn Code Generator");
            sb.AppendLine($"Mod: {modInfo.ModName}");
            sb.AppendLine($"Game: {ArkModDetector.GetGameTypeName(modInfo.GameType)}");
            sb.AppendLine($"Generated At: {DateTime.Now}");
            sb.AppendLine();

            WriteEngrams(sb, entries);
            WriteItems(sb, entries);
            WriteCreaturesWild(sb, entries);
            WriteCreaturesGmSummon(sb, entries);

            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
        }

        private static void WriteEngrams(StringBuilder sb, List<SpawnEntry> entries)
        {
            sb.AppendLine("=================================================");
            sb.AppendLine("Engrams");
            sb.AppendLine("=================================================");

            foreach (SpawnEntry entry in entries.Where(x => x.Type == SpawnAssetType.Engram))
            {
                sb.AppendLine(entry.EngramClass);
            }

            sb.AppendLine();
        }

        private static void WriteItems(StringBuilder sb, List<SpawnEntry> entries)
        {
            sb.AppendLine("=================================================");
            sb.AppendLine("Items");
            sb.AppendLine("=================================================");

            foreach (SpawnEntry entry in entries.Where(x => x.Type == SpawnAssetType.Item))
            {
                sb.AppendLine(entry.ClassName);
                sb.AppendLine(entry.GiveItemCode);
                sb.AppendLine(entry.GfiCode);
                sb.AppendLine();
            }
        }

        private static void WriteCreaturesWild(StringBuilder sb, List<SpawnEntry> entries)
        {
            sb.AppendLine("=================================================");
            sb.AppendLine("Creatures - Wild Spawn");
            sb.AppendLine("=================================================");
            foreach (SpawnEntry entry in entries.Where(x => x.Type == SpawnAssetType.Creature))
            {
                sb.AppendLine(entry.ClassName);
                sb.AppendLine(entry.WildSpawnCode);
                sb.AppendLine(entry.SummonCode);
                sb.AppendLine();
            }
        }

        private static void WriteCreaturesGmSummon(StringBuilder sb, List<SpawnEntry> entries)
        {
            sb.AppendLine("=================================================");
            sb.AppendLine("Creatures - GMSummon / Tamed Spawn");
            sb.AppendLine("=================================================");

            foreach (SpawnEntry entry in entries.Where(x => x.Type == SpawnAssetType.Creature))
            {
                sb.AppendLine(entry.ClassName);
                sb.AppendLine(entry.GmSummonCode);
                sb.AppendLine();
            }
        }

    }
}
