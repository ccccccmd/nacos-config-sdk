# Website · 官网

[English](https://ccccccmd.github.io/nacos-config-sdk/) · [简体中文](https://ccccccmd.github.io/nacos-config-sdk/zh-CN/)

GitHub Pages serves seven pages in each language. The reload demo runs in the browser. It models an app that has already loaded a valid greeting. The page never connects to Nacos or sends the editor contents to a server.

官网在 GitHub Pages 上托管，中英文各七页。热更新演示从成功加载第一条问候语之后开始。演示只在浏览器中运行，不连接 Nacos，也不会上传编辑器里的内容。

## Preview · 本地预览

Run these commands at the repository root with Python 3.11 or later. The build uses the standard library.

在仓库根目录用 Python 3.11 或以上版本运行以下命令。构建只依赖标准库。

```sh
python site/build.py
python -B site/check.py
python -m http.server 8080 --bind 127.0.0.1 --directory artifacts/site
```

Open [English](http://127.0.0.1:8080/) or [中文](http://127.0.0.1:8080/zh-CN/). Change the greeting and apply the edit. Try invalid JSON and deletion. Both should preserve the new greeting. Test the menu on a narrow screen, copy a sample and switch languages from an article section.

打开上面的本地链接，修改问候语并应用修改。分别试一次错误 JSON 和删除配置，应用应保留刚才的问候语。再用窄屏检查菜单，复制示例代码，并在文章中切换语言，确认仍停留在同一节。

## Check the slideshow · 检查首屏轮播

The cover cycles through the coast, forest and glacier every five seconds. Use the round button to pause or resume. Select a thumbnail, use the arrow keys on a thumbnail or swipe the cover to choose a photo. The timer stops while the tab is hidden or the cover is out of view. With reduced motion on, the slideshow starts paused.

首页每五秒换一张背景图，按海岸、山林、雪山的顺序循环。点击圆形按钮可以暂停或继续。也可以点击缩略图、在缩略图上用左右键切换，或在背景上横向滑动。切到后台或滚出首屏后，计时器会暂停。系统启用“减少动态效果”时，轮播默认暂停。

Both READMEs link to the site through a [shared banner](../assets/readme.jpg). Keep the English image URL absolute so the package README can load it. The banner uses the coast photo, the slider icon and the project name. The description and links are separate so they stay readable on small screens.

中英文 README 共用一张[横幅](../assets/readme.jpg)，点击后打开对应语言的官网。英文版使用绝对地址，方便 NuGet 展示。横幅保留海岸图、滑杆图标和项目名。简介和链接放在图片下方，方便手机阅读。

Full homepage screenshots · 官网首屏截图 [English](../assets/website-en.jpg) · [简体中文](../assets/website-zh-CN.jpg)

## Edit the site · 修改页面

- [build.py](../site/build.py) defines the page titles, descriptions and language paths. [main.html](../site/main.html) contains the shared navigation and footer.
- [home.html](../site/home.html) and the [articles](../site/pages/) keep each English and Chinese passage together in `{{English|中文}}`. Use the same section ID in both languages.
- The build reads examples from both READMEs, [BUILD.md](../BUILD.md) and [the configuration guide](configuration.md). It reads the options and [benchmark results](../benchmarks/README.md) from their tables. Keep the two README examples identical.
- The NuGet link uses the latest stable heading in [CHANGELOG.md](../CHANGELOG.md). Add a release to the [website history](../site/pages/changelog.html) when that package becomes public.

页面标题、摘要和语言路径在 `site/build.py` 里。导航和页脚共用 `site/main.html`。首页和文章把两种语言写在同一行，格式为 `{{English|中文}}`，共用同一个章节 ID。

构建脚本读取两份 README、构建指南和配置参考中的代码块，并从仓库表格读取配置选项和基准数据。两份 README 的示例需要保持一致。NuGet 链接取自更新记录中最新的正式版本标题。新包公开后，再同步更新官网的版本记录。

## Deployment · 部署

[Pages](../.github/workflows/pages.yml) builds the site after a push to `master` changes the website or its inputs. Maintainers can also run the workflow on `master` from GitHub Actions. It checks the links, anchors, language pairs, search metadata and sitemap before uploading `artifacts/site`. This workflow has no package publishing step.

官网或其依赖的文档推送到 `master` 后，Pages 工作流会构建网站。维护者也可以在 GitHub Actions 中选择 `master` 手动运行。工作流检查链接、锚点、语言对应关系、搜索元数据和站点地图，只上传 `artifacts/site`，不会发布 NuGet 包。
