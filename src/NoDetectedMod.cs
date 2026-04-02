using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace NoDetectedMod;

[BepInPlugin("no.detected.mod", "No Detected Mod", "1.0.0")]
public sealed class NoDetectedModPlugin : BaseUnityPlugin
{
    private Harmony? harmony;
    internal static ManualLogSource Log = null!;

    private void Awake()
    {
        Log = Logger;
        ForceVanillaState();

        harmony = new Harmony("no.detected.mod");
        harmony.PatchAll(typeof(ModdedCheckPatch));

        Log.LogInfo("No Detected Mod loaded.");
    }

    private void OnDestroy()
    {
        harmony?.UnpatchSelf();
    }

    internal static void ForceVanillaState()
    {
        AccessTools.Field(typeof(ModdedCheck), "moddedState")?.SetValue(null, ModdedState.Vanilla);
    }
}

[HarmonyPatch(typeof(ModdedCheck))]
internal static class ModdedCheckPatch
{
    [HarmonyPatch(nameof(ModdedCheck.GetModdedState))]
    [HarmonyPrefix]
    private static bool ForceVanilla(ref ModdedState __result)
    {
        NoDetectedModPlugin.ForceVanillaState();
        __result = ModdedState.Vanilla;
        return false;
    }
}
