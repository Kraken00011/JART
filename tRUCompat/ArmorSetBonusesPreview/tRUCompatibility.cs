using System;
using Terraria.Localization;
using Terraria.ModLoader;
using Consolaria;
using Consolaria.Content.NPCs.Bosses.EternalHorror;
using Terraria;

internal class tRUCompatibility : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod) => Language.ActiveCulture.Name == "ru-RU";
    public override void PostSetupContent()
    {
        ModLoader.TryGetMod("CalamityRuTranslate", out Mod tru);
        ModLoader.TryGetMod("Consolaria", out Mod cons);

        if (tru != null)
        {
            tru.Call("AddFeminineItems", cons, new string[]
            {
                "RomanCandle",
                "FeatherStorm",
                "GreatDrumstick",
                "Tizona",
                "EggCannon",
                "Sharanga",
                "ScytheFantasma",
                "PortableSpecialCorn"
            });

            tru.Call("AddNeuterItems", cons, new string[]
            {
                "ValentineRing",
                "AlbinoMandible",
                "Tonbogiri",
                "DragonBreath",
                "Omunikodo"
            });

            tru.Call("AddPluralItems", cons, new string[]
            {
                "SparklyWings"
            });

            tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("AncientPhantasmalHeadgear").Type, (Func<string>)(() =>
                Language.GetTextValue("Mods.Consolaria.Items.PhantasmalHeadgear.SetBonus")
            ));

            tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("PhantasmalHeadgear").Type, (Func<string>)(() =>
                Language.GetTextValue("Mods.Consolaria.Items.PhantasmalHeadgear.SetBonus")
            ));

            tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("AncientDragonMask").Type, (Func<string>)(() =>
                Language.GetTextValue("Mods.Consolaria.Items.DragonMask.SetBonus")
            ));

            tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("DragonMask").Type, (Func<string>)(() =>
                Language.GetTextValue("Mods.Consolaria.Items.DragonMask.SetBonus")
            ));

            tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("OstaraHat").Type, (Func<string>)(() =>
                Language.GetTextValue("Mods.Consolaria.Items.OstaraHat.SetBonus")
            ));

            tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("AncientWarlockHood").Type, (Func<string>)(() =>
                Language.GetTextValue("Mods.Consolaria.Items.WarlockHood.SetBonus")
            ));

            tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("WarlockHood").Type, (Func<string>)(() =>
                Language.GetTextValue("Mods.Consolaria.Items.WarlockHood.SetBonus")
            ));

            tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("AncientTitanHelmet").Type, (Func<string>)(() =>
                Language.GetTextValue("Mods.Consolaria.Items.TitanHelmet.SetBonus", Helper.ArmorSetBonusKey)
            ));

            tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("TitanHelmet").Type, (Func<string>)(() =>
                Language.GetTextValue("Mods.Consolaria.Items.TitanHelmet.SetBonus", Helper.ArmorSetBonusKey)
            ));

            if (ModLoader.HasMod("ThoriumMod"))
            {
                tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("OldSeraphimHelmet").Type, (Func<string>)(() =>
                    Language.GetTextValue("Mods.Consolaria.Items.SeraphimHelmet.SetBonus")
                ));

                tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("SeraphimHelmet").Type, (Func<string>)(() =>
                    Language.GetTextValue("Mods.Consolaria.Items.SeraphimHelmet.SetBonus")
                ));

                tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("OldSirenHelmet").Type, (Func<string>)(() =>
                    Language.GetTextValue("Mods.Consolaria.Items.SirenHelmet.SetBonus")
                ));

                tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("SirenHelmet").Type, (Func<string>)(() =>
                    Language.GetTextValue("Mods.Consolaria.Items.SirenHelmet.SetBonus")
                ));

                tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("OldViperHelmet").Type, (Func<string>)(() =>
                    Language.GetTextValue("Mods.Consolaria.Items.ViperHelmet.SetBonus", Main.getGoodWorld ? 33 : 10)
                ));

                tru.Call("AddArmorSetBonusPreview", cons.Find<ModItem>("ViperHelmet").Type, (Func<string>)(() =>
                    Language.GetTextValue("Mods.Consolaria.Items.ViperHelmet.SetBonus", Main.getGoodWorld ? 33 : 10)
                ));
            }
        }
    }
}
