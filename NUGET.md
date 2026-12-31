# NuGet package · NuGet 包

[Install Nacos.Config.Lite](https://www.nuget.org/packages/Nacos.Config.Lite/) · [Package metadata · 包信息](src/NacosConfigSdk.csproj) · [Changelog · 更新记录](CHANGELOG.md)

## Inspect a local build · 检查本地构建

Use the .NET 10 SDK at the repository root. Choose a separate output directory for a local check. This command creates files on disk and does not publish them.

在仓库根目录使用 .NET 10 SDK。验证本地包时，请选择独立的输出目录。下面的命令只生成文件，不会发布。

```sh
dotnet pack src/NacosConfigSdk.csproj -c Release -o artifacts/local
```

Check the `.nupkg` as a ZIP archive. Check for `README.md`, `icon.png`, a `.nuspec` manifest and a DLL with XML documentation under each of the four target directories in `lib/`. The matching `.snupkg` contains debug symbols.

按 ZIP 格式查看 `.nupkg`，确认包含 `README.md`、`icon.png`、`.nuspec` 清单，以及 `lib/` 下四个目标框架各自的 DLL 和 XML 文档。对应的 `.snupkg` 包含调试符号。

The project packs the English README and [package icon](src/icon.png) into the archive. Export the [SVG source](assets/logo.svg) as a 128 × 128 PNG with transparent corners. Changes on GitHub do not update an existing [NuGet package README](https://learn.microsoft.com/en-us/nuget/nuget-org/package-readme-on-nuget-org).

项目将英文首页和[包图标](src/icon.png)打入归档。更新图标时，将 [SVG 源文件](assets/logo.svg) 导出为 128 × 128 的 PNG，保留四角的透明区域。修改 GitHub 上的文件不会改变已发布包的展示内容。

## Check the source revision · 核对源码版本

For a future release, build a clean checkout of the reviewed tag. Compare the tag, project version and manifest version. Compare `git rev-parse HEAD` with the manifest's `repository` commit. Test the exact archive in a fresh project and check both languages in the release notes. Keep published tags intact.

后续发版时，从审核过的标签检出干净的工作目录。核对标签、项目版本和包版本是否一致，再比对 `git rev-parse HEAD` 与包清单中 `repository` 的提交号。用新项目验证待发布的包，并检查中英文更新说明。保留已经公开的标签。

### 1.1.0

The [NuGet manifest](https://api.nuget.org/v3-flatcontainer/nacos.config.lite/1.1.0/nacos.config.lite.nuspec) records `89d8a53`. The [GitHub tag](https://github.com/ccccccmd/nacos-config-sdk/tree/v1.1.0) points to `de6829e`. A comparison of the two locally available commits found a single change in `.gitignore`. Their SDK sources match.

1.1.0 包清单记录的提交为 `89d8a53`，GitHub 标签指向 `de6829e`。比对本地保留的两个提交后，差异只有 `.gitignore` 中的一行，SDK 源码一致。
