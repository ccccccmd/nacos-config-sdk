# Build and test · 构建与测试

Use the .NET 10 SDK at the repository root. The library targets `net6.0`, `net8.0`, `net9.0` and `net10.0`. The sample, test project and benchmarks run on .NET 10.

在仓库根目录使用 .NET 10 SDK。类库面向 .NET 6、8、9、10，示例、测试和性能基准使用 .NET 10。

```sh
dotnet build NacosConfigSdk.sln -c Release
```

## Start a local server · 启动本地实例

These commands create a disposable Nacos 2.3.2 server and bind only its HTTP port to the loopback address. This instance has no authentication. It has no persistent data volume. If port 8848 is in use, pick a different host port and update the client settings.

下面的命令启动 Nacos 2.3.2 临时实例，仅将 HTTP 端口绑定到本机回环地址。实例未开启鉴权，也没有挂载持久化数据卷。若 8848 已被占用，请更换宿主机端口并同步修改客户端地址。

```sh
docker run --detach --rm --name ncl-local --publish 127.0.0.1:8848:8848 --env MODE=standalone --env NACOS_AUTH_ENABLE=false --env JVM_XMS=256m --env JVM_XMX=512m --env JVM_XMN=128m nacos/nacos-server:v2.3.2
docker logs --tail 10 ncl-local
```

Wait for `Nacos started successfully`. Open the [local console](http://localhost:8848/nacos/) to publish the greeting used in the [web example](README.md) or [console sample](samples/README.md).

日志出现 `Nacos started successfully` 后，打开[本机控制台](http://localhost:8848/nacos/)，按 [Web 示例](README.zh-CN.md)或[控制台示例](samples/README.md)发布问候语。

## Run the tests · 运行测试

Follow the [test setup](tests/README.md) to create `tests/NacosConfigTests/appsettings.Test.json`. The suite writes and deletes data. Check the target address and namespace first.

按[测试说明](tests/README.md)创建 `tests/NacosConfigTests/appsettings.Test.json`。测试会写入和删除数据，请先核对目标地址和命名空间。

```sh
dotnet test tests/NacosConfigTests -c Release
```

Stop the temporary server when you finish. Docker removes the container and its data.

结束后停止临时实例。Docker 会自动移除容器和其中的数据。

```sh
docker stop ncl-local
```

[Official Nacos images · 官方镜像](https://github.com/nacos-group/nacos-docker) · [Benchmarks · 性能基准](benchmarks/README.md) · [Local packaging · 本地打包](NUGET.md)
