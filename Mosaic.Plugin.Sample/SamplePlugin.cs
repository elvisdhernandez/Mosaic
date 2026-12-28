namespace Mosaic.Plugin.Sample;

public class SamplePlugin : IMosaicPlugin
{

    public MosaicPluginMetadata Metadata => new()
    {
        Id = "Mosaic.Plugin.Sample",
        DisplayName = "Mosaic Plugin Sample",
        Dependencies = [],
        Version = "1.0.0"
    };

    public MosaicContext? Ctx { get; set; } = null;

    public void OnMosaicRuntimeStart()
    {
        Console.WriteLine($"MOSAIC PLUGIN LOADED :: {Metadata.DisplayName} :: V{Metadata.Version}");
    }
}
