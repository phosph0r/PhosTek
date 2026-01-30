using Vintagestory.API.Common;
using Vintagestory.API.Server;
using Vintagestory.API.Client;

namespace PhosTek;

/// <summary>
/// Main entry point for the PhosTek mod.
/// Registers all systems, blocks, items, and behaviors.
/// </summary>
public class PhosTekModSystem : ModSystem
{
    public const string ModId = "phostek";

    public override void Start(ICoreAPI api)
    {
        base.Start(api);
        api.Logger.Notification("[PhosTek] Initializing PhosTek v{0}...", Mod.Info.Version);
    }

    public override void StartServerSide(ICoreServerAPI api)
    {
        base.StartServerSide(api);
        api.Logger.Notification("[PhosTek] Server-side systems loaded.");
    }

    public override void StartClientSide(ICoreClientAPI api)
    {
        base.StartClientSide(api);
        api.Logger.Notification("[PhosTek] Client-side systems loaded.");
    }
}
