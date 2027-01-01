// [X] LOAD THE PLUGINS
// CHECK relative path to plugins depend on process cwd
// CHECK THE DEPENDENCIES
// RUN STARTUP CODE

// -- LEAN EXECUTION --
// -- NO LOGIC IN CORE --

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
    Console.WriteLine("== Plugin ==");
    Console.WriteLine($"ID = {plugin.Metadata.Id} Version = {plugin.Metadata.Version} | NAME = \"{plugin.Metadata.DisplayName}\"");
    plugin.OnMosaicRuntimeStart();
}