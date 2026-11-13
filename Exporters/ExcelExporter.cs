using ARKode.Core;
using ARKode.Models;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ARKode.Exporters
{
    public static class ExcelExporter
    {
        private static readonly XLColor TitleGreen = XLColor.FromHtml("#005A43");
        private static readonly XLColor TotalGreen = XLColor.FromHtml("#00845F");
        private static readonly XLColor HeaderDark = XLColor.FromHtml("#102235");
        private static readonly XLColor StripeBlue = XLColor.FromHtml("#BDE7F6");
        private static readonly XLColor BorderBlue = XLColor.FromHtml("#4FB3D8");
        private static readonly XLColor White = XLColor.White;

        public static void Export(
            string outputPath,
            ArkModInfo modInfo,
            List<SpawnEntry> entries)
        {
            using XLWorkbook workbook = new XLWorkbook();

            workbook.Style.Font.FontName = "Segoe UI";
            workbook.Style.Font.FontSize = 10;

            CreateItemsSheet(workbook, entries);
            CreateEngramsSheet(workbook, entries);
            CreateDinosWildSheet(workbook, entries);
            CreateDinosTamedSheet(workbook, entries);

            workbook.SaveAs(outputPath);
        }

        private static void CreateItemsSheet(
            XLWorkbook workbook,
            List<SpawnEntry> entries)
        {
            List<SpawnEntry> items = entries
                .Where(x => x.Type == SpawnAssetType.Item)
                .OrderBy(x => x.ClassGroup)
                .ThenBy(x => x.ClassName)
                .ToList();

            string[] headers =
            {
                "Class",
                "Class Name",
                "Blueprint Path",
                "GiveItem Code",
                "GFI Code",
                "Original Folder"
            };

            List<string[]> rows = items.Select(item => new[]
            {
                GetDisplayClass(item),
                item.ClassName,
                item.BlueprintPath,
                item.GiveItemCode,
                item.GfiCode,
                item.OriginalFolder
            }).ToList();

            CreateDataSheet(
                workbook,
                "Items",
                "Items - GiveItem Codes",
                $"Total Items: {items.Count}",
                headers,
                rows
            );
        }

        private static void CreateEngramsSheet(
            XLWorkbook workbook,
            List<SpawnEntry> entries)
        {
            List<SpawnEntry> engrams = entries
                .Where(x => x.Type == SpawnAssetType.Engram)
                .OrderBy(x => x.ClassGroup)
                .ThenBy(x => x.ClassName)
                .ToList();

            string[] headers =
            {
                "Class",
                "Class Name",
                "Blueprint Path",
                "Engram Class",
                "Original Folder"
            };

            List<string[]> rows = engrams.Select(engram => new[]
            {
                GetDisplayClass(engram),
                engram.ClassName,
                engram.BlueprintPath,
                engram.EngramClass,
                engram.OriginalFolder
            }).ToList();

            CreateDataSheet(
                workbook,
                "Engrams",
                "Engrams - Engram Classes",
                $"Total Engrams: {engrams.Count}",
                headers,
                rows
            );
        }

        private static void CreateDinosWildSheet(
            XLWorkbook workbook,
            List<SpawnEntry> entries)
        {
            List<SpawnEntry> dinos = entries
                .Where(x => x.Type == SpawnAssetType.Creature)
                .OrderBy(x => x.ClassGroup)
                .ThenBy(x => x.ClassName)
                .ToList();

            string[] headers =
            {
                "Class",
                "Dino / Class Name",
                "Blueprint Path",
                "Wild SpawnDino Code",
                "Summon Code",
                "Original Folder"
            };

            List<string[]> rows = dinos.Select(dino => new[]
            {
                GetDisplayClass(dino),
                dino.ClassName,
                dino.BlueprintPath,
                dino.WildSpawnCode,
                dino.SummonCode,
                dino.OriginalFolder
            }).ToList();

            CreateDataSheet(
                workbook,
                "Dinos Wild",
                "Dinos — Wild SpawnDino Codes",
                $"Total Dinos: {dinos.Count}",
                headers,
                rows
            );
        }

        private static void CreateDinosTamedSheet(
            XLWorkbook workbook,
            List<SpawnEntry> entries)
        {
            List<SpawnEntry> dinos = entries
                .Where(x => x.Type == SpawnAssetType.Creature)
                .OrderBy(x => x.ClassGroup)
                .ThenBy(x => x.ClassName)
                .ToList();

            string[] headers =
            {
                "Class",
                "Dino / Class Name",
                "Class With _C",
                "GMSummon Code",
                "Original Folder"
            };

            List<string[]> rows = dinos.Select(dino => new[]
            {
                GetDisplayClass(dino),
                dino.ClassName,
                $"{dino.ClassName}_C",
                dino.GmSummonCode,
                dino.OriginalFolder
            }).ToList();

            CreateDataSheet(
                workbook,
                "Dinos Tamed",
                "Dinos — Tamed GMSummon Codes",
                $"Total Dinos: {dinos.Count}",
                headers,
                rows
            );
        }

        private static void CreateDataSheet(
            XLWorkbook workbook,
            string sheetName,
            string title,
            string totalText,
            string[] headers,
            List<string[]> rows)
        {
            IXLWorksheet ws = workbook.Worksheets.Add(sheetName);

            int lastColumn = headers.Length;

            ws.Range(1, 1, 1, lastColumn).Merge();
            ws.Cell(1, 1).Value = title;
            StyleTitle(ws.Range(1, 1, 1, lastColumn));

            ws.Range(2, 1, 2, lastColumn).Merge();
            ws.Cell(2, 1).Value = totalText;
            StyleTotal(ws.Range(2, 1, 2, lastColumn));

            WriteHeader(ws, 3, headers);

            int row = 4;

            foreach (string[] rowValues in rows)
            {
                for (int col = 1; col <= lastColumn; col++)
                {
                    ws.Cell(row, col).Value = rowValues[col - 1];
                }

                row++;
            }

            FinalizeDataSheet(ws, 3, row - 1, lastColumn);
        }

        private static string GetDisplayClass(SpawnEntry entry)
        {
            if (!string.IsNullOrWhiteSpace(entry.ClassGroup))
                return entry.ClassGroup;

            if (!string.IsNullOrWhiteSpace(entry.SubGroup))
                return entry.SubGroup;

            return "(No Class)";
        }

        private static void WriteHeader(
            IXLWorksheet ws,
            int row,
            string[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(row, i + 1).Value = headers[i];
            }

            StyleHeader(ws.Range(row, 1, row, headers.Length));
        }

        private static void FinalizeDataSheet(
            IXLWorksheet ws,
            int headerRow,
            int lastRow,
            int lastColumn)
        {
            int safeLastRow = Math.Max(headerRow, lastRow);

            ws.Range(headerRow, 1, safeLastRow, lastColumn).SetAutoFilter();

            if (lastRow > headerRow)
            {
                StyleDataRange(ws.Range(headerRow + 1, 1, lastRow, lastColumn));
                AddAlternatingRows(ws, headerRow + 1, lastRow, lastColumn);
            }

            ApplyColumnWidths(ws, lastColumn);

            ws.SheetView.FreezeRows(headerRow);

            ws.Row(1).Height = 24;
            ws.Row(2).Height = 22;
            ws.Row(3).Height = 22;
        }

        private static void StyleTitle(IXLRange range)
        {
            range.Style.Fill.BackgroundColor = TitleGreen;
            range.Style.Font.FontColor = White;
            range.Style.Font.Bold = true;
            range.Style.Font.FontSize = 13;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        private static void StyleTotal(IXLRange range)
        {
            range.Style.Fill.BackgroundColor = TotalGreen;
            range.Style.Font.FontColor = White;
            range.Style.Font.Bold = true;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        private static void StyleHeader(IXLRange range)
        {
            range.Style.Fill.BackgroundColor = HeaderDark;
            range.Style.Font.FontColor = White;
            range.Style.Font.Bold = true;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.OutsideBorderColor = XLColor.FromHtml("#0B1724");
            range.Style.Border.InsideBorderColor = XLColor.FromHtml("#0B1724");
        }

        private static void StyleDataRange(IXLRange range)
        {
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Alignment.WrapText = false;

            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.OutsideBorderColor = BorderBlue;
            range.Style.Border.InsideBorderColor = BorderBlue;
        }

        private static void AddAlternatingRows(
            IXLWorksheet ws,
            int firstRow,
            int lastRow,
            int lastColumn)
        {
            if (lastRow < firstRow)
                return;

            for (int row = firstRow; row <= lastRow; row++)
            {
                XLColor color = (row - firstRow) % 2 == 0
                    ? StripeBlue
                    : XLColor.White;

                ws.Range(row, 1, row, lastColumn).Style.Fill.BackgroundColor = color;
            }
        }

        private static void ApplyColumnWidths(IXLWorksheet ws, int lastColumn)
        {
            if (lastColumn >= 1)
                ws.Column(1).Width = 24;

            if (lastColumn >= 2)
                ws.Column(2).Width = 42;

            if (lastColumn >= 3)
                ws.Column(3).Width = 80;

            if (lastColumn >= 4)
                ws.Column(4).Width = 95;

            if (lastColumn >= 5)
                ws.Column(5).Width = 58;

            if (lastColumn >= 6)
                ws.Column(6).Width = 45;

            ws.Rows().Height = 20;

            ws.Columns().Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            for (int col = 1; col <= lastColumn; col++)
            {
                ws.Column(col).Style.Alignment.WrapText = false;
            }
        }
    }
}