using Microsoft.Extensions.Configuration;
using Nacos.Config.Configuration;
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
        var source = new NacosConfigurationSource
        {
            DataId = "test.json",
            Group = "TEST_GROUP",
            ServerAddresses = new List<string> { "http://localhost:8848" }
        };

        var builder = new ConfigurationBuilder();
        var provider = source.Build(builder);

        Assert.NotNull(provider);
        Assert.IsType<NacosConfigurationProvider>(provider);
    }

    [Fact]
    public void AddNacos_WithDataIdAndGroup_AddsSource()
    {
        var builder = new ConfigurationBuilder();

        builder.AddNacos("test.json", "TEST_GROUP", reloadOnChange: false);

        var config = builder.Build();
        Assert.NotNull(config);
    }

    [Fact]
    public void AddNacos_WithNullDataId_ThrowsArgumentException()
    {
        var builder = new ConfigurationBuilder();

        Assert.Throws<ArgumentException>(() =>
            builder.AddNacos((string)null!, "TEST_GROUP"));
    }

    [Fact]
    public void AddNacos_WithEmptyDataId_ThrowsArgumentException()
    {
        var builder = new ConfigurationBuilder();

        Assert.Throws<ArgumentException>(() =>
            builder.AddNacos("", "TEST_GROUP"));
    }

    [Fact]
    public void AddNacos_WithConfigureAction_ConfiguresSource()
    {
        var builder = new ConfigurationBuilder();

        builder.AddNacos(source =>
        {
            source.DataId = "test.json";
            source.Group = "TEST_GROUP";
            source.ServerAddresses = new List<string> { "http://localhost:8848" };
        });

        var config = builder.Build();
        Assert.NotNull(config);
    }

    [Fact]
    public void AddNacos_WithConfigureAction_MissingDataId_ThrowsInvalidOperationException()
    {
        var builder = new ConfigurationBuilder();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            builder.AddNacos(source =>
            {
                source.Group = "TEST_GROUP";
                // DataId not set
            }));

        Assert.Contains("DataId must be specified", exception.Message);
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
