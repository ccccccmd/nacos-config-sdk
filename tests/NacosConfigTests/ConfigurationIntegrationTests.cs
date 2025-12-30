using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nacos.Config.Configuration;
using Nacos.Config.Core;
using Nacos.Config.Extensions;
using Xunit;
using Xunit.Abstractions;

namespace NacosConfigTests;

public class ConfigurationIntegrationTests
{
    private readonly ITestOutputHelper _output;

    public ConfigurationIntegrationTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void NacosConfigurationSource_Build_ReturnsProvider()
    {
        var services = new ServiceCollection();
        services.AddNacosConfigService(options =>
        {
            options.ServerAddresses = new List<string> { "http://localhost:8848" };
        });
        var serviceProvider = services.BuildServiceProvider();

        var source = new NacosConfigurationSource
        {
            DataId = "test.json",
            Group = "TEST_GROUP",
            ServiceProvider = serviceProvider
        };

        var builder = new ConfigurationBuilder();
        var provider = source.Build(builder);

        Assert.NotNull(provider);
        Assert.IsType<NacosConfigurationProvider>(provider);
    }

    [Fact]
    public void AddNacosConfiguration_WithDataIdAndGroup_AddsSource()
    {
        var services = new ServiceCollection();
        services.AddNacosConfigService(options =>
        {
            options.ServerAddresses = new List<string> { "http://localhost:8848" };
        });
        var serviceProvider = services.BuildServiceProvider();

        var builder = new ConfigurationBuilder();
        builder.AddNacosConfiguration(serviceProvider, "test.json", "TEST_GROUP", reloadOnChange: false);

        var config = builder.Build();
        Assert.NotNull(config);
    }

    [Fact]
    public void AddNacosConfiguration_WithNullServiceProvider_ThrowsArgumentNullException()
    {
        var builder = new ConfigurationBuilder();

        Assert.Throws<ArgumentNullException>(() =>
            builder.AddNacosConfiguration(null!, "test.json", "TEST_GROUP"));
    }

    [Fact]
    public void AddNacosConfiguration_WithNullDataId_ThrowsArgumentException()
    {
        var services = new ServiceCollection();
        var serviceProvider = services.BuildServiceProvider();
        var builder = new ConfigurationBuilder();

        Assert.Throws<ArgumentException>(() =>
            builder.AddNacosConfiguration(serviceProvider, null!, "TEST_GROUP"));
    }

    [Fact]
    public void AddNacosConfiguration_WithEmptyDataId_ThrowsArgumentException()
    {
        var services = new ServiceCollection();
        var serviceProvider = services.BuildServiceProvider();
        var builder = new ConfigurationBuilder();

        Assert.Throws<ArgumentException>(() =>
            builder.AddNacosConfiguration(serviceProvider, "", "TEST_GROUP"));
    }

    [Fact]
    public void AddNacosConfiguration_WithConfigureAction_ConfiguresSource()
    {
        var services = new ServiceCollection();
        services.AddNacosConfigService(options =>
        {
            options.ServerAddresses = new List<string> { "http://localhost:8848" };
        });
        var serviceProvider = services.BuildServiceProvider();

        var builder = new ConfigurationBuilder();
        builder.AddNacosConfiguration(serviceProvider, source =>
        {
            source.DataId = "test.json";
            source.Group = "TEST_GROUP";
        });

        var config = builder.Build();
        Assert.NotNull(config);
    }

    [Fact]
    public void AddNacosConfiguration_WithConfigureAction_MissingDataId_ThrowsInvalidOperationException()
    {
        var services = new ServiceCollection();
        var serviceProvider = services.BuildServiceProvider();
        var builder = new ConfigurationBuilder();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            builder.AddNacosConfiguration(serviceProvider, source =>
            {
                source.Group = "TEST_GROUP";
                // DataId not set
            }));

