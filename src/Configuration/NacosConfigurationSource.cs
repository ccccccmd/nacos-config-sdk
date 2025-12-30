using Microsoft.Extensions.Configuration;

namespace Nacos.Config.Configuration;

/// <summary>
///     Nacos configuration source for ASP.NET Core configuration system
/// </summary>
public class NacosConfigurationSource : IConfigurationSource
{
    /// <summary>
    ///     Configuration data ID in Nacos
    /// </summary>
    public string DataId { get; set; } = string.Empty;

    /// <summary>
    ///     Configuration group in Nacos
    /// </summary>
    public string Group { get; set; } = "DEFAULT_GROUP";

    /// <summary>
    ///     Whether to reload configuration when it changes in Nacos
    /// </summary>
    public bool ReloadOnChange { get; set; } = true;

    /// <summary>
    ///     Service provider to resolve INacosConfigService
    /// </summary>
    public IServiceProvider? ServiceProvider { get; set; }

    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new NacosConfigurationProvider(this);
    }
}
