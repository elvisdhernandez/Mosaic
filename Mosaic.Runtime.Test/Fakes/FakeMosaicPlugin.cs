using Mosaic.Plugin;

namespace Mosaic.Runtime.Test.Fakes;

/// <summary>A fake of IMosaicPlugin for tests: each call is recorded in its member's Calls and answered by its On hook where a test
/// sets one, else by a default.</summary>
internal sealed class FakeMosaicPlugin : IMosaicPlugin
{
    public MosaicContext? Ctx { get; set; } = default;

    public MosaicPluginMetadata Metadata { get; set; }

    public Action? OnOnMosaicRuntimeStart { get; set; }

    public int OnMosaicRuntimeStartCalls { get; private set; }

    public void OnMosaicRuntimeStart()
    {
        OnMosaicRuntimeStartCalls++;
        OnOnMosaicRuntimeStart?.Invoke();
    }
}
