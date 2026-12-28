namespace Mosaic.Plugin;

public interface IMosaicPlugin
{
    MosaicContext? Ctx { get; set; }
    MosaicPluginMetadata Metadata { get; }

    public void OnMosaicRuntimeStart();
}

public class MosaicContext
{
    public required List<IMosaicPlugin> Plugins { get; set; }
    public required string Cwd { get; set; }
}

/// <summary>
/// Formato del manifest.json para declarar los plugins del sistema.
/// </summary>
public record struct MosaicPluginMetadata
{
    public required string DisplayName { get; set; }
    public required string Id { get; set; }
    public required string Version { get; set; }
    public required MosaicPluginDependency[] Dependencies { get; set; }
}

public record struct MosaicPluginDependency
{
    public required string RequiredPluginId { get; set; }
    public required string VersionFrom { get; set; }
    public required string VersionTo { get; set; }
}