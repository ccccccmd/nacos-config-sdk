using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Nacos.Config.Configuration;

/// <summary>
///     Extension methods for adding Nacos configuration provider
/// </summary>
public static class NacosConfigurationExtensions
{
    /// <summary>
    ///     Adds Nacos configuration source to the configuration builder.
    ///     Requires INacosConfigService to be registered in DI container via AddNacosConfigService().
    /// </summary>
    /// <param name="builder">The configuration builder</param>
    /// <param name="serviceProvider">Service provider to resolve INacosConfigService</param>
    /// <param name="dataId">Configuration data ID in Nacos</param>
    /// <param name="group">Configuration group in Nacos (default: DEFAULT_GROUP)</param>
    /// <param name="reloadOnChange">Whether to reload configuration when it changes (default: true)</param>
    /// <returns>The configuration builder</returns>
    public static IConfigurationBuilder AddNacosConfiguration(
        this IConfigurationBuilder builder,
        IServiceProvider serviceProvider,
        string dataId,
        string group = "DEFAULT_GROUP",
        bool reloadOnChange = true)
    {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (serviceProvider == null) throw new ArgumentNullException(nameof(serviceProvider));
        if (string.IsNullOrWhiteSpace(dataId)) throw new ArgumentException("DataId cannot be null or empty", nameof(dataId));

        return builder.Add(new NacosConfigurationSource
        {
            ServiceProvider = serviceProvider,
            DataId = dataId,
            Group = group,
            ReloadOnChange = reloadOnChange
        });
    }

    /// <summary>
    ///     Adds Nacos configuration source with custom configuration.
    ///     Requires INacosConfigService to be registered in DI container via AddNacosConfigService().
    /// </summary>
    /// <param name="builder">The configuration builder</param>
    /// <param name="serviceProvider">Service provider to resolve INacosConfigService</param>
    /// <param name="configureSource">Action to configure the Nacos configuration source</param>
    /// <returns>The configuration builder</returns>
    public static IConfigurationBuilder AddNacosConfiguration(
        this IConfigurationBuilder builder,
        IServiceProvider serviceProvider,
        Action<NacosConfigurationSource> configureSource)
    {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (serviceProvider == null) throw new ArgumentNullException(nameof(serviceProvider));
        if (configureSource == null) throw new ArgumentNullException(nameof(configureSource));

        var source = new NacosConfigurationSource { ServiceProvider = serviceProvider };
        configureSource(source);

        if (string.IsNullOrWhiteSpace(source.DataId))
        {
            throw new InvalidOperationException("DataId must be specified in NacosConfigurationSource");
        }

        return builder.Add(source);
    }
}
