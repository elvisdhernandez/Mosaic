using System.Text.Json;
using Mosaic.Plugin;

namespace Mosaic.Runtime;


using PluginsManifest = Dictionary<string, MosaicPluginMetadata[]>;
public static class PluginsManifestHandler
{
    public static PluginsManifest ReadPluginsManifest(string pluginsManifestFullPath)
    {
        var jsonStream = File.Open(pluginsManifestFullPath, FileMode.OpenOrCreate, FileAccess.ReadWrite)
            ?? throw new Exception("Plugin manifest not found");

        if (jsonStream.Length == 0)
        {
            var writer = new StreamWriter(jsonStream);
            var defaultJson = JsonSerializer.Serialize(new { });
            writer.Write(defaultJson);
            writer.Dispose();
        }
        jsonStream.Dispose();

        using var jsonStreamRead = File.OpenRead(pluginsManifestFullPath);

        var obj = JsonSerializer.Deserialize<PluginsManifest>(jsonStreamRead)
            ?? throw new Exception("Failed to parse plugin manifest json file");
        return obj;
    }

    public static void UpdatePluginsManifest(string pluginsManifestFullPath, IEnumerable<MosaicPluginMetadata> newPlugins)
    {
        var newId = Guid.CreateVersion7();
        var oldManifest = ReadPluginsManifest(pluginsManifestFullPath);


        var newIds = newPlugins.Select(p => p.Id).ToArray();
        var oldIds = oldManifest.LastOrDefault().Value?.Select(m => m.Id) ?? [];
        var matches = newIds.SequenceEqual(oldIds);
        if (matches)
        {
            Console.WriteLine("Same plugins, not changing manifest.");
            return;
        }

        oldManifest.Add(newId.ToString(), [.. newPlugins]);
        var newManifestJson = JsonSerializer.Serialize(oldManifest)
            ?? throw new Exception("Failed to serialize the new manifest json.");
        File.Delete(pluginsManifestFullPath);
        var fileStream = File.Create(pluginsManifestFullPath);
        using var writer = new StreamWriter(fileStream);
        writer.Write(newManifestJson);
    }
}
