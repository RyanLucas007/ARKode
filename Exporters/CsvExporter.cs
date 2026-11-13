using System;
using System.Collections.Generic;
using System.Text;
using ARKode.Models;

namespace ARKode.Exporters
{
    public static class CsvExporter
    {
        public static void Export(string outputPath, List<SpawnEntry> entries)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("sep=;");
            sb.AppendLine(
                "Type;" + 
                "Class Name;" + 
                "Blueprint Path;" + 
                "Engram Class;" + 
                "GiveItem Code;" +
                "GFI Code;" +
                "Wild SpawnDino Code;" +
                "Summon Code;" + 
                "GMSummon Code"
            );

            foreach (SpawnEntry entry in entries)
            {
                sb.AppendLine(
                    Csv(entry.Type.ToString()) + ";" +
                    Csv(entry.ClassName) + ";" +
                    Csv(entry.BlueprintPath) + ";" +
                    Csv(entry.EngramClass) + ";" +
                    Csv(entry.GiveItemCode) + ";" +
                    Csv(entry.GfiCode) + ";" +
                    Csv(entry.WildSpawnCode) + ";" +
                    Csv(entry.SummonCode) + ";" +
                    Csv(entry.GmSummonCode)
                );
            }

            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
        }

        private static string Csv(string value)
        {
            if (value == null)
                value = string.Empty;

            value = value.Replace("\"", "\"\"");

            return $"\"{value}\"";
        }
    }
}
