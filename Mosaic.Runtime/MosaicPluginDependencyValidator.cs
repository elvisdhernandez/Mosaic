using Mosaic.Plugin;

namespace Mosaic.Runtime;

public static class MosaicPluginDependencyValidator
{
    /// <summary>
    /// Checks that all the plugins can be installed with correct dependencies
    /// </summary>
    /// <param name="plugins"></param>
    /// <returns>The plugins in installation order</returns>
    /// <exception cref="DependencyNotSatisfiedException"></exception>
    /// <exception cref="CircularReferencesDependenciesException"></exception>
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

                var requiredPlugin = plugins.FirstOrDefault(pl => pl.Metadata.Id == d.RequiredPluginId);
                if (requiredPlugin is null || !IsVersionInRange(d.VersionFrom, d.VersionTo, requiredPlugin.Metadata.Version))
                {
                    throw new DependencyNotSatisfiedException(p.Metadata.Id, d.RequiredPluginId, d.VersionFrom, d.VersionTo);
                }
                var pluginNeighborList = n[requiredPlugin] ?? [];
                pluginNeighborList.Add(p);
                n[requiredPlugin] = pluginNeighborList;
            }
        }
        List<IMosaicPlugin> installOrder = [];
        var processingQueue = new Queue<IMosaicPlugin>();

        while (true)
        {
            foreach (var readyPlugin in count.Where(c => c.Value == 0))
            {
                if (installOrder.Contains(readyPlugin.Key))
                    continue;
                processingQueue.Enqueue(readyPlugin.Key);
            }
            if (processingQueue.TryDequeue(out var p))
            {
                installOrder.Add(p);
                var neighborsForCurrentIteration = n[p];
                foreach (var countToDecrement in neighborsForCurrentIteration)
                {
                    count[countToDecrement]--;
                }
            }
            else break;
        }


        if (installOrder.Count != plugins.Length)
            throw new CircularReferencesDependenciesException("Circular references or invalid state in dependency resolution.");

        return [.. installOrder];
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

public class CircularReferencesDependenciesException(string message) : Exception(message) { }
public class DependencyNotSatisfiedException(string notSatisfiedPluginId, string neededPluginId, string versionFrom, string versionTo)
    : Exception($"Dependency not satisfied {notSatisfiedPluginId} needs {neededPluginId} Version {versionFrom} - {versionTo}")
{ }