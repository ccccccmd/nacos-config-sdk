using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Nacos.Config.Configuration;

namespace NacosConfigSample;

internal static class ConfigurationIntegrationExample
{
    public static int Watch(IServiceProvider services, string dataId, string group)
    {
        using var manager = new ConfigurationManager();
        manager.AddNacosConfiguration(services, dataId, group, reloadOnChange: true);
        IConfiguration config = manager;

        if (config["Demo:Message"] is null)
        {
            Console.Error.WriteLine("Could not load Demo:Message. Check the connection and publish the sample JSON first.");
            return 1;
        }

        using var registration = ChangeToken.OnChange(config.GetReloadToken, () =>
        {
            Console.WriteLine(config["Demo:Message"] is null
                ? "Reloaded. Demo:Message is missing."
                : "Reloaded. Demo:Message is present.");
        });

        Console.WriteLine("Loaded Demo:Message. Edit the JSON in Nacos. Press Enter to stop.");
        Console.ReadLine();
        return 0;
    }
}
