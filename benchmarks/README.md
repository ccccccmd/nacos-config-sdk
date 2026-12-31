# Benchmarks · 性能基准

These BenchmarkDotNet measurements describe a past run on an Alibaba Cloud ECS instance with 1 vCPU, 2 GB of RAM and Nacos v2.3.2.0. The original report did not record the client runtime, payload sizes or whether every key existed.

以下是历史测试数据。服务端为阿里云 ECS，配置为 1 核、2 GB 内存，原始记录中的 Nacos 版本为 v2.3.2.0。记录未注明客户端运行时、配置大小或每个键是否都存在。

| Concurrent reads · 并发读取数 | Mean per batch · 每批平均耗时 | StdDev · 标准差 | Allocated per batch · 每批分配量 |
| ---: | ---: | ---: | ---: |
| 10 | 31.09 ms | 2.874 ms | 112.79 KB |
| 50 | 47.30 ms | 2.233 ms | 543.37 KB |
| 100 | 77.03 ms | 14.290 ms | 1086.37 KB |

`ConcurrentRequests` waits for the entire batch. The 77.03 ms value measures 100 concurrent requests completing together. The allocation column counts managed allocations during that batch. It does not measure peak memory.

`ConcurrentRequests` 会等待整批请求完成。77.03 ms 是 100 个并发请求全部结束的平均耗时。分配量统计这一批请求产生的托管内存分配，不能用来推算进程内存峰值。

## Run locally · 本地运行

Use the .NET 10 SDK and a [disposable Nacos instance](../BUILD.md). Copy [the example](NacosBenchmarks/appsettings.Benchmark.example.json) to `benchmarks/NacosBenchmarks/appsettings.Benchmark.json`. Check the server and namespace. The default benchmark publishes and deletes `BENCHMARK_GROUP/benchmark-config`.

使用 .NET 10 SDK 和[临时 Nacos 实例](../BUILD.md)。将[配置示例](NacosBenchmarks/appsettings.Benchmark.example.json)复制为 `benchmarks/NacosBenchmarks/appsettings.Benchmark.json`，确认服务器和命名空间。默认基准会发布和删除 `BENCHMARK_GROUP/benchmark-config`。

```sh
cd benchmarks/NacosBenchmarks
dotnet run -c Release
```

[Program.cs](NacosBenchmarks/Program.cs) runs `ConfigOperationBenchmarks` by default. To repeat the concurrent reads, select `ConnectionPoolingBenchmarks` in `Main` instead. Create `concurrent-config-0` through `concurrent-config-9` in `DEFAULT_GROUP` first. A missing entry also completes a request.

[Program.cs](NacosBenchmarks/Program.cs) 默认运行 `ConfigOperationBenchmarks`。测量表中的并发读取时，将 `Main` 里的基准类换成 `ConnectionPoolingBenchmarks`，并先在 `DEFAULT_GROUP` 创建 `concurrent-config-0` 到 `concurrent-config-9`。配置不存在时，请求同样会结束。

`SnapshotPerformanceBenchmarks` compares reads with snapshot writes enabled and disabled. It reads `snapshot-test-0` through `snapshot-test-9` in `DEFAULT_GROUP`. Report the runtime, server version, payload size, network and snapshot setting with any new results.

`SnapshotPerformanceBenchmarks` 对比开启与关闭快照时的读取耗时，使用 `DEFAULT_GROUP` 下的 `snapshot-test-0` 到 `snapshot-test-9`。提交新数据时，请记录运行时、服务端版本、配置大小、网络环境和快照设置。
