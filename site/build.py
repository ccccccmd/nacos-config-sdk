"""Build both languages with the Python standard library. Run from any directory."""

import json
import re
import shutil
from html import escape
from pathlib import Path
from string import Template
from xml.etree import ElementTree as ET

SITE = Path(__file__).resolve().parent
REPO = SITE.parent
OUTPUT = REPO / "artifacts/site"
BASE = "https://ccccccmd.github.io/nacos-config-sdk/"
GITHUB = "https://github.com/ccccccmd/nacos-config-sdk"
NUGET = "https://www.nuget.org/packages/Nacos.Config.Lite/"
LANGS = {"en": "", "zh-CN": "zh-CN/"}
SCENES = {
    "coast": ("Coast", "海岸"),
    "forest": ("Forest", "山林"),
    "glacier": ("Glacier", "雪山"),
}
# Navigation label, page title, search description, cover.
PAGES = {
    "": (
        ("Home", "首页"),
        ("Nacos.Config.Lite · Nacos configuration for .NET", "Nacos.Config.Lite · .NET 的 Nacos 配置客户端"),
        ("Read and watch Nacos configuration over HTTP in .NET. Try JSON hot reload in your browser, then run the ASP.NET Core example with Nacos 2.3.2.",
         "在 .NET 中通过 HTTP 读取和监听 Nacos 配置。在浏览器里试用 JSON 热更新，再用 Nacos 2.3.2 运行 ASP.NET Core 示例。"),
        "coast",
    ),
    "quick-start": (
        ("Quick start", "快速开始"),
        ("Read JSON in ASP.NET Core", "在 ASP.NET Core 里读取 JSON"),
        ("Run a local Nacos 2.3.2 server, install the NuGet package and change a greeting while your .NET app is running.",
         "在本机启动 Nacos 2.3.2，安装 NuGet 包，再改一次问候语。应用运行时就能读到新值。"),
        "forest",
    ),
    "configuration": (
        ("Configuration", "配置参考"),
        ("Client configuration", "客户端配置"),
        ("Set the server address, namespace, credentials and timeouts. Check when the client reads a local file instead of contacting Nacos.",
         "设置服务地址、命名空间、认证方式和超时时间，了解客户端何时读取应急文件或快照。"),
        "glacier",
    ),
    "api": (
        ("API", "API"),
        ("Client API", "客户端 API"),
        ("Read raw text, watch one entry or publish a change with INacosConfigService. Bind JSON to .NET options that follow updates.",
         "用 INacosConfigService 读取原文、订阅变更、发布和删除配置。用 IOptionsMonitor 读取更新后的值。"),
        "coast",
    ),
    "compatibility": (
        ("Compatibility", "兼容性"),
        ("Compatibility and benchmarks", "兼容性与性能基准"),
        ("Check the .NET targets, the Nacos version covered by integration tests and the measured time for batches of concurrent reads.",
         "查看目标框架、集成测试覆盖的 Nacos 版本，以及并发读取一批配置所用的时间。"),
        "glacier",
    ),
    "faq": (
        ("FAQ", "常见问题"),
        ("Frequently asked questions", "常见问题"),
        ("Find out why a setting is missing, why an old value stays in memory and how to stop a subscription.",
         "排查首次读取为空、更新后仍读到旧值等问题，了解如何停止订阅。"),
        "forest",
    ),
    "changelog": (
        ("Changelog", "更新记录"),
        ("Release notes", "更新记录"),
        ("See which version added JSON hot reload and how the configuration provider works with the original HTTP client.",
         "查看各版 SDK 的改动，了解从哪个版本开始可以在 ASP.NET Core 中使用 JSON 热更新。"),
        "coast",
    ),
}


def read(path):
    return path.read_text(encoding="utf-8")


def blocks(file):
    return re.findall(r"^```\w+\n(.*?)\n```", read(REPO / file), re.M | re.S)


