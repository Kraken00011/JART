using System;
using System.Reflection;
using JAtRT.Core.MonoMod;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config.UI;
using JAtRT.Core.Config;

public class MissSoundPresetPatch : OnPatcher
{
    private delegate void Orig(ConfigElement self);

    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    public override bool AutoLoad => ModLoader.HasMod("RagnarokMod") && JARTLocalizationConf.Instance.RagnarokModLocalization;

    public override MethodBase ModifiedMethod => typeof(ConfigElement).Assembly
        .GetType("Terraria.ModLoader.Config.UI.EnumElement2")
        ?.GetMethod("OnBind", Flags);

    public override Delegate Delegate => (Orig orig, ConfigElement self) =>
    {
        orig(self);

        var member = (PropertyFieldWrapper)typeof(ConfigElement).GetProperty("MemberInfo", Flags).GetValue(self);
        if (member.Type.FullName != "RagnarokMod.Common.Configs.MissSoundPreset")
            return;

        var type = self.GetType();
        var labels = (string[])type.GetField("valueStrings", Flags).GetValue(self);
        var names = Enum.GetNames(member.Type);
        for (int i = 0; i < names.Length; i++)
            labels[i] = Language.GetTextValue($"Mods.JAtRT.ModCompat.Ragnarok.MissSoundPreset.{names[i]}");

        var item = typeof(ConfigElement).GetProperty("Item", Flags).GetValue(self);
        int index = Array.IndexOf(Enum.GetValues(member.Type), member.GetValue(item));
        if (index < 0)
            return;

        var button = type.GetProperty("OptionChoice", Flags).GetValue(self);
        button.GetType().GetMethod("SetText", new[] { typeof(string) }).Invoke(button, new object[] { labels[index] });
    };
}
