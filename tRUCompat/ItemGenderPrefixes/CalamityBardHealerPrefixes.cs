using Terraria.Localization;
using Terraria.ModLoader;
using JAtRT.Core.Config;

internal class CalamityBardHealerPrefixes : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("CalamityBardHealer") && ModLoader.HasMod("CalamityRuTranslate") && JARTLocalizationConf.Instance.CalamityBardHealerLocalization && Language.ActiveCulture.Name == "ru-RU";
    public override void PostSetupContent()
    {
        ModLoader.TryGetMod("CalamityRuTranslate", out Mod tru);
        ModLoader.TryGetMod("CalamityBardHealer", out Mod calamityBH);

        if (tru != null && calamityBH != null)
        {
            tru.Call("AddFeminineItems", calamityBH, new string[]
            {
                "AnahitasArpeggio",
                "DeathAdder",
                "DesertedDrugDeal",
                "Disaster",
                "DryMouth",
                "Duality",
                "FeralKeytar",
                "FilthyFlute",
                "Gashadokuro",
                "HarmonyoftheOldGod",
                "HarpY",
                "IrradiatedKusarigama",
                "ScrapGuitar",
                "ScuffedKeytar",
                "Singularity",
                "SongoftheAncients",
                "SongoftheCosmos",
                "SongoftheElements",
                "Syzygy",
                "TheWindmill",
                "TidalForce",
                "TreeWhisperersHarp",
                "Trinity",
                "Violince",
                "WilloftheRagnarok"
            });

            tru.Call("AddNeuterItems", calamityBH, new string[]
            {
                "ChristmasCarol",
                "PurgatoriumPandemonium",
                "ReturntoSludge",
                "SARS",
                "SlagFurysIntent",
                "StarCluster",
                "Supercluster"
            });
            
            tru.Call("AddPluralItems", calamityBH, new string[]
            {
                "ArcticReinforcement",
                "BigBangCymbals",
                "DustDevilDrums",
                "InfestedCastanet",
                "SymphonicFabrications",
                "TectonicPlates"
            });
        }
    }
}