def examples():
    # The website uses the same code as the tested README example.
    main = blocks("README.md")
    if main != blocks("README.zh-CN.md"):
        raise ValueError("The two README files have different examples")
    config = blocks("docs/configuration.md")

    def containing(snippets, marker):
        matches = [code for code in snippets if marker in code]
        if len(matches) != 1:
            raise ValueError(f"Expected one example containing {marker!r}")
        return matches[0]

    # The README also offers a one-line install for existing projects.
    install = containing(main, "dotnet new web -n NacosDemo")
    add_package = "dotnet add package Nacos.Config.Lite"
    if add_package not in main or install.splitlines()[-1] != add_package:
        raise ValueError("The README install commands must match")

    return {
        "docker": ("Docker", containing(blocks("BUILD.md"), "docker run")),
        "greeting": ("greeting.json", containing(main, "Hello from Nacos")),
        "install": ("CLI", install),
        "program": ("Program.cs", containing(main, "AddNacosConfiguration(")),
        "run": ("CLI", containing(main, "--urls")),
        "client": ("Program.cs", containing(main, "client.Subscribe(")),
        "console": ("CLI", containing(main, "-- watch")),
        "auth": ("Program.cs", containing(config, "options.UserName")),
        "bind": ("Program.cs", containing(config, "Configure<GreetingOptions>")),
        "options": ("GreetingOptions.cs", containing(config, "class GreetingOptions")),
        "benchmark": ("CLI", containing(blocks("benchmarks/README.md"), "dotnet run")),
    }


def highlight(source):
    tokens = r'"[^"\n]*"|\b(?:using|new|var|await|public|sealed|class|string|true|false|null|get|set|return|if|throw|async|static|try|finally)\b'
    def mark(match):
        token = match[0]
        kind = "str" if token.startswith('"') else "kw"
        return f'<span class="{kind}">{token}</span>'
    return re.sub(tokens, mark, escape(source, quote=False))


def table_rows(file):
    rows = [line.strip("|").split("|") for line in read(REPO / file).splitlines() if line.startswith("|")]
    if len(rows) < 3:
        raise ValueError(f"Expected a data table in {file}")
    for row in rows[2:]:
        if not row[0].strip().startswith("`") and not row[0].strip().isdigit():
            break
        yield [cell.strip() for cell in row]


def inline(text):
    return re.sub(r"`([^`]+)`", r"<code>\1</code>", escape(text))


def option_rows(i):
    for name, default, desc in table_rows("docs/configuration.md"):
        default = default.split(" · ")[i] if " · " in default else default
        desc = re.split(r" (?=[\u4e00-\u9fff])", desc, maxsplit=1)[i]
        yield f"<tr><th scope=\"row\">{inline(name)}</th><td>{inline(default)}</td><td>{inline(desc)}</td></tr>"


def render(file, i, **values):
    # Each short {{English|中文}} pair shares one piece of markup and one link.
    source = read(SITE / file)
    local = re.sub(r"\{\{(.+?)\|(.+?)\}\}", lambda m: m[i + 1], source)
    return Template(local).substitute(values)


def route(lang, slug):
    return LANGS[lang] + (f"{slug}/" if slug else "")


