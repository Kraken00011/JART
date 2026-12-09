using System.Collections.Generic;
using JAtRT.Core.Config;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

public partial class RagnarokGlobalItem : GlobalItem
{
    /// <summary>
    // когда навайбкодил    хорошо
    // (вообще я хотел написать сам, но вариант клода оказался лучше)
    /// <summary>
    private const string bardBonus = "Hitting an enemy with an asteroid has an 5% chance to apply a random empowerment on level 1 to 3\nPressing the 'Armor Ability' key will exhaust the asteroids to replenish 100 inspiration and apply all resource empowerments on level 4";
    private const string healerBonus = "Hitting an enemy with an asteroid has an 5% chance to drop a heart\nPressing the 'Armor Ability' key will use up the asteroids to replenish 50 health and grants you a lifeshield of 100";
    private const string exhausted = "The power of your asteroids is currently exhausted";

    public override bool IsLoadingEnabled(Mod mod) => Language.ActiveCulture.Name == "ru-RU" && ModLoader.HasMod("RagnarokMod") && JARTLocalizationConf.Instance.RagnarokModLocalization;

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        foreach (TooltipLine tooltip in tooltips)
        {
            if (tooltip.Mod == "RagnarokMod" && tooltip.Name == "RagnarokMod:AltHint")
            {
                if (item.type == ModContent.Find<ModItem>("RagnarokMod/ElementalReaper").Type)
                    tooltip.Text = "";

                else
                    tooltip.Text = "Удерживайте LeftControl для просмотра информации о баффах и дебаффах";
            }

            if (tooltip.Mod != "Terraria" || tooltip.Name != "SetBonus")
                continue;

            bool bard = tooltip.Text.Contains(bardBonus);
            bool healer = tooltip.Text.Contains(healerBonus);
            bool intergelAll = tooltip.Text.Contains(Language.GetTextValue("Mods.CatalystMod.ArmorSetBonus.IntergelacticMelee"));

            if (intergelAll)
                tooltip.Text = tooltip.Text.Replace("четырьмя", "двумя");

            if (bard)
                tooltip.Text = tooltip.Text.Replace(bardBonus, Language.GetTextValue("Mods.JAtRT.ModCompat.Ragnarok.ArmorSetBonuses.IntergelacticRobohelm"));

            if (healer)
                tooltip.Text = tooltip.Text.Replace(healerBonus, Language.GetTextValue("Mods.JAtRT.ModCompat.Ragnarok.ArmorSetBonuses.IntergelacticRamhelm"));

            tooltip.Text = tooltip.Text.Replace(exhausted, "Сила ваших астероидов временно угасла");
        }
    }
}