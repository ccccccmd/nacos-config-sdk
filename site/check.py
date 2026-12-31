"""Check the actual Pages artifact, including links resolved under the project prefix."""

import json
import re
from html.parser import HTMLParser
from urllib.parse import urljoin, urlsplit
from xml.etree import ElementTree as ET

from build import BASE, GITHUB, LANGS, OUTPUT, PAGES, REPO, SCENES, route


class Document(HTMLParser):
    def __init__(self, path):
        super().__init__()
        self.path = path
        self.ids = set()
        self.links = set()
        self.alternates = {}
        self.chapters = []
        self.scenes = []
        self.selected = []
        self.has_rotation = False
        self.meta = {}
        self.h1 = 0
        html = (OUTPUT / path / "index.html").read_text(encoding="utf-8")
        assert not re.search(r"\{\{.*?\||\$\{\w+\}", html), f"Unexpanded template in {path}"
        self.schema = json.loads(re.search(r'<script type="application/ld\+json">(.*?)</script>', html)[1])
        self.feed(html)
        self.close()

    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if "id" in attrs:
            assert attrs["id"] not in self.ids, f"Duplicate ID in {self.path}: {attrs['id']}"
            self.ids.add(attrs["id"])
        for key in ("href", "src", "data-src"):
            if attrs.get(key):
                self.links.add(attrs[key])
        for candidate in attrs.get("srcset", attrs.get("data-srcset", "")).split(","):
            if candidate.strip():
                self.links.add(candidate.split()[0])
        if "data-scene" in attrs:
            self.scenes.append(attrs["data-scene"])
            assert attrs["aria-label"] and attrs["data-src"] and attrs["data-srcset"], self.path
            if attrs["aria-pressed"] == "true":
                self.selected.append(attrs["data-scene"])
        if "rotation" in attrs.get("class", "").split():
            assert attrs["data-pause"] and attrs["data-play"], self.path
            self.has_rotation = True
        if tag == "html":
            self.lang = attrs["lang"]
        if tag == "h1":
            self.h1 += 1
        if tag == "h2":
            self.chapters.append(attrs["id"])
        if attrs.get("rel") == "canonical":
            self.canonical = attrs["href"]
        if attrs.get("rel") == "alternate":
            self.alternates[attrs["hreflang"]] = attrs["href"]
        if tag == "meta":
            self.meta[attrs.get("property", attrs.get("name"))] = attrs.get("content")

    def check(self, pages, lang, slug):
        address = BASE + self.path
        assert self.lang == lang and self.h1 == 1 and self.chapters, address
        assert self.canonical == address == self.meta["og:url"] == self.schema["url"], address
        assert self.meta["description"] and self.meta["og:title"], address
        assert self.alternates == {
            "en": BASE + route("en", slug), "x-default": BASE + route("en", slug),
            "zh-CN": BASE + route("zh-CN", slug),
        }, address
        assert self.chapters == pages[route("en", slug)].chapters, address
        if slug:
            assert all("#" + chapter in self.links for chapter in self.chapters), address
        else:
            assert self.has_rotation and self.scenes == list(SCENES), address
            assert self.selected == [PAGES[""][3]], address
        self.links.add(self.meta["og:image"])
        for href in self.links:
            url = urljoin(address, href)
            if url.startswith(GITHUB + "/blob/master/"):
                assert (REPO / url.removeprefix(GITHUB + "/blob/master/")).is_file(), href
            if not url.startswith(BASE):
                assert href.startswith(("https://", "http://localhost:")), (address, href)
                continue
            local = urlsplit(url.removeprefix(BASE))
            if local.path in pages:
                assert not local.fragment or local.fragment in pages[local.path].ids, (address, href)
            else:
                assert local.path.startswith("assets/") and (OUTPUT / local.path).is_file(), (address, href)


def main():
    pages = {route(lang, slug): Document(route(lang, slug)) for lang in LANGS for slug in PAGES}
    sitemap = ET.parse(OUTPUT / "sitemap.xml")
    assert {loc.text for loc in sitemap.findall(".//{*}loc")} == {BASE + path for path in pages}
    assert {file.relative_to(OUTPUT).as_posix() for file in OUTPUT.rglob("*.html")} == {
        path + "index.html" for path in pages
    }
    for lang in LANGS:
        for slug in PAGES:
            pages[route(lang, slug)].check(pages, lang, slug)
    print(f"Verified {len(pages)} pages, {sum(len(p.links) for p in pages.values())} link targets and the sitemap.")


if __name__ == "__main__":
    main()