def page(lang, slug, snippets):
    zh = lang == "zh-CN"
    i = int(zh)
    other = "en" if zh else "zh-CN"
    path = route(lang, slug)
    root = "../" * path.count("/") or "./"
    home = "../" if slug else "./"
    label, heading, desc, scene = PAGES[slug]
    title = heading[i] + (" · Nacos.Config.Lite" if slug else "")
    canonical = BASE + path
    version = re.search(r"^## \[([0-9.]+)\]", read(REPO / "CHANGELOG.md"), re.M)[1]
    common = dict(
        root=root, home=home, en=BASE + route("en", slug), zh=BASE + route("zh-CN", slug),
        github=GITHUB, blob=GITHUB + "/blob/master/", nuget=NUGET, version=version,
        lang=lang, other=other, switch=root + route(other, slug), canonical=canonical,
        title=escape(title), heading=escape(heading[i]), description=escape(desc[i]), scene=scene,
        readme="README.zh-CN.md" if zh else "README.md",
    )
    nav, links = [], []
    for key, (name, _, _, _) in PAGES.items():
        if key:
            current = ' aria-current="page"' if key == slug else ""
            link = f'<a href="{home}{key}/"{current}>{name[i]}</a>'
            links.append(link)
            if key != "changelog":
                nav.append(link)

    if slug:
        copy = "复制代码" if zh else "Copy code"
        samples = {
            key: f'<div class="sample"><div class="file">{name}<button class="copy" type="button" aria-label="{copy}">'
                 f'<svg aria-hidden="true"><use href="#copy"/></svg></button></div>'
                 f'<pre tabindex="0"><code>{highlight(code)}</code></pre></div>'
            for key, (name, code) in snippets.items()
        }
        times = "".join("<tr>" + "".join(f"<td>{x}</td>" for x in row) + "</tr>"
                        for row in table_rows("benchmarks/README.md"))
        body = render(f"pages/{slug}.html", i, **common, **samples,
                      option_rows="".join(option_rows(i)), times=times)
        chapters = re.findall(r'<h2 id="([\w-]+)">(.*?)</h2>', body)
        toc = "".join(f'<a href="#{key}">{name}</a>' for key, name in chapters)
        content = render("article.html", i, **common, body=body, toc=toc, label=label[i])
    else:
        choices = "".join(
            f'<button type="button" data-scene="{key}" aria-label="{name[i]}" '
            f'data-src="{root}assets/{key}.webp" '
            f'data-srcset="{root}assets/{key}-960.webp 960w, {root}assets/{key}.webp 1774w" '
            f'aria-pressed="{str(key == scene).lower()}"><img src="{root}assets/{key}-216.webp" '
            f'width="108" height="54" alt=""></button>' for key, name in SCENES.items())
        content = render("home.html", i, **common, choices=choices)
    schema = {
        "@context": "https://schema.org", "@type": "TechArticle" if slug else "SoftwareSourceCode",
        "name": title, "description": desc[i], "url": canonical, "inLanguage": lang,
    }
    if not slug:
        schema.update(name="Nacos.Config.Lite", programmingLanguage="C#", codeRepository=GITHUB,
                      license=GITHUB + "/blob/master/LICENSE", version=version)
    return render("main.html", i, **common, nav="\n".join(nav), links="\n".join(links),
                  content=content, schema=json.dumps(schema, ensure_ascii=False),
                  share=BASE + "assets/share.jpg", locale=lang.replace("-", "_") if zh else "en_US")


def main():
    snippets = examples()
    assets = OUTPUT / "assets"
    assets.mkdir(exist_ok=True, parents=True)
    for source in (SITE / "assets").iterdir():
        if source.suffix in {".css", ".js", ".webp", ".jpg"}:
            shutil.copyfile(source, assets / source.name)
    shutil.copyfile(REPO / "assets/logo.svg", assets / "logo.svg")
    sitemap = ET.Element("urlset", xmlns="http://www.sitemaps.org/schemas/sitemap/0.9")
    for lang in LANGS:
        for slug in PAGES:
            path = route(lang, slug)
            folder = OUTPUT / path
            folder.mkdir(exist_ok=True, parents=True)
            (folder / "index.html").write_text(page(lang, slug, snippets), encoding="utf-8")
            ET.SubElement(ET.SubElement(sitemap, "url"), "loc").text = BASE + path
    ET.indent(sitemap)
    ET.ElementTree(sitemap).write(OUTPUT / "sitemap.xml", encoding="utf-8", xml_declaration=True)
    (OUTPUT / ".nojekyll").touch()
    print(f"Built {len(sitemap)} pages in {OUTPUT}")


if __name__ == "__main__":
    main()
