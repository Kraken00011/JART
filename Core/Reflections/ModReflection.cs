using System.Reflection;
using Terraria.ModLoader;

namespace JAtRT.Core;

public static class ModReflection
{
    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic
        | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    public static MethodInfo FindMethod(string modName, string typeName, string methodName)
    {
        if (!ModLoader.TryGetMod(modName, out var mod))
            return null;

        return mod.Code?.GetType(typeName)?.GetMethod(methodName, Flags);
    }
}
