using System;
using System.Collections.Generic;
using System.Reflection;
using Terraria.Localization;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.Config.UI;

namespace JAtRT.Core;

public static class OptionStringsHelper
{
    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    public static MethodBase OnBindMethod => typeof(ConfigElement).Assembly
        .GetType("Terraria.ModLoader.Config.UI.StringOptionElement")
        ?.GetMethod("OnBind", Flags);

    public static void Apply(ConfigElement element, string configTypeName,
        IReadOnlyDictionary<string, Dictionary<string, string>> fields, string keyPrefix)
    {
        var member = (PropertyFieldWrapper)Get(element, "MemberInfo");
        if (member.MemberInfo.DeclaringType?.FullName != configTypeName
            || !fields.TryGetValue(member.Name, out var options))
            return;

        var item = Get(element, "Item");
        var label = (string)Get(element, "Label");

        Func<string> display = () =>
        {
            var value = (string)member.GetValue(item);
            var shown = value != null && options.TryGetValue(value, out var key)
                ? Language.GetTextValue($"{keyPrefix}.{member.Name}.{key}")
                : value;
            return $"{label}: {shown}";
        };

        typeof(ConfigElement).GetProperty("TextDisplayFunction", Flags).SetValue(element, display);
    }

    private static object Get(ConfigElement element, string name)
    {
        var property = typeof(ConfigElement).GetProperty(name, Flags);
        return property != null
            ? property.GetValue(element)
            : typeof(ConfigElement).GetField(name, Flags).GetValue(element);
    }
}
