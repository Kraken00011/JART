using Terraria.Localization;
using Terraria.ModLoader;
using JAtRT.Core.Config;

internal class SpiritBardHealerPrefixes : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod) => JARTLocalizationConf.Instance.SpiritBardHealerLocalization && Language.ActiveCulture.Name == "ru-RU";
    public override void PostSetupContent()
    {
        ModLoader.TryGetMod("CalamityRuTranslate", out Mod tru);
        ModLoader.TryGetMod("SpiritBardHealer", out Mod spiritBH);

        if (tru != null && spiritBH != null)
        {
            tru.Call("AddFeminineItems", spiritBH, new string[]
            {
                "CryoliteSnowflake",
                "Dredgenade",
                "DuskSerenade",
                "FloranHarp",
                "FloranScythe",
                "LavenderAcupuncture",
                "LodestoneMegaMace",
                "ScarabSong",
                "ShootingStar",
                "StarScythe",
                "ValadiumStunGun",
                "VolcanicLightning"
            });

            tru.Call("AddNeuterItems", spiritBH, new string[]
            {
                "FloranJavelin"
            });

            tru.Call("AddPluralItems", spiritBH, new string[]
            {
                "BolatilusShells"
            });
        }
    }
}