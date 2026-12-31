<p align="center"><img src="https://raw.githubusercontent.com/ccccccmd/nacos-config-sdk/master/assets/logo.svg" width="72" height="72" alt=""></p>
<h1 align="center">Nacos.Config.Lite</h1>
<p align="center">A .NET client that reads and watches Nacos configuration over HTTP. No gRPC required.</p>
<p align="center">
  <a href="https://github.com/ccccccmd/nacos-config-sdk/blob/master/README.zh-CN.md" lang="zh-CN">简体中文</a> ·
  <a href="https://ccccccmd.github.io/nacos-config-sdk/">Website</a> ·
  <a href="https://www.nuget.org/packages/Nacos.Config.Lite/">NuGet</a> ·
  <a href="https://github.com/ccccccmd/nacos-config-sdk/blob/master/samples/README.md">Samples</a> ·
  <a href="https://github.com/ccccccmd/nacos-config-sdk/blob/master/docs/configuration.md">Options</a> ·
  <a href="https://github.com/ccccccmd/nacos-config-sdk/blob/master/CHANGELOG.md">Changelog</a> ·
  <a href="https://github.com/ccccccmd/nacos-config-sdk/blob/master/LICENSE">Apache 2.0</a>
</p>
<p align="center"><sub>Targets .NET 6, 8, 9 and 10. Reads, writes and hot reload tested on .NET 10 with Nacos 2.3.2 in standalone mode.</sub></p>

Use `IConfiguration` to read JSON in an ASP.NET Core app. If you need the original text, a change callback, or a way to publish and remove entries, use `INacosConfigService`. Both use the same client.

## Read a setting in ASP.NET Core

Start with a local Nacos 2.3.2 server at `http://localhost:8848` with authentication off. See [local setup](https://github.com/ccccccmd/nacos-config-sdk/blob/master/BUILD.md) for a Docker command.

In the Nacos console, publish this JSON in the public namespace. Set **Data ID** to `greeting.json` and **Group** to `DEFAULT_GROUP`.

```json
{ "Demo": { "Message": "Hello from Nacos" } }
```

Create a web app with the .NET 10 SDK. For an existing project, run only the package command.

```sh
dotnet new web -n NacosDemo
cd NacosDemo
dotnet add package Nacos.Config.Lite
```

Replace `Program.cs` with the following code.

```csharp
using Nacos.Config.Configuration;
using Nacos.Config.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddNacosConfigService(options =>
{
    options.ServerAddresses.Add(builder.Configuration["Nacos:Server"] ?? "http://localhost:8848");
    options.EnableSnapshot = false;
});

var app = builder.Build();
builder.Configuration.AddNacosConfiguration(
    app.Services, "greeting.json", "DEFAULT_GROUP", reloadOnChange: true);

app.MapGet("/", (IConfiguration config) => config["Demo:Message"] ?? "(missing)");
app.Run();
```

Start the app, then open [localhost:5080](http://localhost:5080/).

```sh
dotnet run --no-launch-profile -- --urls http://localhost:5080
```

The page shows `Hello from Nacos`. Change `Message` in Nacos, publish again and refresh the page. The app reads the updated value without a restart. Keep this endpoint local and use only the sample greeting.

If the page shows `(missing)`, check the server address, namespace ID, group and data ID. Publish valid JSON **before** starting the app. If the first load fails or returns no content, restart the app after correcting the entry. The provider starts listening only after it loads JSON.

[Try hot reload in your browser](https://ccccccmd.github.io/nacos-config-sdk/#reload) to see which greeting the app keeps if you publish invalid JSON or delete the entry. The demo runs without a Nacos server.

<p align="center">
  <a href="https://ccccccmd.github.io/nacos-config-sdk/"><img src="https://raw.githubusercontent.com/ccccccmd/nacos-config-sdk/master/assets/website-en.jpg" width="720" alt="Open the Nacos.Config.Lite website with the quick start and hot reload demo"></a>
</p>

## Choose a server version

| Nacos server | What we checked |
| --- | --- |
| 2.3.2 | The integration suite passed on a standalone server with authentication off. It covers reads, publishing, deletion, callbacks and JSON reloads. |
| Other 2.x versions and 1.x | Compatibility has not been verified. |
| 3.x | Unsupported. The SDK calls `/v1/cs/configs` and `/v1/cs/configs/listener`. The [3.x client API](https://nacos.io/docs/latest/manual/user/open-api/) has no HTTP long polling endpoint. |

## Read the original text or watch one entry

After `AddNacosConfigService`, you can skip `AddNacosConfiguration` if the app only needs the client. Add `using Nacos.Config.Core;` at the top of `Program.cs`. Put this block after `builder.Build()` and before `app.Run()`.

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

[Build and test](https://github.com/ccccccmd/nacos-config-sdk/blob/master/BUILD.md) · [Test cases](https://github.com/ccccccmd/nacos-config-sdk/blob/master/tests/README.md) · [Benchmark results](https://github.com/ccccccmd/nacos-config-sdk/blob/master/benchmarks/README.md) · [Packaging](https://github.com/ccccccmd/nacos-config-sdk/blob/master/NUGET.md)

[Contribute](https://github.com/ccccccmd/nacos-config-sdk/blob/master/CONTRIBUTING.md) · [Report an issue](https://github.com/ccccccmd/nacos-config-sdk/issues/new/choose) · [Security](https://github.com/ccccccmd/nacos-config-sdk/blob/master/SECURITY.md) · [Code of conduct](https://github.com/ccccccmd/nacos-config-sdk/blob/master/CODE_OF_CONDUCT.md)
