using System;
using System.Reflection;
using JAtRT.Core;
using JAtRT.Core.MonoMod;
using Terraria.Localization;
using Terraria.ModLoader;
using JAtRT.Core.Config;

namespace JAtRT.Mods.Cleffy;

public abstract class ScaleTextPatch : OnPatcher
{
    private delegate string Orig(object self);

    private readonly string _scale;
    private readonly string _property;

    protected ScaleTextPatch(string scale, string property)
    {
        _scale = scale;
        _property = property;
    }

    public override bool AutoLoad => ModLoader.HasMod("Cleffy") && JARTLocalizationConf.Instance.CleffyLocalization;

    public override MethodBase ModifiedMethod =>
        ModReflection.FindMethod("Cleffy", $"Cleffy.Theory.{_scale}", $"get_{_property}");

    public override Delegate Delegate
    {
        get
        {
            var key = $"Mods.JAtRT.ModCompat.Cleffy.{_scale}.{_property}";
            return (Orig orig, object self) => Language.GetTextValue(key);
        }
    }
}
