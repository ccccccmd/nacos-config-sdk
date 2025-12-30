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
    ///     Namespace (tenant) in Nacos
    /// </summary>
    public string? Namespace { get; set; }

    /// <summary>
    ///     Whether to reload configuration when it changes in Nacos
    /// </summary>
    public bool ReloadOnChange { get; set; } = true;

    /// <summary>
    ///     Optional: If true, will register INacosConfigService to DI container
    /// </summary>
    public bool RegisterService { get; set; } = true;

    /// <summary>
    ///     Nacos server addresses
    /// </summary>
    public List<string> ServerAddresses { get; set; } = new();

    /// <summary>
    ///     Username for authentication
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    ///     Password for authentication
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    ///     Access Key for AK/SK authentication
    /// </summary>
    public string? AccessKey { get; set; }

    /// <summary>
    ///     Secret Key for AK/SK authentication
    /// </summary>
    public string? SecretKey { get; set; }

    /// <summary>
    ///     Optional: Existing INacosConfigService instance
    /// </summary>
    public object? ConfigService { get; set; }

    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new NacosConfigurationProvider(this);
    }
}
