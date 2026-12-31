# Contributing · 参与开发

For a small fix, open a pull request with the failing example and the result you expect. For a new API or a change to default behavior, describe the use case in an [issue](https://github.com/ccccccmd/nacos-config-sdk/issues/new/choose) first. English and Simplified Chinese are both welcome.

小修复可以直接提交拉取请求，附上复现示例和预期结果。新增 API 或调整默认行为前，建议先在 [Issue](https://github.com/ccccccmd/nacos-config-sdk/issues/new/choose) 里说明使用场景。中文、英文均可。

## Working on the SDK · 修改 SDK

- Follow the [build guide](BUILD.md). Run integration tests against an isolated server. The suite writes and deletes configurations.
- For changes to listening, check the first callback, later updates and disposal. For changes to storage, check missing values, denied access and an unreachable server separately.
- Include the .NET target, Nacos version, authentication mode and commands you ran. Say which combinations you did not test. Include comparable measurements for performance changes.

按[构建指南](BUILD.md)操作。集成测试会写入和删除配置，请使用独立实例。调整监听逻辑时，检查首次回调、后续更新和取消订阅。调整存储逻辑时，分别验证配置缺失、拒绝访问和服务不可达。

请写明目标框架、Nacos 版本、认证方式、执行过的命令和未验证的组合。性能改动请附上同一环境的前后测量结果。

## Documentation and examples · 文档与示例

Keep [English](README.md) and [Simplified Chinese](README.zh-CN.md) instructions in sync. Try changed commands in a clean project. New examples should read by default and make writes explicit.

同步维护[英文](README.md)和[中文](README.zh-CN.md)说明。在空项目中运行改过的命令。示例默认只读，写操作需要用户明确选择。

Before submitting, review `git diff --cached`. Keep local settings, tokens, snapshots and package outputs out of commits. Report sensitive issues [privately](SECURITY.md). The [code of conduct](CODE_OF_CONDUCT.md) applies to all contributions.

提交前用 `git diff --cached` 检查暂存区。请勿提交本地配置、令牌、快照或构建产物。安全问题走[私密反馈](SECURITY.md)，参与讨论时请遵守[行为准则](CODE_OF_CONDUCT.md)。
