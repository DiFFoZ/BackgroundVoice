using Barotrauma;
using Barotrauma.Networking;
using HarmonyLib;

namespace BackgroundVoice.Patches;

[HarmonyPatch(typeof(VoipCapture))]
internal static class Patch_VoipCapture
{
    [HarmonyPatch(nameof(VoipCapture.UpdateCapture))]
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> UpdateCapture(IEnumerable<CodeInstruction> instructions)
    {
        var matcher = new CodeMatcher(instructions);

        var windowActive = AccessTools.PropertyGetter(typeof(GameMain), nameof(GameMain.WindowActive));

        matcher.SearchForward(i => i.Calls(windowActive))
            .Operand = SymbolExtensions.GetMethodInfo(() => CaptureAllowed);

        return matcher.InstructionEnumeration();
    }

    public static bool CaptureAllowed()
    {
        // can throw error when mod is currently disposing
        var enabled = BackgroundVoicePlugin.Instance?.Enabled ?? false;

        return enabled || GameMain.WindowActive;
    }
}
