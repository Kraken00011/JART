using System;
using System.Reflection;
using JAtRT.Core;
using JAtRT.Core.MonoMod;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using Terraria.Localization;
using Terraria.ModLoader;
using JAtRT.Core.Config;

public class MissSoundWarningPatch : ILPatcher
{
    public override bool AutoLoad => ModLoader.HasMod("RagnarokMod") && JARTLocalizationConf.Instance.RagnarokModLocalization;
    public override MethodBase ModifiedMethod => ModReflection.FindMethod("RagnarokMod", "RagnarokMod.Common.Configs.ClientConfig", "Resolve");

    public override ILContext.Manipulator PatchMethod => il =>
    {
        var c = new ILCursor(il);
        // Порядок важен: вторая строка есть ещё и в логгере, берём ту, что идёт после первой в NewText
        Replace(c, "[RagnarokMod] Invalid miss sound path '",
            () => Language.GetTextValue("Mods.JAtRT.ModCompat.Ragnarok.InvalidMissSoundPathStart"));
        Replace(c, "', falling back to default.",
            () => Language.GetTextValue("Mods.JAtRT.ModCompat.Ragnarok.InvalidMissSoundPathEnd"));
    };

    private static void Replace(ILCursor c, string original, Func<string> replacement)
    {
        if (!c.TryGotoNext(MoveType.After, i => i.MatchLdstr(original)))
        {
            Logging.PublicLogger.Warn($"[JAtRT] [IL] MissSoundWarningPatch: строка не найдена: {original}");
            return;
        }

        c.Emit(OpCodes.Pop);
        c.EmitDelegate(replacement);
    }
}
