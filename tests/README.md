# Integration tests · 集成测试

Use the .NET 10 SDK and an [isolated Nacos server](../BUILD.md). The suite publishes and deletes entries with fixed IDs. Avoid shared namespaces and concurrent runs against the same instance.

请使用 .NET 10 SDK 和[独立的 Nacos 实例](../BUILD.md)。测试会发布和删除固定 ID 的配置。请勿使用共享命名空间，也不要对同一实例并行运行多套测试。

## Setup · 准备

At the repository root, copy [the example](NacosConfigTests/appsettings.Test.example.json) to `tests/NacosConfigTests/appsettings.Test.json` if the file does not exist. Check the address before running the tests. The example uses the public namespace on localhost with authentication off. Git ignores the local file.

在仓库根目录将[示例配置](NacosConfigTests/appsettings.Test.example.json)复制为 `tests/NacosConfigTests/appsettings.Test.json`。如果已有本地文件，请先检查地址，避免覆盖原配置。示例使用本机未开启鉴权的 public 命名空间。Git 会忽略本地文件。

```powershell
$path = "tests/NacosConfigTests/appsettings.Test.json"
if (!(Test-Path -LiteralPath $path)) {
    Copy-Item tests/NacosConfigTests/appsettings.Test.example.json $path
}
```

## Run · 运行

```sh
dotnet test tests/NacosConfigTests -c Release
dotnet test tests/NacosConfigTests -c Release --filter "FullyQualifiedName~ConfigListenerTests"
```

| Class · 测试类 | Coverage · 范围 |
| --- | --- |
| `ConfigOperationsTests` | Publish, read, update and delete · 发布、读取、更新与删除 |
| `ConfigListenerTests` | One or more listeners, removing a listener · 单个监听、多监听及取消订阅 |
| `AsyncCallbackTests` | Async callbacks, exceptions and disposal · 异步回调、异常与释放 |
| `ConfigurationIntegrationTests` | Source registration, JSON mapping, initial load and reload · 注册、JSON 映射、初次加载和热更新 |

The listener tests wait for long polling. If a test times out, check the server version, namespace and permissions. Remove tokens, server URLs and configuration values before sharing logs.

监听测试需要等待长轮询。如果测试超时，请检查服务端版本、命名空间和权限。分享日志前请移除令牌、服务器地址和配置值。
