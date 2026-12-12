using BackgroundVoice.Patches;
using Barotrauma.Networking;
using Barotrauma.Plugins;
using Microsoft.Xna.Framework;

namespace BackgroundVoice;

public class BackgroundVoicePlugin : IBarotraumaPlugin
{
    public static BackgroundVoicePlugin Instance { get; private set; } = null!;

    // PluginServiceProvider.GetService doesn't work if it's called not in static constructor
    public IDebugConsole DebugConsole { get; private set; } = null!;
    public IHarmonyProvider HarmonyProvider { get; private set; } = null!;

    public void Init()
    {
        Instance = this;

        var assembly = typeof(BackgroundVoicePlugin).Assembly;
        var data = PluginLoader.TryFindPluginDataForAssembly(typeof(BackgroundVoicePlugin).Assembly) ?? throw new InvalidOperationException("Failed to find plugin data for the calling assembly.");
        DebugConsole = PluginServiceProvider.Services.GetServiceInternal<IDebugConsole>(data, assembly);
        HarmonyProvider = PluginServiceProvider.Services.GetServiceInternal<IHarmonyProvider>(data, assembly);

        HarmonyProvider.GetHarmony().PatchAll(typeof(Patch_VoipCapture));

        DebugConsole.NewMessage("Plugin loaded", Color.Lime);
    }

    public void OnContentLoaded() { }

    public void Dispose()
    {
        Instance = null!;

        // stop voice capture thread to make monomod to unpatch the method
        VoipCapture.Instance?.Dispose();

        DebugConsole.NewMessage("Plugin unloaded", Color.Red);
    }
}
