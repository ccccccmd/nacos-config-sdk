# [![Nacos.Config.Lite](assets/readme.jpg)](https://ccccccmd.github.io/nacos-config-sdk/zh-CN/)

<p align="center">在 .NET 中通过 HTTP 读取 Nacos 配置，更新 JSON 无需重启应用。</p>

<p align="center">
  <a href="README.md" lang="en">English</a> &nbsp;·&nbsp;
  <a href="https://ccccccmd.github.io/nacos-config-sdk/zh-CN/quick-start/">文档</a> &nbsp;·&nbsp;
  <a href="https://ccccccmd.github.io/nacos-config-sdk/zh-CN/#reload">演示</a> &nbsp;·&nbsp;
  <a href="https://www.nuget.org/packages/Nacos.Config.Lite/">NuGet</a>
</p>

```sh
dotnet add package Nacos.Config.Lite
```

## ASP.NET Core 热更新

<details>
<summary>新建 .NET 项目并启动本地 Nacos</summary>

用 .NET 10 SDK 新建项目并安装包。

```sh
dotnet new web -n NacosDemo
cd NacosDemo
dotnet add package Nacos.Config.Lite
```

[用 Docker 启动 Nacos 2.3.2](https://ccccccmd.github.io/nacos-config-sdk/zh-CN/quick-start/#server)。示例连接 `http://localhost:8848`，仅在本机运行，未开启鉴权。

</details>

在 Nacos 的 public 命名空间发布以下 JSON。Data ID 填 `greeting.json`，Group 填 `DEFAULT_GROUP`。

```json
{
  "Demo": {
    "Message": "Hello from Nacos"
  }
}
```

将示例项目的 `Program.cs` 替换为以下代码。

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

运行示例，打开 [localhost:5080](http://localhost:5080/)。页面会显示 `Hello from Nacos`。

```sh
dotnet run --no-launch-profile -- --urls http://localhost:5080
```

在 Nacos 中修改 `Message` 并发布。等应用收到变更后，刷新页面，`IConfiguration` 就会读到新值。这个接口仅供本机查看示例问候语，请勿用它展示业务配置。

<details>
<summary>页面显示 (missing)，或者配置没有更新</summary>

先核对服务地址、命名空间 ID、Group 和 Data ID。首次加载有效 JSON 后，应用才会订阅变更。如果首次读取失败或返回空内容，请先发布有效 JSON，再重启示例。

[在浏览器里试试热更新](https://ccccccmd.github.io/nacos-config-sdk/zh-CN/#reload)。发布错误的 JSON 或删除配置，看看应用会保留哪个值。演示无需连接 Nacos。

</details>

## 服务端兼容性

SDK 支持 .NET 6、8、9、10，通过 HTTP 长轮询监听配置，无需 gRPC。

| Nacos 版本 | 验证范围 |
| --- | --- |
| 2.3.2 | 已在 .NET 10 和未开启鉴权的单机实例上验证读取、发布、删除、回调和 JSON 热更新。 |
| 其他 2.x 和 1.x | 尚未验证。 |
| 3.x | 暂不支持。SDK 依赖 `/v1/cs/configs` 和 `/v1/cs/configs/listener`，[3.x 客户端 API](https://nacos.io/docs/latest/manual/user/open-api/) 不提供 HTTP 长轮询监听接口。 |

## 读取原文或监听单条配置

用 `INacosConfigService` 可以直接读取原文、订阅变更或[发布和删除配置](https://ccccccmd.github.io/nacos-config-sdk/zh-CN/api/#write)。只用这个接口时，保留 `AddNacosConfigService` 即可省略 `AddNacosConfiguration`。

在 `Program.cs` 顶部加上 `using Nacos.Config.Core;`，把这段代码放在 `builder.Build()` 之后、`app.Run()` 之前。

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

## 项目资料

[配置参考](docs/configuration.md) · [控制台示例](samples/README.md) · [更新记录](CHANGELOG.md) · [Apache 2.0](LICENSE)

[构建与测试](BUILD.md) · [测试用例](tests/README.md) · [性能实测](benchmarks/README.md) · [NuGet 打包](NUGET.md)

[参与开发](CONTRIBUTING.md) · [提交问题](https://github.com/ccccccmd/nacos-config-sdk/issues/new/choose) · [安全反馈](SECURITY.md) · [行为准则](CODE_OF_CONDUCT.md)
