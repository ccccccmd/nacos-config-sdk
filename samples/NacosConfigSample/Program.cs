using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nacos.Config.Core;
using Nacos.Config.Extensions;
using NacosConfigSample;

var command = args.FirstOrDefault() ?? "read";
if (args.Length > 1 || command is not ("read" or "watch" or "roundtrip"))
{
    Console.Error.WriteLine("Usage: dotnet run -- [read|watch|roundtrip]");
    return 2;
}

try
{
    using var settings = new ConfigurationManager();
    settings.SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.local.json", optional: true)
        .AddEnvironmentVariables("NCL_");

    var services = new ServiceCollection();
    services.AddNacosConfigService(options =>
    {
        settings.GetSection("Nacos").Bind(options);
        if (options.ServerAddresses.Count == 0)
            options.ServerAddresses.Add("http://localhost:8848");

        // Read the server directly. Do not save a copy of the configuration.
        options.EnableSnapshot = false;
    });

    using var provider = services.BuildServiceProvider();
    var dataId = settings["DataId"] ?? "greeting.json";
    var group = settings["Group"] ?? "DEFAULT_GROUP";
    if (command == "watch")
        return ConfigurationIntegrationExample.Watch(provider, dataId, group);

    var client = provider.GetRequiredService<INacosConfigService>();
    if (command == "roundtrip")
        return await WriteExample.RunAsync(client);

    var content = await client.GetConfigAsync(dataId, group);
    if (content is null)
    {
        Console.Error.WriteLine("No content. Check the namespace, group and data ID.");
        return 1;
    }

    Console.WriteLine($"Read {content.Length} characters. The sample does not print the content.");
    return 0;
}
catch (Exception error)
{
    // A server error can include the request URL or the body of the response.
    Console.Error.WriteLine($"Request failed ({error.GetType().Name}). Check the server address, credentials and permissions.");
    return 1;
}
