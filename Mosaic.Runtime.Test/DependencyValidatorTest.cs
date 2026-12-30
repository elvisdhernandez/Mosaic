using Mosaic.Plugin;
using Mosaic.Runtime.Test.Fakes;

namespace Mosaic.Runtime.Test;

public class DependencyValidatorTest
{
    [Fact]
    public void Test_ValidDependencies_AssertOrder()
    {
        var instalOrder = MosaicPluginDependencyValidator.CheckDependenciesAndGetExecutionOrder(plugins: TestUtils.GetValidDependencies);
        Assert.Matches(instalOrder[0].Metadata.Id, "PLUGIN_B");
        Assert.Matches(instalOrder[1].Metadata.Id, "PLUGIN_C");
        Assert.Matches(instalOrder[2].Metadata.Id, "PLUGIN_A");
    }

    [Fact]
    public void Test_CircularDependencies_ThrowsException()
    {
        static IMosaicPlugin[] execute() => MosaicPluginDependencyValidator
            .CheckDependenciesAndGetExecutionOrder(plugins: TestUtils.GetCircularReferenceDependencies);
        Assert.Throws<CircularReferencesDependenciesException>(execute);
    }

    [Fact]
    public void Test_DependencyNotFound_ThrowsException()
    {
        static IMosaicPlugin[] execute() => MosaicPluginDependencyValidator
            .CheckDependenciesAndGetExecutionOrder(plugins: TestUtils.GetNotFoundPluginBDependencies);
        Assert.Throws<DependencyNotSatisfiedException>(execute);
    }

    [Fact]
    public void Test_WrongPluginVersion_ThrowsException()
    {

        static IMosaicPlugin[] execute() => MosaicPluginDependencyValidator
            .CheckDependenciesAndGetExecutionOrder(plugins: TestUtils.GetInvalidPluginVersionDependencies);
        Assert.Throws<DependencyNotSatisfiedException>(execute);
    }
    
    [Fact]
    public void Test_NoPlugins_ReturnEmptyArray()
    {

        var plugins = MosaicPluginDependencyValidator.CheckDependenciesAndGetExecutionOrder(plugins: []);
        Assert.Equal(plugins, []);
    }
}

internal class TestUtils
{
    public static IMosaicPlugin[] GetValidDependencies => [
        new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [
                    new(){
                        RequiredPluginId = "PLUGIN_B",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    },
                    new(){
                        RequiredPluginId = "PLUGIN_C",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    }
                ],
                Id = "PLUGIN_A",
                DisplayName = "PLUGIN A",
                Version = "1.0.0"
            }
        },
        new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [],
                Id = "PLUGIN_B",
                DisplayName = "PLUGIN B",
                Version = "1.0.0"
            }
        },
        new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [
                    new(){
                        RequiredPluginId = "PLUGIN_B",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    }
                ],
                Id = "PLUGIN_C",
                DisplayName = "PLUGIN C",
                Version = "1.0.0"
            }
        },
    ];

    public static IMosaicPlugin[] GetCircularReferenceDependencies => [
        new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [
                    new(){
                        RequiredPluginId = "PLUGIN_B",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    },
                    new(){
                        RequiredPluginId = "PLUGIN_C",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    }
                ],
                Id = "PLUGIN_A",
                DisplayName = "PLUGIN A",
                Version = "1.0.0"
            }
        },
        new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [],
                Id = "PLUGIN_B",
                DisplayName = "PLUGIN B",
                Version = "1.0.0"
            }
        },
        new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [
                    new(){
                        RequiredPluginId = "PLUGIN_A",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    }
                ],
                Id = "PLUGIN_C",
                DisplayName = "PLUGIN C",
                Version = "1.0.0"
            }
        },
    ];
    public static IMosaicPlugin[] GetNotFoundPluginBDependencies => [
        new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [
                    new(){
                        RequiredPluginId = "PLUGIN_B",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    },
                    new(){
                        RequiredPluginId = "PLUGIN_C",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    }
                ],
                Id = "PLUGIN_A",
                DisplayName = "PLUGIN A",
                Version = "1.0.0"
            }
        },
        new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [
                    new(){
                        RequiredPluginId = "PLUGIN_A",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    }
                ],
                Id = "PLUGIN_C",
                DisplayName = "PLUGIN C",
                Version = "1.0.0"
            }
        },
    ];
    public static IMosaicPlugin[] GetInvalidPluginVersionDependencies => [
    new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [
                    new(){
                        RequiredPluginId = "PLUGIN_C",
                        VersionFrom = "1.0.0",
                        VersionTo = "1.0.0"
                    }
                ],
                Id = "PLUGIN_A",
                DisplayName = "PLUGIN A",
                Version = "1.0.0"
            }
        },
        new FakeMosaicPlugin(){
            Metadata = new(){
                Dependencies = [],
                Id = "PLUGIN_C",
                DisplayName = "PLUGIN C",
                Version = "2.0.0"
            }
        },
    ];
}