using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nacos.Config.Configuration;
using Nacos.Config.Extensions;
using Nacos.Config.Models;

namespace NacosConfigSample;

/// <summary>
///     Example demonstrating ASP.NET Core Configuration integration with Nacos
/// </summary>
public static class ConfigurationIntegrationExample
{
    public static async Task RunAsync()
    {
        // ========================================
        // Example 1: Basic Configuration Integration
        // ========================================
        Console.WriteLine("=== Example 1: Basic Configuration Integration ===\n");

        var builder = Host.CreateApplicationBuilder();

        // Step 1: Register Nacos config service
        builder.Services.AddNacosConfigService(options =>
        {
            options.ServerAddresses = new List<string> { "http://localhost:8848" };
            options.Namespace = "your-namespace";
            options.UserName = "nacos";
            options.Password = "nacos";
        });

        // Step 2: Add Nacos configuration source
        var serviceProvider = builder.Services.BuildServiceProvider();
        builder.Configuration.AddNacosConfiguration(
            serviceProvider,
            dataId: "appsettings.json",
            group: "DEFAULT_GROUP",
            reloadOnChange: true);

        var host = builder.Build();
        var configuration = host.Services.GetRequiredService<IConfiguration>();

        // Access configuration values using standard ASP.NET Core Configuration API
        var encryptionIv = configuration["Encryption:SM4:Iv"];
        var databaseHost = configuration["Database:Host"];
        var appName = configuration["App:Name"];

        Console.WriteLine($"Encryption IV: {encryptionIv}");
        Console.WriteLine($"Database Host: {databaseHost}");
        Console.WriteLine($"App Name: {appName}\n");

        // ========================================
        // Example 2: Strongly-Typed Configuration
        // ========================================
        Console.WriteLine("=== Example 2: Strongly-Typed Configuration ===\n");

        // Bind configuration section to a strongly-typed object
        var encryptionConfig = configuration.GetSection("Encryption").Get<EncryptionConfig>();
        Console.WriteLine($"SM4 Key: {encryptionConfig?.SM4?.Key}");
        Console.WriteLine($"SM4 IV: {encryptionConfig?.SM4?.Iv}\n");

        // ========================================
        // Example 3: Configuration Hot Reload
        // ========================================
        Console.WriteLine("=== Example 3: Configuration Hot Reload ===\n");
        Console.WriteLine("Configuration will automatically reload when changed in Nacos.");
        Console.WriteLine("Update the configuration in Nacos and watch the values change!\n");

        // Monitor configuration changes
        var changeToken = configuration.GetReloadToken();
        changeToken.RegisterChangeCallback(_ =>
        {
            Console.WriteLine("Configuration changed! New values:");
            Console.WriteLine($"  Encryption IV: {configuration["Encryption:SM4:Iv"]}");
            Console.WriteLine($"  Database Host: {configuration["Database:Host"]}");
        }, null);

        await Task.Delay(5000);
    }

    // Example configuration classes
    public class EncryptionConfig
    {
        public SM4Config? SM4 { get; set; }
    }

    public class SM4Config
    {
        public string? Key { get; set; }
        public string? Iv { get; set; }
    }
}

/*
 * Example Nacos Configuration (appsettings.json):
 *
 * {
 *   "App": {
 *     "Name": "My Application",
 *     "Version": "1.0.0"
 *   },
 *   "Encryption": {
 *     "SM4": {
 *       "Key": "your-encryption-key",
 *       "Iv": "your-initialization-vector"
 *     }
 *   },
 *   "Database": {
 *     "Host": "localhost",
 *     "Port": 3306,
 *     "Name": "mydb"
 *   }
 * }
 *
 * Usage in your application:
 *
 * // In Program.cs or Startup.cs
 * builder.Configuration.AddNacos("appsettings.json", "DEFAULT_GROUP");
 *
 * // Access configuration anywhere
 * var iv = configuration["Encryption:SM4:Iv"];
 * var encryption = configuration.GetSection("Encryption").Get<EncryptionConfig>();
 *
 * // No code changes needed - existing code using IConfiguration will work!
 */
