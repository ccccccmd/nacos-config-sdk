using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Nacos.Config.Core;

namespace Nacos.Config.Configuration;

/// <summary>
///     Configuration provider that loads configuration from Nacos
/// </summary>
public class NacosConfigurationProvider : ConfigurationProvider, IDisposable
{
    private readonly NacosConfigurationSource _source;
    private INacosConfigService? _configService;
    private IDisposable? _changeSubscription;
    private ILogger _logger = NullLogger.Instance;
    private bool _disposed;

    public NacosConfigurationProvider(NacosConfigurationSource source)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
    }

    public override void Load()
    {
        LoadAsync().ConfigureAwait(false).GetAwaiter().GetResult();
    }

    private async Task LoadAsync()
    {
        try
        {
            // Get config service from DI container
            if (_source.ServiceProvider == null)
            {
                throw new InvalidOperationException(
                    "ServiceProvider is not set. Please use AddNacosConfiguration() extension method.");
            }

            _configService = _source.ServiceProvider.GetRequiredService<INacosConfigService>();
            _logger = _source.ServiceProvider.GetService<ILogger<NacosConfigurationProvider>>() ?? NullLogger<NacosConfigurationProvider>.Instance;

            // Load configuration from Nacos
            var content = await _configService.GetConfigAsync(
                _source.DataId,
                _source.Group ?? "DEFAULT_GROUP").ConfigureAwait(false);

            if (string.IsNullOrEmpty(content))
            {
                _logger.LogWarning("Configuration {DataId}/{Group} is empty or not found in Nacos",
                    _source.DataId, _source.Group);
                Data = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
                return;
            }

            // Parse JSON and flatten to key-value pairs
            Data = ParseJsonConfiguration(content);

            _logger.LogInformation("Loaded configuration {DataId}/{Group} from Nacos with {Count} keys",
                _source.DataId, _source.Group, Data.Count);

            // Subscribe to configuration changes if enabled
            if (_source.ReloadOnChange)
            {
                SubscribeToChanges();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load configuration {DataId}/{Group} from Nacos",
                _source.DataId, _source.Group);
            Data = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private void SubscribeToChanges()
    {
        try
        {
            _changeSubscription = _configService!.Subscribe(
                _source.DataId,
                _source.Group ?? "DEFAULT_GROUP",
                async evt =>
                {
                    try
                    {
                        _logger.LogInformation("Configuration {DataId}/{Group} changed, reloading...",
                            _source.DataId, _source.Group);

                        // Parse new configuration
                        var newData = ParseJsonConfiguration(evt.NewContent);

                        // Update data
                        Data = newData;

                        // Notify configuration system to reload
                        OnReload();

                        _logger.LogInformation("Configuration {DataId}/{Group} reloaded with {Count} keys",
                            _source.DataId, _source.Group, Data.Count);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to reload configuration {DataId}/{Group}",
                            _source.DataId, _source.Group);
                    }

                    await Task.CompletedTask;
                });

            _logger.LogInformation("Subscribed to configuration changes for {DataId}/{Group}",
                _source.DataId, _source.Group);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to subscribe to configuration changes for {DataId}/{Group}",
                _source.DataId, _source.Group);
        }
    }

    private Dictionary<string, string?> ParseJsonConfiguration(string json)
    {
        var data = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(json))
        {
            return data;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            FlattenJsonElement(document.RootElement, data, string.Empty);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse JSON configuration");
            throw;
        }

        return data;
    }

    private void FlattenJsonElement(JsonElement element, Dictionary<string, string?> data, string prefix)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    var key = string.IsNullOrEmpty(prefix)
                        ? property.Name
                        : $"{prefix}:{property.Name}";
                    FlattenJsonElement(property.Value, data, key);
                }
                break;

            case JsonValueKind.Array:
                var index = 0;
                foreach (var item in element.EnumerateArray())
                {
                    var key = $"{prefix}:{index}";
                    FlattenJsonElement(item, data, key);
                    index++;
                }
                break;

            case JsonValueKind.String:
                data[prefix] = element.GetString();
                break;

            case JsonValueKind.Number:
                data[prefix] = element.GetRawText();
                break;

            case JsonValueKind.True:
            case JsonValueKind.False:
                data[prefix] = element.GetBoolean().ToString();
                break;

            case JsonValueKind.Null:
                data[prefix] = null;
                break;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;

        _changeSubscription?.Dispose();
        (_configService as IDisposable)?.Dispose();

        _disposed = true;
    }
}
