# [![Nacos.Config.Lite](https://raw.githubusercontent.com/ccccccmd/nacos-config-sdk/master/assets/readme.jpg)](https://ccccccmd.github.io/nacos-config-sdk/)

<p align="center">Read Nacos settings over HTTP in .NET. Reload JSON without restarting your app.</p>

<p align="center">
  <a href="https://github.com/ccccccmd/nacos-config-sdk/blob/master/README.zh-CN.md" lang="zh-CN">简体中文</a> &nbsp;·&nbsp;
  <a href="https://ccccccmd.github.io/nacos-config-sdk/quick-start/">Docs</a> &nbsp;·&nbsp;
  <a href="https://ccccccmd.github.io/nacos-config-sdk/#reload">Demo</a> &nbsp;·&nbsp;
  <a href="https://www.nuget.org/packages/Nacos.Config.Lite/">NuGet</a>
</p>

```sh
dotnet add package Nacos.Config.Lite
```

## Hot reload in ASP.NET Core

<details>
<summary>Create a .NET project and start Nacos locally</summary>

Create a web app with the .NET 10 SDK and install the package.

```sh
dotnet new web -n NacosDemo
cd NacosDemo
dotnet add package Nacos.Config.Lite
```

[Start Nacos 2.3.2 with Docker](https://ccccccmd.github.io/nacos-config-sdk/quick-start/#server). The sample uses a local server at `http://localhost:8848` with authentication off.

</details>

In Nacos, publish `greeting.json` in the public namespace with the group `DEFAULT_GROUP`.

```json
{
  "Demo": {
    "Message": "Hello from Nacos"
  }
}
```

Replace `Program.cs` in the sample app.

```csharp
using Nacos.Config.Configuration;
using Nacos.Config.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddNacosConfigService(options =>
{
    var server = builder.Configuration["Nacos:Server"] ?? "http://localhost:8848";
    options.ServerAddresses.Add(server);
    options.EnableSnapshot = false;
});

var app = builder.Build();
builder.Configuration.AddNacosConfiguration(
    app.Services, "greeting.json", "DEFAULT_GROUP", reloadOnChange: true);

app.MapGet("/", (IConfiguration config) =>
    config["Demo:Message"] ?? "(missing)");
app.Run();
```

Run the app and open [localhost:5080](http://localhost:5080/). You should see `Hello from Nacos`.

```sh
dotnet run --no-launch-profile -- --urls http://localhost:5080
```

Change `Message` in Nacos and publish it again. Once the app receives the change, refresh the page. `IConfiguration` returns the new value. Keep this route local and use only the sample greeting.

<details>
<summary>The page shows (missing) or the greeting stays the same</summary>

Check the server address, namespace ID, group and data ID. The provider starts listening after it loads valid JSON. If the first read fails or returns no content, publish valid JSON and restart the app.

[Try hot reload in your browser](https://ccccccmd.github.io/nacos-config-sdk/#reload) to see which greeting the app keeps if you publish invalid JSON or delete the entry. The demo runs without a Nacos server.

</details>

## Server compatibility

The SDK targets .NET 6, 8, 9 and 10. It watches for changes with HTTP long polling and needs no gRPC connection.

| Nacos server | What we checked |
| --- | --- |
| 2.3.2 | Reads, publishing, deletion, callbacks and JSON reloads passed on .NET 10 with a standalone server and authentication off. |
| Other 2.x versions and 1.x | Untested. |
| 3.x | Unsupported. The SDK calls `/v1/cs/configs` and `/v1/cs/configs/listener`. The [3.x client API](https://nacos.io/docs/latest/manual/user/open-api/) has no HTTP long polling endpoint. |

## Read the original text or watch one entry

Use `INacosConfigService` to read raw text, subscribe to changes or [publish and delete entries](https://ccccccmd.github.io/nacos-config-sdk/api/#write). If you only need this interface, keep `AddNacosConfigService` and omit `AddNacosConfiguration`.

Add `using Nacos.Config.Core;` at the top of `Program.cs`. Put this block after `builder.Build()` and before `app.Run()`.

```csharp
var client = app.Services.GetRequiredService<INacosConfigService>();
var json = await client.GetConfigAsync("greeting.json", "DEFAULT_GROUP");

using var subscription = client.Subscribe("greeting.json", "DEFAULT_GROUP",
    change => Console.WriteLine($"Updated at {change.Timestamp:O}"));
```

Keep the subscription alive for as long as you want callbacks. Disposing it stops the listener. A callback can arrive for the current value on the first poll. Deleting an entry does not trigger a callback.

For a console app, run either command at the repository root. The first reads once and prints the character count. The second watches the JSON until you press Enter.

```sh
dotnet run --project samples/NacosConfigSample
dotnet run --project samples/NacosConfigSample -- watch
```

Neither command writes to Nacos. The [write example](https://github.com/ccccccmd/nacos-config-sdk/blob/master/samples/README.md) uses a separate command and a new data ID for each run.

## What happens when the server is down?

The SDK enables local files by default. The quick start turns them off so you can verify a live read.

1. A nonempty local override takes precedence over Nacos.
2. Otherwise, the client asks Nacos and saves a snapshot of a successful, nonempty read.
3. If the request fails, the client tries the snapshot. A missing entry returns `null`. An access denial reported as `UnauthorizedAccessException` propagates to the caller.

Snapshots contain the original text. See [file paths, credentials and timeouts](https://github.com/ccccccmd/nacos-config-sdk/blob/master/docs/configuration.md) before enabling them for sensitive data. The JSON provider adds its keys after the existing configuration sources. In this example they override matching keys for subsequent reads.

## Project resources

[Options](https://github.com/ccccccmd/nacos-config-sdk/blob/master/docs/configuration.md) · [Console samples](https://github.com/ccccccmd/nacos-config-sdk/blob/master/samples/README.md) · [Changelog](https://github.com/ccccccmd/nacos-config-sdk/blob/master/CHANGELOG.md) · [Apache 2.0](https://github.com/ccccccmd/nacos-config-sdk/blob/master/LICENSE)

[Build and test](https://github.com/ccccccmd/nacos-config-sdk/blob/master/BUILD.md) · [Test cases](https://github.com/ccccccmd/nacos-config-sdk/blob/master/tests/README.md) · [Benchmark results](https://github.com/ccccccmd/nacos-config-sdk/blob/master/benchmarks/README.md) · [Packaging](https://github.com/ccccccmd/nacos-config-sdk/blob/master/NUGET.md)

[Contribute](https://github.com/ccccccmd/nacos-config-sdk/blob/master/CONTRIBUTING.md) · [Report an issue](https://github.com/ccccccmd/nacos-config-sdk/issues/new/choose) · [Security](https://github.com/ccccccmd/nacos-config-sdk/blob/master/SECURITY.md) · [Code of conduct](https://github.com/ccccccmd/nacos-config-sdk/blob/master/CODE_OF_CONDUCT.md)
