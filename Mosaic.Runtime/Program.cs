// [X] LOAD THE PLUGINS
// CHECK relative path to plugins depend on process cwd
// CHECK THE DEPENDENCIES
// RUN STARTUP CODE

// -- LEAN EXECUTION --
// -- NO LOGIC IN CORE --

using Mosaic.Runtime;

var pluginsDirectoryPath = Path.GetFullPath("./plugins");
if (!Directory.Exists(pluginsDirectoryPath)) Directory.CreateDirectory(pluginsDirectoryPath);
var plugins = MosaicPluginLoader.LoadPluginsForFolder(pluginsDirectoryPath);
var pluginsExecuteOrder = MosaicPluginDependencyValidator.CheckDependenciesAndGetExecutionOrder(plugins);






foreach (var plugin in plugins)
{
    Console.WriteLine("== Plugin ==");
    Console.WriteLine($"ID = {plugin.Metadata.Id}__V{plugin.Metadata.Version} | NAME = \"{plugin.Metadata.DisplayName}\"");
    plugin.OnMosaicRuntimeStart();
}