        Assert.Contains("DataId must be specified", exception.Message);
    }

    [Fact]
    public async Task Configuration_ReadFromNacos_ReturnsCorrectValues()
    {
        // Load test configuration
        var testConfig = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Test.json", false)
            .Build();

        // Setup services with Nacos
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddNacosConfigService(options => testConfig.GetSection("Nacos").Bind(options));
        var serviceProvider = services.BuildServiceProvider();

        // Publish test configuration to Nacos
        var configService = serviceProvider.GetRequiredService<INacosConfigService>();
        var testJson = """
        {
            "Encryption": {
                "SM4": {
                    "Key": "test-key-123",
                    "Iv": "test-iv-456"
                }
            },
            "Database": {
                "Host": "localhost",
                "Port": 3306
            }
        }
        """;
        await configService.PublishConfigAsync("test-config-integration.json", "TEST_GROUP", testJson);
        await Task.Delay(1000); // Wait for config to be available

        // Add Nacos configuration source
        var builder = new ConfigurationBuilder();
        builder.AddNacosConfiguration(serviceProvider, "test-config-integration.json", "TEST_GROUP", reloadOnChange: false);
        var config = builder.Build();

        // Verify configuration values
        Assert.Equal("test-key-123", config["Encryption:SM4:Key"]);
        Assert.Equal("test-iv-456", config["Encryption:SM4:Iv"]);
        Assert.Equal("localhost", config["Database:Host"]);
        Assert.Equal("3306", config["Database:Port"]);

        // Cleanup
       await configService.RemoveConfigAsync("test-config-integration.json", "TEST_GROUP");
    }

    [Fact]
    public async Task Configuration_HotReload_UpdatesValues()
    {
        // Load test configuration
        var testConfig = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Test.json", false)
            .Build();

        // Setup services with Nacos
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddNacosConfigService(options => testConfig.GetSection("Nacos").Bind(options));
        var serviceProvider = services.BuildServiceProvider();

        // Publish initial configuration
        var configService = serviceProvider.GetRequiredService<INacosConfigService>();
        var initialJson = """{"App":{"Name":"InitialValue"}}""";
        await configService.PublishConfigAsync("test-hotreload.json", "TEST_GROUP", initialJson);
        await Task.Delay(1000);

        // Add Nacos configuration source with hot reload enabled
        var builder = new ConfigurationBuilder();
        builder.AddNacosConfiguration(serviceProvider, "test-hotreload.json", "TEST_GROUP", reloadOnChange: true);
        var config = builder.Build();

        // Verify initial value
        Assert.Equal("InitialValue", config["App:Name"]);

        // Setup change detection
        var changeDetected = new TaskCompletionSource<bool>();
        var changeToken = config.GetReloadToken();
        changeToken.RegisterChangeCallback(_ => changeDetected.TrySetResult(true), null);

        // Update configuration in Nacos
        var updatedJson = """{"App":{"Name":"UpdatedValue"}}""";
        await configService.PublishConfigAsync("test-hotreload.json", "TEST_GROUP", updatedJson);

        // Wait for change detection (long polling timeout is 30s, add buffer)
        var changeOccurred = await Task.WhenAny(changeDetected.Task, Task.Delay(35000)) == changeDetected.Task;
        Assert.True(changeOccurred, "Configuration change was not detected within timeout");

        // Wait for configuration to reload
        await Task.Delay(500);

        // Verify updated value
        Assert.Equal("UpdatedValue", config["App:Name"]);

        // Cleanup
        await configService.RemoveConfigAsync("test-hotreload.json", "TEST_GROUP");
    }

    [Theory]
    [InlineData("{\"key\":\"value\"}", "key", "value")]
    [InlineData("{\"app\":{\"name\":\"test\"}}", "app:name", "test")]
    [InlineData("{\"db\":{\"host\":\"localhost\",\"port\":3306}}", "db:host", "localhost")]
    [InlineData("{\"db\":{\"host\":\"localhost\",\"port\":3306}}", "db:port", "3306")]
    public void JsonParsing_SimpleObjects_ParsesCorrectly(string json, string key, string expectedValue)
    {
        var data = ParseJson(json);

        Assert.True(data.ContainsKey(key));
        Assert.Equal(expectedValue, data[key]);
    }

    [Theory]
    [InlineData("{\"items\":[1,2,3]}", "items:0", "1")]
    [InlineData("{\"items\":[1,2,3]}", "items:1", "2")]
    [InlineData("{\"items\":[1,2,3]}", "items:2", "3")]
    public void JsonParsing_Arrays_ParsesCorrectly(string json, string key, string expectedValue)
    {
        var data = ParseJson(json);

        Assert.True(data.ContainsKey(key));
        Assert.Equal(expectedValue, data[key]);
    }

    [Theory]
    [InlineData("{\"enabled\":true}", "enabled", "True")]
    [InlineData("{\"disabled\":false}", "disabled", "False")]
    public void JsonParsing_Booleans_ParsesCorrectly(string json, string key, string expectedValue)
    {
        var data = ParseJson(json);

        Assert.True(data.ContainsKey(key));
        Assert.Equal(expectedValue, data[key]);
    }

    [Fact]
    public void JsonParsing_NestedObjects_ParsesCorrectly()
    {
        var json = """
        {
            "encryption": {
                "sm4": {
                    "key": "test-key",
                    "iv": "test-iv"
                }
            }
        }
        """;

        var data = ParseJson(json);

        Assert.Equal("test-key", data["encryption:sm4:key"]);
        Assert.Equal("test-iv", data["encryption:sm4:iv"]);
    }

    [Fact]
    public void JsonParsing_ComplexStructure_ParsesCorrectly()
    {
        var json = """
        {
            "app": {
                "name": "TestApp",
                "version": "1.0.0"
            },
            "database": {
                "connections": [
                    {
                        "name": "primary",
                        "host": "localhost"
                    },
                    {
                        "name": "secondary",
                        "host": "backup"
                    }
                ]
            }
        }
        """;

        var data = ParseJson(json);

        Assert.Equal("TestApp", data["app:name"]);
        Assert.Equal("1.0.0", data["app:version"]);
        Assert.Equal("primary", data["database:connections:0:name"]);
        Assert.Equal("localhost", data["database:connections:0:host"]);
        Assert.Equal("secondary", data["database:connections:1:name"]);
        Assert.Equal("backup", data["database:connections:1:host"]);
    }

    [Fact]
    public void JsonParsing_NullValue_ParsesCorrectly()
    {
        var json = "{\"key\":null}";
        var data = ParseJson(json);

        Assert.True(data.ContainsKey("key"));
        Assert.Null(data["key"]);
    }

    [Fact]
    public void JsonParsing_EmptyObject_ReturnsEmptyDictionary()
    {
        var json = "{}";
        var data = ParseJson(json);

        Assert.Empty(data);
    }

    [Fact]
    public void JsonParsing_EmptyArray_ParsesCorrectly()
    {
        var json = "{\"items\":[]}";
        var data = ParseJson(json);

        Assert.Empty(data);
    }

    // Helper method to test JSON parsing logic
    private Dictionary<string, string?> ParseJson(string json)
    {
        var data = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        using var document = System.Text.Json.JsonDocument.Parse(json);
        FlattenJsonElement(document.RootElement, data, string.Empty);
        return data;
    }

    private void FlattenJsonElement(System.Text.Json.JsonElement element, Dictionary<string, string?> data, string prefix)
    {
        switch (element.ValueKind)
        {
            case System.Text.Json.JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    var key = string.IsNullOrEmpty(prefix) ? property.Name : $"{prefix}:{property.Name}";
                    FlattenJsonElement(property.Value, data, key);
                }
                break;

            case System.Text.Json.JsonValueKind.Array:
                var index = 0;
                foreach (var item in element.EnumerateArray())
                {
                    var key = $"{prefix}:{index}";
                    FlattenJsonElement(item, data, key);
                    index++;
                }
                break;

            case System.Text.Json.JsonValueKind.String:
                data[prefix] = element.GetString();
                break;

            case System.Text.Json.JsonValueKind.Number:
                data[prefix] = element.GetRawText();
                break;

            case System.Text.Json.JsonValueKind.True:
            case System.Text.Json.JsonValueKind.False:
                data[prefix] = element.GetBoolean().ToString();
                break;

            case System.Text.Json.JsonValueKind.Null:
                data[prefix] = null;
                break;
        }
    }
}
