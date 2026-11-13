namespace ARKode.Models
{
    public class SpawnEntry
    {
        public SpawnAssetType Type { get; set; }

        public string ClassName { get; set; } = string.Empty;

        public string BlueprintPath { get; set; } = string.Empty;

        public string EngramClass { get; set; } = string.Empty;

        public string GiveItemCode { get; set; } = string.Empty;

        public string GfiCode { get; set; } = string.Empty;

        public string WildSpawnCode { get; set; } = string.Empty;

        public string SummonCode { get; set; } = string.Empty;

        public string GmSummonCode { get; set; } = string.Empty;

        public string ClassGroup { get; set; } = string.Empty;

        public string SubGroup { get; set; } = string.Empty;

        public string OriginalFolder { get; set; } = string.Empty;
    }
}