// [X] LOAD THE PLUGINS
// CHECK relative path to plugins depend on process cwd
// CHECK THE DEPENDENCIES
// RUN STARTUP CODE

// -- LEAN EXECUTION --
// -- NO LOGIC IN CORE --

using LiteDB;
using Mosaic.Plugin;
using Mosaic.Runtime;

var pluginsDirectoryPath = Path.Combine(AppContext.BaseDirectory, "plugins");
if (!Directory.Exists(pluginsDirectoryPath)) Directory.CreateDirectory(pluginsDirectoryPath);
var plugins = MosaicPluginLoader.LoadPluginsForFolder(pluginsDirectoryPath);
var pluginsExecuteOrder = MosaicPluginDependencyValidator.CheckDependenciesAndGetExecutionOrder(plugins);
// create manifest
PluginsManifestHandler.UpdatePluginsManifest(Path.Combine(AppContext.BaseDirectory, "plugins_manifest.json"),
    pluginsExecuteOrder.Select(p => p.Metadata));

foreach (var plugin in pluginsExecuteOrder)
{
    PluginsWorkdirHandler.EnsurePluginWorkDirExists(plugin.Metadata.Id);
    PluginsWorkdirHandler.CopyResourcesToPluginWorkdir(plugin.Metadata.Id);
    plugin.Ctx = new MosaicContext()
    {
        Plugins = [.. pluginsExecuteOrder],
        PluginWorkDirectory = Path.Combine(AppContext.BaseDirectory, "plugins_workdir", plugin.Metadata.Id),
        DatabaseFactory = DatabaseFactory
    };
}

Console.WriteLine("== == Listing Plugins == ==");
foreach (var plugin in pluginsExecuteOrder)
{
    Console.WriteLine("== Plugin ==");
    Console.WriteLine($"ID = {plugin.Metadata.Id} | Version = {plugin.Metadata.Version} | NAME = \"{plugin.Metadata.DisplayName}\"");
    plugin.OnMosaicRuntimeStart();
}
Console.WriteLine("== == End listing plugins  == ==");

static LiteDatabase DatabaseFactory()
{
    return new LiteDatabase(Path.Combine(AppContext.BaseDirectory, "mosaic.db"));
}