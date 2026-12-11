using BackgroundVoice.Patches;
using Barotrauma.Plugins;
using Microsoft.Xna.Framework;

namespace BackgroundVoice;

public partial class BackgroundVoicePlugin : IBarotraumaPlugin
{
    public static BackgroundVoicePlugin Instance { get; private set; } = null!;

    // PluginServiceProvider.GetService doesn't work if it's called not in static constructor
    public IDebugConsole DebugConsole { get; private set; } = null!;
    public IHarmonyProvider HarmonyProvider { get; private set; } = null!;
    public IContentPackageRetrievalService ContentPackageRetrieval { get; private set; } = null!;

    public bool Enabled { get; private set; } = true;

    public void Init()
    {
        Instance = this;

        var assembly = typeof(BackgroundVoicePlugin).Assembly;
        var data = PluginLoader.TryFindPluginDataForAssembly(typeof(BackgroundVoicePlugin).Assembly) ?? throw new InvalidOperationException("Failed to find plugin data for the calling assembly.");
        DebugConsole = PluginServiceProvider.Services.GetServiceInternal<IDebugConsole>(data, assembly);
        HarmonyProvider = PluginServiceProvider.Services.GetServiceInternal<IHarmonyProvider>(data, assembly);
        ContentPackageRetrieval = PluginServiceProvider.Services.GetServiceInternal<IContentPackageRetrievalService>(data, assembly);

        HarmonyProvider.GetHarmony().PatchAll(typeof(Patch_VoipCapture));

        DebugConsole.RegisterCommand("backgroundvoice", "Toggle background voice capture", CommandFlags.DoNotRelayToServer,
            args =>
            {
                Enabled = !Enabled;
                DebugConsole.NewMessage(Enabled
                    ? "Enabled background voice capturing"
                    : "Disabled background voice capturing");
            });

        DebugConsole.NewMessage("Plugin loaded", Color.Lime);
    }

    public void OnContentLoaded() { }

    public void Dispose()
    {
        Instance = null!;

        DebugConsole.NewMessage("Plugin unloaded", Color.Red);
    }
}
