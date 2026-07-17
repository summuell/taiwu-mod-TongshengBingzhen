using HarmonyLib;
using TaiwuModdingLib.Core.Plugin;

namespace TongshengBingZhenAdjust.Backend;

[PluginConfig("TongshengBingZhenAdjust.Backend", "506977646", "1.0.0")]
public sealed class BackendPlugin : TaiwuRemakePlugin
{
    public override void Initialize()
    {
        Patches.Apply(ModIdStr);
    }

    public override void Dispose()
    {
        Harmony.UnpatchID(ModIdStr);
    }
}
