using Microsoft.Extensions.Configuration;
using Nacos.Config.Core;

namespace Nacos.Config.Configuration;

/// <summary>
///     Extension methods for adding Nacos configuration provider
/// </summary>
public static class NacosConfigurationExtensions
{
    /// <summary>
    ///     Adds Nacos configuration source to the configuration builder
    /// </summary>
    /// <param name="builder">The configuration builder</param>
    /// <param name="dataId">Configuration data ID in Nacos</param>
    /// <param name="group">Configuration group in Nacos (default: DEFAULT_GROUP)</param>
    /// <param name="reloadOnChange">Whether to reload configuration when it changes (default: true)</param>
    /// <returns>The configuration builder</returns>
    public static IConfigurationBuilder AddNacos(
        this IConfigurationBuilder builder,
        string dataId,
        string group = "DEFAULT_GROUP",
        bool reloadOnChange = true)
    {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (string.IsNullOrWhiteSpace(dataId)) throw new ArgumentException("DataId cannot be null or empty", nameof(dataId));

        return builder.Add(new NacosConfigurationSource
        {
            DataId = dataId,
            Group = group,
            ReloadOnChange = reloadOnChange
        });
    }

    /// <summary>
    ///     Adds Nacos configuration source with custom configuration
    /// </summary>
    /// <param name="builder">The configuration builder</param>
    /// <param name="configureSource">Action to configure the Nacos configuration source</param>
    /// <returns>The configuration builder</returns>
    public static IConfigurationBuilder AddNacos(
        this IConfigurationBuilder builder,
        Action<NacosConfigurationSource> configureSource)
    {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (configureSource == null) throw new ArgumentNullException(nameof(configureSource));

        var source = new NacosConfigurationSource();
        configureSource(source);

        if (string.IsNullOrWhiteSpace(source.DataId))
        {
            throw new InvalidOperationException("DataId must be specified in NacosConfigurationSource");
        }

        return builder.Add(source);
    }

    /// <summary>
    ///     Adds Nacos configuration source using existing INacosConfigService
    /// </summary>
    /// <param name="builder">The configuration builder</param>
    /// <param name="configService">Existing Nacos config service instance</param>
    /// <param name="dataId">Configuration data ID in Nacos</param>
    /// <param name="group">Configuration group in Nacos (default: DEFAULT_GROUP)</param>
    /// <param name="reloadOnChange">Whether to reload configuration when it changes (default: true)</param>
    /// <returns>The configuration builder</returns>
    public static IConfigurationBuilder AddNacos(
        this IConfigurationBuilder builder,
        INacosConfigService configService,
        string dataId,
        string group = "DEFAULT_GROUP",
        bool reloadOnChange = true)
    {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (configService == null) throw new ArgumentNullException(nameof(configService));
        if (string.IsNullOrWhiteSpace(dataId)) throw new ArgumentException("DataId cannot be null or empty", nameof(dataId));

        return builder.Add(new NacosConfigurationSource
        {
            DataId = dataId,
            Group = group,
            ReloadOnChange = reloadOnChange,
            ConfigService = configService,
            RegisterService = false
        });
    }
}
