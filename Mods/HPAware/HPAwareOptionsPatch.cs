using System;
using System.Collections.Generic;
using System.Reflection;
using JAtRT.Core;
using JAtRT.Core.MonoMod;
using Terraria.ModLoader;
using Terraria.ModLoader.Config.UI;
using JAtRT.Core.Config;

public class HPAwareOptionsPatch : OnPatcher
{
    private delegate void Orig(ConfigElement self);

    private static readonly Dictionary<string, Dictionary<string, string>> Fields = new()
    {
        ["HurtOverlayType"] = new()
        {
            ["HPOverlay"] = "HPOverlay",
            ["NewHPOverlay"] = "NewHPOverlay",
            ["HPOverlayFlat"] = "HPOverlayFlat",
        },

        ["LowHpSound"] = new()
        {
            ["Bell"] = "Bell",
            ["Heartbeat"] = "Heartbeat",
            ["Mana Chirp"] = "ManaChirp",
            ["Click"] = "Click",
            ["Bell (No Pitch)"] = "BellNoPitch",
        },

        ["BuffLayout"] = new()
        {
            ["Most recent only"] = "MostRecentOnly",
            ["Horizontal"] = "Horizontal",
            ["Vertical"] = "Vertical",
        },
    };

    public override bool AutoLoad => ModLoader.HasMod("HPAware") && JARTLocalizationConf.Instance.HPAwareLocalization;
    public override MethodBase ModifiedMethod => OptionStringsHelper.OnBindMethod;
    public override Delegate Delegate => (Orig orig, ConfigElement self) =>
    {
        orig(self);
        OptionStringsHelper.Apply(self, "HPAware.Modconfig", Fields, "Mods.JAtRT.ModCompat.HPAware");
    };
}
