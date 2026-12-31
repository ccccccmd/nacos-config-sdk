# Console sample · 控制台示例

Use the .NET 10 SDK and a [local Nacos server](../BUILD.md). Run the commands at the repository root. The sample disables local snapshots and keeps configuration values out of the console.

使用 .NET 10 SDK 和[本机 Nacos 实例](../BUILD.md)，在仓库根目录运行命令。示例关闭本地快照，控制台不会显示配置值。

## Read and watch · 读取与监听

In the public namespace, publish `greeting.json` in `DEFAULT_GROUP`. Set the format to JSON.

在 public 命名空间下创建 `greeting.json`，Group 填 `DEFAULT_GROUP`，选择 JSON 格式并发布。

```json
{ "Demo": { "Message": "Hello from Nacos" } }
```

```sh
dotnet run --project samples/NacosConfigSample
dotnet run --project samples/NacosConfigSample -- watch
```

- `read` runs by default. It prints the character count and exits. Missing or empty content returns exit code 1.
- `watch` checks for `Demo:Message` on each reload. Edit the JSON and publish it again. Press Enter to exit. The first poll can report the initial value.

默认命令 `read` 只显示字符数，读不到内容时返回退出码 1。`watch` 在每次重载后检查 `Demo:Message` 是否存在。修改并发布 JSON 即可看到提示，按回车退出。首次轮询也可能提示一次重载。

## Use a different server · 更换服务地址

Copy [appsettings.example.json](NacosConfigSample/appsettings.example.json) to `appsettings.local.json` in the same directory. Both commands above read that file. Git ignores it. Leave `Namespace` empty for public. For other namespaces, enter the ID.

将 [appsettings.example.json](NacosConfigSample/appsettings.example.json) 复制为同目录下的 `appsettings.local.json`。上面的两条命令都会读取这个文件。Git 会忽略本地配置文件。public 的 `Namespace` 留空，其他命名空间填 ID。

Environment variables override the local file. These PowerShell settings apply to the current session. Supply credentials through your environment only if the server requires them.

环境变量会覆盖本地文件。以下 PowerShell 设置对当前会话生效。只有服务端需要鉴权时才需要提供凭据。

```powershell
$env:NCL_Nacos__ServerAddresses__0 = "http://localhost:8848"
$env:NCL_DataId = "greeting.json"
$env:NCL_Group = "DEFAULT_GROUP"
```

| Setting · 设置 | Environment variables · 环境变量 |
| --- | --- |
| Namespace ID · 命名空间 ID | `NCL_Nacos__Namespace` |
| Account · 账号 | `NCL_Nacos__UserName`, `NCL_Nacos__Password` |
| AK/SK | `NCL_Nacos__AccessKey`, `NCL_Nacos__SecretKey` |

## Publish and remove · 发布与删除

Run this command only against a disposable server. [WriteExample.cs](NacosConfigSample/WriteExample.cs) generates a unique `ncl-<id>.json` in `NCL_SAMPLE`, reads it back and attempts to remove it in `finally`. If the process stops early, check the printed ID for leftovers. The command uses the configured server and namespace, but ignores `DataId` and `Group`.

请只在临时实例运行。[WriteExample.cs](NacosConfigSample/WriteExample.cs) 使用已配置的服务器和命名空间，在 `NCL_SAMPLE` 分组下生成唯一的 `ncl-<id>.json`，发布、回读并在 `finally` 中尝试删除。它不会写入你指定的 `DataId` 和 `Group`。如果进程中断，可按控制台显示的 ID 检查是否有残留。

```sh
dotnet run --project samples/NacosConfigSample -- roundtrip
```

[Read once · 单次读取](NacosConfigSample/Program.cs) · [Watch JSON · 监听 JSON](NacosConfigSample/ConfigurationIntegrationExample.cs) · [Options · 配置参考](../docs/configuration.md)
