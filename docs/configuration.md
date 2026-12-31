# Configuration reference · 配置参考

Pass these options to `AddNacosConfigService`. Defaults come from [NacosConfigOptions](../src/Models/NacosConfigOptions.cs).

在 `AddNacosConfigService` 中设置以下参数。默认值见 [NacosConfigOptions](../src/Models/NacosConfigOptions.cs)。

| Option · 选项 | Default · 默认值 | Behavior · 用途 |
| --- | --- | --- |
| `ServerAddresses` | Required · 必填 | One or more base URLs, such as `http://localhost:8848`. 填一个或多个服务地址，路径单独设置。 |
| `ContextPath` | `nacos` | Server path prefix. 服务端路径前缀。 |
| `Namespace` | `""` | Leave empty for public. Use the namespace ID for other namespaces. public 留空，其他命名空间填 ID。 |
| `UserName`, `Password` | `null` | Username and password. 用户名和密码。 |
| `AccessKey`, `SecretKey` | `null` | Supply both for AK/SK authentication. 两项同时填写才会使用 AK/SK。 |
| `DefaultTimeoutMs` | `15000` | Request timeout for configuration operations. 配置读写超时，单位为毫秒。 |
| `MaxRetry` | `3` | Retry count for transient HTTP failures. 短暂 HTTP 故障的重试次数。 |
| `RetryDelayMs` | `2000` | First retry delay in milliseconds. Each subsequent delay doubles. 首次重试前的等待时间，之后逐次翻倍。 |
| `LongPollingTimeoutMs` | `30000` | Long poll timeout in milliseconds. 单次长轮询的超时时间。 |
| `ListenIntervalMs` | `1000` | Delay when there are no active listeners. 没有监听任务时的等待时间。 |
| `ConfigBatchSize` | `3000` | The SDK validates this option but currently sends all watched keys together. 当前只校验取值，监听请求尚未按此值分批。 |
| `EnableSnapshot` | `true` | Controls both overrides and snapshots. 同时控制应急文件与快照。 |
| `SnapshotPath` | `null` | Defaults to `LocalApplicationData/nacos/config`. 默认位于当前用户的本地应用数据目录。 |

## Authentication · 认证

A nonempty `UserName` takes precedence over AK/SK. Without a username or a complete key pair the client sends unauthenticated requests. Supply one set of credentials through the host. Keep debug logs, request URLs and token responses out of public reports.

客户端优先使用用户名密码，其次使用完整的 AK/SK。未填写用户名且密钥不完整时，客户端会发送未认证的请求。通过宿主应用提供一套凭据即可。请勿在公开反馈中粘贴调试日志、请求地址或登录响应。

```csharp
builder.Services.AddNacosConfigService(options =>
{
    options.ServerAddresses.Add("http://localhost:8848");
    options.Namespace = builder.Configuration["Nacos:Namespace"] ?? "";
    options.UserName = builder.Configuration["Nacos:UserName"];
    options.Password = builder.Configuration["Nacos:Password"];
});
```

The default ASP.NET Core environment provider maps `Nacos__UserName` to `Nacos:UserName`. The [console sample](../samples/README.md) adds the `NCL_` prefix.

ASP.NET Core 默认将环境变量 `Nacos__UserName` 映射到 `Nacos:UserName`。[控制台示例](../samples/README.md) 另加了 `NCL_` 前缀。

## Client operations · 客户端操作

After registering the client, inject [INacosConfigService](../src/Core/INacosConfigService.cs) into the class that uses it. Each call uses the configured namespace. An empty group resolves to `DEFAULT_GROUP`.

注册客户端后，可在业务类中注入 [INacosConfigService](../src/Core/INacosConfigService.cs)。各个方法使用同一个命名空间。Group 为空时使用 `DEFAULT_GROUP`。

