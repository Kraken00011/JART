using System;
using Terraria.Localization;
using Terraria.ModLoader;
using JAtRT.Core.Config;

internal class RagnarokModSetBonuses : ModSystem
{
    // ахуеть
    private static string Intergelactic() => Language.GetTextValue("Mods.CatalystMod.ArmorSetBonus.IntergelacticMelee", "клавишу [Межгалактический бонус комплекта]") + "\n";

    private static string Victide() => "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.PreHardmode.VictideBreastplate.CommonSetBonus");

    private static string GodSlayer() => "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.PostMoonLord.GodSlayerChestplate.CommonSetBonus", "клавишу [Пространственный скачок]", 45);

    private static string Own(string item) => Language.GetTextValue($"Mods.RagnarokMod.Items.{item}.SetBonus");

    private static string Auric(string item) => Language.GetTextValue($"Mods.RagnarokMod.Items.{item}.{(ModLoader.HasMod("ThoriumRework") ? "SetBonusHelheim" : "SetBonus")}");

    public override bool IsLoadingEnabled(Mod mod) => JARTLocalizationConf.Instance.RagnarokModLocalization;

    public override void PostSetupContent()
    {
        if (!ModLoader.TryGetMod("CalamityRuTranslate", out Mod tru) || !ModLoader.TryGetMod("RagnarokMod", out Mod rag))
            return;

        void Add(string item, Func<string> text) => tru.Call("AddArmorSetBonusPreview", rag.Find<ModItem>(item).Type, text);

        Add("TarragonShroud", () => Own("TarragonShroud"));
        Add("TarragonCowl", () => Own("TarragonCowl"));

        Add("AerospecBard", () => Own("AerospecBard"));
        Add("AerospecHealer", () => Own("AerospecHealer"));

        Add("AuricTeslaFrilledHelmet", () => Auric("AuricTeslaFrilledHelmet"));
        Add("AuricTeslaHealerHead", () => Auric("AuricTeslaHealerHead"));

        Add("BloodflareHeadBard", () => Own("BloodflareHeadBard"));
        Add("BloodflareHeadHealer", () => Own("BloodflareHeadHealer"));

        Add("StatigelHeadBard", () => Own("StatigelHeadBard"));
        Add("StatigelHeadHealer", () => Own("StatigelHeadHealer"));

        Add("VictideHeadBard", () => Own("VictideHeadBard") + Victide());
        Add("VictideHeadHealer", () => Own("VictideHeadHealer") + Victide());

        Add("DaedalusHeadBard", () => Own("DaedalusHeadBard"));
        Add("DaedalusHeadHealer", () => Own("DaedalusHeadHealer"));

        Add("NightfallenHelmet", () => Own("NightfallenHelmet"));
        Add("SilvaHeadHealer", () => Own("SilvaHeadHealer"));

        Add("GodSlayerHeadBard", () => Own("GodSlayerHeadBard") + GodSlayer());

        if (ModLoader.HasMod("CatalystMod"))
        {
            Add("IntergelacticRobohelm", () => Intergelactic() + Language.GetTextValue("Mods.JAtRT.ModCompat.Ragnarok.ArmorSetBonuses.IntergelacticRobohelm"));
            Add("IntergelacticRamhelm", () => Intergelactic() + Language.GetTextValue("Mods.JAtRT.ModCompat.Ragnarok.ArmorSetBonuses.IntergelacticRamhelm"));
        }
    }
}