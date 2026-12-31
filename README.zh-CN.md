<p align="center"><img src="assets/logo.svg" width="72" height="72" alt=""></p>
<h1 align="center">Nacos.Config.Lite</h1>
<p align="center">用 HTTP 读取和监听 Nacos 配置的 .NET 客户端，无需 gRPC。</p>
<p align="center">
  <a href="README.md" lang="en">English</a> ·
  <a href="https://ccccccmd.github.io/nacos-config-sdk/zh-CN/">官网</a> ·
  <a href="https://www.nuget.org/packages/Nacos.Config.Lite/">NuGet</a> ·
  <a href="samples/README.md">示例</a> ·
  <a href="docs/configuration.md">配置参考</a> ·
  <a href="CHANGELOG.md">更新记录</a> ·
  <a href="LICENSE">Apache 2.0</a>
</p>
<p align="center"><sub>支持 .NET 6、8、9、10。已在 .NET 10 和 Nacos 2.3.2 单机版上验证读写和热更新。</sub></p>

在 ASP.NET Core 里读取 JSON，可以直接用 `IConfiguration`。如果需要原文、变更回调，或要发布和删除配置，可以用 `INacosConfigService`。两种方式共用同一个客户端。

## 在 ASP.NET Core 中读取配置

在本机启动 Nacos 2.3.2，地址为 `http://localhost:8848`，示例使用未开启鉴权的本地实例。[构建指南](BUILD.md) 提供了 Docker 启动命令。

打开 Nacos 控制台，在 public 命名空间发布下面的 JSON。**Data ID** 填 `greeting.json`，**Group** 填 `DEFAULT_GROUP`。

```json
{ "Demo": { "Message": "Hello from Nacos" } }
```

用 .NET 10 SDK 创建一个 Web 项目。已有项目只需执行最后一条安装命令。

```sh
dotnet new web -n NacosDemo
cd NacosDemo
dotnet add package Nacos.Config.Lite
```

将 `Program.cs` 的内容替换为以下代码。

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

运行项目，然后打开 [localhost:5080](http://localhost:5080/)。

```sh
dotnet run --no-launch-profile -- --urls http://localhost:5080
```

页面会显示 `Hello from Nacos`。在 Nacos 中修改 `Message` 并重新发布，刷新页面就能看到新值，无需重启应用。这个接口只用于在本机查看示例问候语，请勿用它展示业务配置。

如果页面显示 `(missing)`，先核对服务地址、命名空间 ID、Group 和 Data ID。请**先发布 JSON，再启动应用**。配置提供程序首次加载到有效 JSON 后才会订阅变更。首次读取失败或内容为空时，修正配置后需要重启示例。

[在浏览器里试试热更新](https://ccccccmd.github.io/nacos-config-sdk/zh-CN/#reload)，看看发布的 JSON 格式有误或整条配置被删除时，应用会保留哪句问候语。演示无需连接 Nacos。

<p align="center">
  <a href="https://ccccccmd.github.io/nacos-config-sdk/zh-CN/"><img src="assets/website-zh-CN.jpg" width="720" alt="打开 Nacos.Config.Lite 中文官网，查看快速开始和热更新演示"></a>
</p>

## 服务端兼容性

| Nacos 版本 | 验证范围 |
| --- | --- |
| 2.3.2 | 集成测试在未开启鉴权的单机实例上通过，覆盖读取、发布、删除、变更回调和 JSON 热更新。 |
| 其他 2.x 和 1.x | 尚未验证兼容性。 |
| 3.x | 尚未适配。SDK 仍调用 `/v1/cs/configs` 和 `/v1/cs/configs/listener`，[3.x 客户端 API](https://nacos.io/docs/latest/manual/user/open-api/) 不提供 HTTP 长轮询监听接口。 |

## 读取原文或监听单条配置

如果只需要客户端，注册 `AddNacosConfigService` 后可以省略 `AddNacosConfiguration`。在 `Program.cs` 顶部加上 `using Nacos.Config.Core;`，把这段代码放在 `builder.Build()` 之后、`app.Run()` 之前。

```csharp
var client = app.Services.GetRequiredService<INacosConfigService>();
var json = await client.GetConfigAsync("greeting.json", "DEFAULT_GROUP");

using var subscription = client.Subscribe("greeting.json", "DEFAULT_GROUP",
    change => Console.WriteLine($"Updated at {change.Timestamp:O}"));
```

保留订阅对象，调用 `Dispose()` 即可停止监听。首次轮询时可能收到当前值的回调。删除配置不会触发回调。

也可以在仓库根目录运行控制台示例。第一条命令只读取一次并显示字符数，第二条持续监听 JSON，按回车退出。

```sh
dotnet run --project samples/NacosConfigSample
dotnet run --project samples/NacosConfigSample -- watch
```

这两条命令都不会写入 Nacos。[写入示例](samples/README.md) 需要单独运行，每次都会生成新的 Data ID。

## 服务不可用时会读到什么

SDK 默认启用本地文件。上面的示例关闭了这个选项，便于确认读到的是服务端数据。

1. 如果本地有非空的应急配置，优先使用该文件。
2. 否则向 Nacos 请求配置。成功读到非空内容后，客户端会保存一份快照。
3. 请求失败时，客户端会尝试读取快照。配置不存在时返回 `null`。如果服务端拒绝访问并触发 `UnauthorizedAccessException`，客户端会将异常抛给调用方。

快照会保存配置原文。配置含敏感信息时，先查看[文件路径、认证与超时设置](docs/configuration.md)。示例中的 Nacos 配置源最后加入，后续读取同名键时以 Nacos 的值为准。

## 开发资料

[构建与测试](BUILD.md) · [测试用例](tests/README.md) · [性能实测](benchmarks/README.md) · [NuGet 打包](NUGET.md)

[参与开发](CONTRIBUTING.md) · [提交问题](https://github.com/ccccccmd/nacos-config-sdk/issues/new/choose) · [安全反馈](SECURITY.md) · [行为准则](CODE_OF_CONDUCT.md)