| Method · 方法 | Behavior · 行为 |
| --- | --- |
| `GetConfigAsync(dataId, group)` | Reads the original string in any format. 读取配置原文，不限 JSON。 |
| `Subscribe(dataId, group, callback)` | Accepts a synchronous callback or a function returning `Task`. 支持同步或异步回调，释放返回的订阅对象即可取消监听。 |
| `PublishConfigAsync(dataId, group, content, type)` | Creates or replaces an entry. The default type is `text`. 新增或覆盖配置，默认类型为 `text`。 |
| `RemoveConfigAsync(dataId, group)` | Deletes the entry on the server. 删除服务端的配置。 |

The write methods return a Boolean and can also throw. Use a fresh ID for experiments. The [write example](../samples/NacosConfigSample/WriteExample.cs) checks the result and reads back the published content.

写操作会返回布尔值，也可能抛出异常。试用时请使用新的 Data ID。[写入示例](../samples/NacosConfigSample/WriteExample.cs)会检查操作结果并回读发布的内容。

## JSON and reloads · JSON 与热更新

`AddNacosConfiguration` reads JSON. The provider maps `{"Servers":[{"Port":8848}]}` to `Servers:0:Port`. It subscribes after the first successful load unless you pass `reloadOnChange: false`. On a later parse error, it keeps the last valid values. A deletion does not clear the values already loaded.

`AddNacosConfiguration` 解析 JSON，例如上面的数组元素对应 `Servers:0:Port`。首次加载成功后会自动订阅，也可以传入 `reloadOnChange: false` 关闭。后续发布的 JSON 解析失败时，应用会保留上次的有效值。删除配置也不会清空已加载的值。

The web example adds the source after `builder.Build()` to reuse `app.Services`. Values are available to subsequent reads. This is too late for settings that the host already used to build services. A bound object is a snapshot. To follow changes, read `IConfiguration` again or use `IOptionsMonitor<T>`.

首页示例在 `builder.Build()` 后添加配置源，以便复用 `app.Services`。此时读到的新值不会改变宿主在构建期间已经使用的设置。一次绑定得到的对象也不会自行更新。需要最新值时，重新读取 `IConfiguration` 或使用 `IOptionsMonitor<T>`。

To bind the greeting to a class, register the section **before** building the app. The section refers to the live configuration. Read `IOptionsMonitor<GreetingOptions>.CurrentValue.Message` when handling a request.

使用强类型配置时，在 `builder.Build()` **之前**注册配置节。配置节会随配置源更新。处理请求时，通过注入的 `IOptionsMonitor<GreetingOptions>` 读取 `CurrentValue.Message`。

```csharp
builder.Services.Configure<GreetingOptions>(builder.Configuration.GetSection("Demo"));
```

In `GreetingOptions.cs` · 新建 `GreetingOptions.cs` 文件

```csharp
public sealed class GreetingOptions
{
    public string? Message { get; set; }
}
```

## Local files · 本地文件

| File · 文件 | Path under `SnapshotPath` · 相对路径 |
| --- | --- |
| Manual override · 应急文件 | `data/config-data/{tenant}/{group}/{dataId}` |
| Snapshot · 快照 | `snapshot/{tenant}/{group}/{dataId}` |

An empty namespace maps to `public` in both paths. The SDK reads a nonempty override before contacting Nacos. A snapshot can be older than the last change notification. Successful reads and publishes update it. The listener alone does not. Give each server environment its own directory because the paths do not include a server address.

命名空间为空时，目录名用 `public`。非空的应急文件优先于服务端配置。成功读取或发布配置会更新快照，单独收到变更通知不会更新快照。文件路径不含服务器地址，不同环境请使用不同目录。

These files contain the original text. Restrict directory access or set `EnableSnapshot = false` to disable both paths. In `GetConfigAsync`, a missing or empty entry returns `null`. An `UnauthorizedAccessException` propagates. Neither result triggers a snapshot read.

文件按原文保存。请限制目录访问权限，或设置 `EnableSnapshot = false` 同时禁用两类文件。`GetConfigAsync` 遇到配置不存在或内容为空时返回 `null`，遇到 `UnauthorizedAccessException` 时抛出异常。这两种情况都不会回退到快照。

[English quick start](../README.md) · [中文快速开始](../README.zh-CN.md)
