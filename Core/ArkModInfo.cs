using ARKode.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ARKode.Core
{
    public class ArkModInfo
    {
        public string RootPath { get; set; } = string.Empty;
        public string ModName { get; set; } = string.Empty;
        public ArkGameType GameType { get; set; } = ArkGameType.Unknown;
    }
}
