using System.Reflection;
using System.Runtime.Loader;
using Mosaic.Plugin;

namespace Mosaic.Runtime;


// mosaic__core/Mosaic.Plugin.Core/Mosaic.Plugin.Core.dll
/// <summary>
/// 
/// </summary>
/// <param name="pluginDll">Must match the name of the main dll of the plugin folder so .deps.json match for dependenciess</param>
public class MosaicPluginLoader(string pluginDll) : AssemblyLoadContext(true)
{
    public static IMosaicPlugin[] LoadPluginsForFolder(string pluginsDirectory)
    {
        var pluginsDirectories = Directory.GetDirectories(pluginsDirectory)
            ?? throw new Exception($"{pluginsDirectory}:Given plugin directory not found.");
        var pluginsAcc = new List<IMosaicPlugin>();
        foreach (var pluginDirectory in pluginsDirectories)
        {
            var pluginDir = Directory.GetDirectories(pluginDirectory).FirstOrDefault();
            if (pluginDir is null) continue;
            var pluginDllName = pluginDir.Split(Path.DirectorySeparatorChar).Last();
            var dllPath = Path.Combine(pluginDir, pluginDllName + ".dll");
            if (dllPath is null) continue;
            var loader = new MosaicPluginLoader(dllPath);
            pluginsAcc.AddRange(loader.LoadMosaicPlugins());
        }
        return [.. pluginsAcc];
    }
    private readonly AssemblyDependencyResolver Resolver = new(pluginDll);
    public IMosaicPlugin[] LoadMosaicPlugins()
    {
        var plugins = ExtractPlugin(pluginDll);
        return plugins;
    }

    private IMosaicPlugin[] ExtractPlugin(string pluginDllRoute)
    {
        var assembly = LoadFromAssemblyPath(pluginDllRoute);

        // Throw error.
        if (assembly is null) return [];
        var loadedPlugins = assembly
            .GetTypes()
            .Where(t => typeof(IMosaicPlugin).IsAssignableFrom(t))
            .Select(t => (IMosaicPlugin)(Activator.CreateInstance(t) ?? throw new Exception("Unable to create plugin instance")))
            .ToArray();
        return loadedPlugins;
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        if (assemblyName.Name == "Mosaic.Runtime"
            || assemblyName.Name == "Mosaic.Plugin"
            || assemblyName.Name == "LiteDB")
            return null;

        var path = Resolver.ResolveAssemblyToPath(assemblyName);
        return path is not null ? LoadFromAssemblyPath(path) : null;
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        string? path = Resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
        return path is not null ? LoadUnmanagedDllFromPath(path) : IntPtr.Zero;
    }
}