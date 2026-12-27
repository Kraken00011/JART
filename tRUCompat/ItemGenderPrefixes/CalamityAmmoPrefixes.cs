using Terraria.Localization;
using Terraria.ModLoader;
using JAtRT.Core.Config;

internal class CalamityAmmoPrefixes : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("CalamityAmmo") && ModLoader.HasMod("CalamityRuTranslate") && JARTLocalizationConf.Instance.CalamityAmmoFix && Language.ActiveCulture.Name == "ru-RU";
    public override void PostSetupContent()
    {
        ModLoader.TryGetMod("CalamityRuTranslate", out Mod tru);
        ModLoader.TryGetMod("CalamityAmmo", out Mod calAmmo);

        tru.Call("AddFeminineItems", calAmmo, new string[]
        {
            "AutoCalculationCoil",
            "FastHolster",
            "FrigidCoil",
            "ModifiedCoil",
            "MushroomUnitedNations",
            "ScorchingCoil",
            "TransformerCoil",
            "WulfrumCoil",
            "SpectreRifle"
        });

        tru.Call("AddPluralItems", calAmmo, new string[]
        {
            "InfectedCrabGill"
        });
    }
}