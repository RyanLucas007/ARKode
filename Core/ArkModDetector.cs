using System;
using System.Collections.Generic;
using System.Text;
using ARKode.Models;

namespace ARKode.Core
{
    public static class ArkModDetector
    {
        public static ArkModInfo Detect(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("A pasta do mod não foi informada.");

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException("A pasta informada não existe");

            string normalizedPath = folderPath.Replace("\\", "/").ToLowerInvariant();

            ArkGameType gameType = ArkGameType.Unknown;

            if (normalizedPath.Contains("/content/mods/"))
            {
                gameType = ArkGameType.SurvivalEvolved;
            }
            else if (normalizedPath.Contains("/shootergame/mods/"))
            {
                gameType = ArkGameType.SurvivalAscended;
            }

            string modName = new DirectoryInfo(folderPath).Name;

            return new ArkModInfo
            {
                RootPath = folderPath,
                ModName = modName,
                GameType = gameType
            };
        }

        public static string GetGameTypeName(ArkGameType gameType)
        {
            return gameType switch
            {
                ArkGameType.SurvivalEvolved => "Ark Survival Evolved",
                ArkGameType.SurvivalAscended => "Ark Survival Ascended",
                _ => "Desconhecido"
            };
        }
    }
}
