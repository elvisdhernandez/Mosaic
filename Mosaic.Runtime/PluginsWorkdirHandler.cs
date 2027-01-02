using System.IO.Compression;

namespace Mosaic.Runtime;

public class PluginsWorkdirHandler
{
    private static readonly string PluginsRoot =
        Path.Combine(AppContext.BaseDirectory, "plugins");
    private static readonly string WorkdirRoot =
        Path.Combine(AppContext.BaseDirectory, "plugins_workdir");

    public static void EnsurePluginWorkDirExists(string pluginId)
    {
        ValidatePluginId(pluginId);
        Directory.CreateDirectory(WorkdirRoot);
        Directory.CreateDirectory(Path.Combine(WorkdirRoot, pluginId));
    }

    public static CopyResourcesToPluginResult CopyResourcesToPluginWorkdir(string pluginId)
    {
        ValidatePluginId(pluginId);

        var zipPath = Path.Combine(PluginsRoot, pluginId, "resources.zip");
        if (!File.Exists(zipPath))
            return CopyResourcesToPluginResult.NoResourcesInPluginDirectory;

        var destPath = Path.Combine(WorkdirRoot, pluginId);
        Directory.CreateDirectory(destPath);

        try
        {
            using var fs = File.OpenRead(zipPath);
            using var zip = new ZipArchive(fs, ZipArchiveMode.Read);
            zip.ExtractToDirectory(destPath, overwriteFiles: true);
            return CopyResourcesToPluginResult.Ok;
        }
        catch (InvalidDataException)
        {
            return CopyResourcesToPluginResult.CorruptedArchive;
        }
        catch (IOException)
        {
            return CopyResourcesToPluginResult.ExtractionFailed;
        }
    }

    private static void ValidatePluginId(string id)
    {
        if (string.IsNullOrWhiteSpace(id) ||
            id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            id.Contains(".."))
            throw new ArgumentException($"Invalid plugin id: '{id}'", nameof(id));
    }
}

public enum CopyResourcesToPluginResult
{
    Ok,
    NoResourcesInPluginDirectory,
    CorruptedArchive,
    ExtractionFailed
}
