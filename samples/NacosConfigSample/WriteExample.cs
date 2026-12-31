using Nacos.Config.Core;

namespace NacosConfigSample;

internal static class WriteExample
{
    public static async Task<int> RunAsync(INacosConfigService client)
    {
        const string group = "NCL_SAMPLE";
        const string json = """{"Demo":{"Message":"Hello"}}""";
        var dataId = $"ncl-{Guid.NewGuid():N}.json";

        Console.WriteLine($"Writing a temporary configuration in {group}/{dataId}.");
        if (!await client.PublishConfigAsync(dataId, group, json, "json"))
        {
            Console.Error.WriteLine("Publish failed.");
            return 1;
        }

        var matched = false;
        bool removed;
        try
        {
            // A new configuration can take a moment to reach the read endpoint.
            for (var i = 0; i < 10; i++)
            {
                if (await client.GetConfigAsync(dataId, group) == json)
                {
                    matched = true;
                    break;
                }
                await Task.Delay(300);
            }
        }
        finally
        {
            removed = await client.RemoveConfigAsync(dataId, group);
            Console.WriteLine(removed ? "Removed the temporary configuration." : "Failed to remove the temporary configuration.");
        }

        Console.WriteLine(matched ? "Read back the published JSON." : "Could not read back the published JSON.");
        return matched && removed ? 0 : 1;
    }
}
