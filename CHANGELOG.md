# Changelog · 更新记录

[NuGet](https://www.nuget.org/packages/Nacos.Config.Lite/) · [GitHub releases](https://github.com/ccccccmd/nacos-config-sdk/releases)

## Unreleased · 尚未发布

- The new icon shows three mint sliders on a dark teal background.
- The console sample reads one entry by default. Use `watch` to follow JSON changes or `roundtrip` to publish and remove a temporary entry. The sample now targets .NET 10.
- The English and Chinese guides use the same ASP.NET Core example. The repository now includes a configuration reference, contribution guidelines and a private security reporting link.

新图标采用深青色底和三枚薄荷绿滑块。

控制台示例改用 .NET 10，默认只读取一条配置。运行 `watch` 可以持续监听 JSON 变更，需要演示发布和删除时再运行 `roundtrip`。

中英文首页使用同一份 ASP.NET Core 示例。仓库新增配置参考、参与开发指南和私密安全反馈入口。

## [1.1.0](https://github.com/ccccccmd/nacos-config-sdk/releases/tag/v1.1.0) · 2025-12-30

`AddNacosConfiguration` loads JSON into `IConfiguration`. Nested objects and arrays map to configuration keys. Set `reloadOnChange` to `true` to reload after a change. Existing `INacosConfigService` calls still work.

`AddNacosConfiguration` 可以把 JSON 加载到 `IConfiguration`，将嵌套对象和数组展开为配置键。开启 `reloadOnChange` 后，变更会触发重载。原有的 `INacosConfigService` 调用方式仍然可用。

This release also includes fixes to listener cleanup and the background token refresh task. The public Git tag and the commit recorded in the package differ. See the [packaging notes](NUGET.md).

这个版本还修正了监听资源释放和后台令牌刷新任务的处理。公开标签和包内记录的提交不同，详见[打包说明](NUGET.md)。

## [1.0.0](https://github.com/ccccccmd/nacos-config-sdk/releases/tag/v1.0.0) · 2025-12-19

The first stable release includes HTTP reads, publishing and deletion, long polling, authentication and local snapshots. It also fixes an error when the listening channel closes during disposal.

首个稳定版支持通过 HTTP 读取、发布和删除配置，提供长轮询、认证和本地快照，并修复了释放资源时关闭监听通道引发的异常。

## [1.0.0-rc.1](https://github.com/ccccccmd/nacos-config-sdk/releases/tag/v1.0.0-rc.1) · 2025-12-07

The release candidate includes synchronous and asynchronous callbacks, username and password authentication, AK/SK signing, and builds for .NET 6, 8, 9 and 10.

首个候选版包含同步和异步回调、用户名密码认证及 AK/SK 签名，提供 .NET 6、8、9、10 四个目标框架的程序集。
