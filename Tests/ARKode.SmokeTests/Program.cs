using ARKode.Core;
using ARKode.Models;

string sandbox = Path.Combine(Path.GetTempPath(), "ARKodePathTests_" + Guid.NewGuid().ToString("N"));

try
{
    // ASA: the physical Content folder is not part of the runtime mount path.
    string asa = Path.Combine(sandbox, "ShooterGame", "Mods", "MyASAPlugin");
    Directory.CreateDirectory(asa);
    File.WriteAllText(Path.Combine(asa, "MyASAPlugin.uplugin"), "{}");
    string asaItem = CreateAsset(asa, "Content", "Items", "PrimalItem_Test.uasset");
    string asaDino = CreateAsset(asa, "Content", "Dinos", "Rex_Character_BP.uasset");
    CreateAsset(asa, "Content", "Items", "PrimalItem_BaseTest.uasset");

    ArkModInfo asaMod = ArkModDetector.Detect(asa);
    Equal(ArkGameType.SurvivalAscended, asaMod.GameType, "ASA detection");
    Equal("MyASAPlugin", asaMod.ModName, "ASA plugin name");
    Equal("/MyASAPlugin/Items/PrimalItem_Test.PrimalItem_Test",
        BlueprintPathBuilder.Build(asaMod, asaItem), "ASA item path");
    Equal("/MyASAPlugin/Dinos/Rex_Character_BP.Rex_Character_BP",
        BlueprintPathBuilder.Build(asaMod, asaDino), "ASA creature path");
    Equal(asa, ArkModDetector.Detect(Path.Combine(asa, "Content")).RootPath,
        "Selecting ASA Content folder maps to the plugin root");

    List<SpawnEntry> asaEntries = new SpawnCodeScanner().Scan(asaMod, 3, 0, 120, true);
    Equal(2, asaEntries.Count, "Exclude Base assets");
    SpawnEntry item = asaEntries.Single(x => x.Type == SpawnAssetType.Item);
    SpawnEntry dino = asaEntries.Single(x => x.Type == SpawnAssetType.Creature);
    Equal("admincheat GiveItem \"Blueprint'/MyASAPlugin/Items/PrimalItem_Test.PrimalItem_Test'\" 3 0 0",
        item.GiveItemCode, "ASA GiveItem");
    Equal("admincheat GFI PrimalItem_Test_C 3 0 0", item.GfiCode, "ASA GFI");
    Equal("admincheat SpawnDino \"Blueprint'/MyASAPlugin/Dinos/Rex_Character_BP.Rex_Character_BP'\" 500 0 0 120",
        dino.WildSpawnCode, "ASA SpawnDino");
    Equal("admincheat Summon Rex_Character_BP_C", dino.SummonCode, "ASA Summon");
    Equal("admincheat GMSummon \"Rex_Character_BP_C\" 120", dino.GmSummonCode,
        "GMSummon unchanged");

    // ASE: keep the legacy /Game/Mods/<mod> mount point.
    string ase = Path.Combine(sandbox, "LegacyShooterGame", "Content", "Mods", "LegacyMod");
    string aseItem = CreateAsset(ase, "Items", "PrimalItem_Legacy.uasset");
    string aseDino = CreateAsset(ase, "Dinos", "Dodo_Character_BP.uasset");
    ArkModInfo aseMod = ArkModDetector.Detect(ase);
    Equal(ArkGameType.SurvivalEvolved, aseMod.GameType, "ASE detection");
    Equal("/Game/Mods/LegacyMod/Items/PrimalItem_Legacy.PrimalItem_Legacy",
        BlueprintPathBuilder.Build(aseMod, aseItem), "ASE item path");
    Equal("/Game/Mods/LegacyMod/Dinos/Dodo_Character_BP.Dodo_Character_BP",
        BlueprintPathBuilder.Build(aseMod, aseDino), "ASE creature path");

    Console.WriteLine("PASS: ASA and ASE path/command smoke tests.");
}
finally
{
    if (Directory.Exists(sandbox))
        Directory.Delete(sandbox, recursive: true);
}

static string CreateAsset(string root, params string[] relative)
{
    string file = Path.Combine(new[] { root }.Concat(relative).ToArray());
    Directory.CreateDirectory(Path.GetDirectoryName(file)!);
    File.WriteAllBytes(file, Array.Empty<byte>());
    return file;
}

static void Equal<T>(T expected, T actual, string testName)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new Exception($"FAIL {testName}: expected [{expected}], got [{actual}]");
    Console.WriteLine("PASS " + testName);
}
