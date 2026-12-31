using System;
using System.Collections.Generic;
using System.Reflection;
using JAtRT.Core;
using JAtRT.Core.MonoMod;
using Terraria.ModLoader;
using Terraria.ModLoader.Config.UI;
using JAtRT.Core.Config;

public class CorruptionBossOptionsPatch : OnPatcher
{
    private delegate void Orig(ConfigElement self);

    private static readonly Dictionary<string, Dictionary<string, string>> Fields = new()
    {
        ["forcedAI"] = new()
        {
            ["Default"] = "Default",
            ["Classic"] = "Classic",
            ["Expert"] = "Expert",
            ["EX"] = "EX",
        },
    };

    public override bool AutoLoad => ModLoader.HasMod("CorruptionBoss") && JARTLocalizationConf.Instance.CorruptionBossLocalization;
    public override MethodBase ModifiedMethod => OptionStringsHelper.OnBindMethod;
    public override Delegate Delegate => (Orig orig, ConfigElement self) =>
    {
        orig(self);
        OptionStringsHelper.Apply(self, "CorruptionBoss.Config", Fields, "Mods.JAtRT.ModCompat.CorruptionBoss");
    };
}
