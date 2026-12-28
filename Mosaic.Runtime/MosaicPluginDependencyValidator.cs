using Mosaic.Plugin;

namespace Mosaic.Runtime;

public static class MosaicPluginDependencyValidator
{
    public static IMosaicPlugin[] CheckDependenciesAndGetExecutionOrder(IMosaicPlugin[] plugins)
    {
        var count = new Dictionary<IMosaicPlugin, int>();
        var n = new Dictionary<IMosaicPlugin, List<IMosaicPlugin>>();
        foreach (var p in plugins)
        {
            count.Add(p, p.Metadata.Dependencies.Length);
            n.Add(p, []);
        }
        foreach (var p in plugins)
        {
            foreach (var d in p.Metadata.Dependencies)
            {

                var requiredPlugin = plugins.First(pl => pl.Metadata.Id == d.RequiredPluginId);
                if (IsVersionInRange(d.VersionFrom, d.VersionTo, requiredPlugin.Metadata.Id))
                    throw new Exception($"{p.Metadata.Id} requires {d.RequiredPluginId} in version range {d.VersionFrom} - {d.VersionTo}");
                var pluginNeighborList = n[requiredPlugin] ?? [];
                pluginNeighborList.Add(p);
                n[requiredPlugin] = pluginNeighborList;
            }
        }
        List<IMosaicPlugin> installOrder = [];
        var processingQueue = new Queue<IMosaicPlugin>();
        processingQueue.Enqueue(count.First(p => p.Value == 0).Key);
        while (processingQueue.TryDequeue(out var p))
        {
            installOrder.Add(p);
            var neighborsForCurrentIteration = n[p];
            foreach (var countToDecrement in neighborsForCurrentIteration)
            {
                count[countToDecrement]--;
            }
            foreach (var readyPlugin in count.Where(c => c.Value == 0))
            {
                processingQueue.Enqueue(readyPlugin.Key);
            }
        }

        if (installOrder.Count != plugins.Length)
            throw new Exception("Circular references or invalid state in dependency resolution.");

        return plugins;
    }


    public static bool IsVersionInRange(string minVersion, string maxVersion, string currentVersion)
    {
        if (string.IsNullOrWhiteSpace(minVersion) ||
            string.IsNullOrWhiteSpace(maxVersion) ||
            string.IsNullOrWhiteSpace(currentVersion))
        {
            throw new ArgumentException("Versions must be valid format MAYOR.MINOR.PATCH");
        }

        if (!Version.TryParse(minVersion, out var min) ||
            !Version.TryParse(maxVersion, out var max) ||
            !Version.TryParse(currentVersion, out var current))
        {
            throw new ArgumentException("Some version have a bad format not MAYOR.MINOR.PATCH");
        }

        if (min > max)
        {
            (min, max) = (max, min);
        }

        return current >= min && current <= max;
    }
}
