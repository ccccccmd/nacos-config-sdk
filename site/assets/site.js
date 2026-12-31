"use strict";

const $ = selector => document.querySelector(selector);
const zh = document.documentElement.lang === "zh-CN";
const menu = $(".menu");
const nav = $(".nav");
const language = $(".lang");
const translatedPage = language.href;

function keepSection() {
  language.href = translatedPage + location.hash;
}
keepSection();
window.addEventListener("hashchange", keepSection);

function setMenu(open) {
  nav.classList.toggle("open", open);
  menu.setAttribute("aria-expanded", String(open));
}
menu.addEventListener("click", () => {
  const opening = !nav.classList.contains("open");
  setMenu(opening);
  if (opening) $("#navigation a").focus({ preventScroll: true });
});
document.addEventListener("click", event => {
  if (!menu.contains(event.target)) setMenu(false);
});
document.addEventListener("keydown", event => {
  if (event.key === "Escape" && nav.classList.contains("open")) {
    setMenu(false);
    menu.focus();
  }
});
nav.addEventListener("focusout", event => {
  if (!nav.contains(event.relatedTarget)) setMenu(false);
});

const notice = $("#notice");
let timer;
async function copyCode(button) {
  const code = button.querySelector("code") || button.closest(".sample").querySelector("code");
  const icon = button.querySelector("use");
  try {
    await navigator.clipboard.writeText(code.textContent);
    notice.textContent = zh ? "已复制" : "Copied";
    icon.setAttribute("href", "#check");
    setTimeout(() => icon.setAttribute("href", "#copy"), 1800);
  } catch {
    const range = document.createRange();
    range.selectNodeContents(code);
    const selection = window.getSelection();
    selection.removeAllRanges();
    selection.addRange(range);
    notice.textContent = zh ? "已选中，请手动复制" : "Text selected. Copy it manually.";
  }
  clearTimeout(timer);
  timer = setTimeout(() => { notice.textContent = ""; }, 2300);
}
document.querySelectorAll(".copy").forEach(button => {
  button.addEventListener("click", () => copyCode(button));
});

function setupScenes() {
  const hero = $(".hero");
  const buttons = [...document.querySelectorAll("[data-scene]")];
  let index = 0;
  let request = 0;
  async function show(next, focus = false) {
    const target = (next + buttons.length) % buttons.length;
    const id = ++request;
    if (focus) buttons[target].focus();
    const image = new Image();
    image.alt = "";
    image.sizes = hero.querySelector(".photo").sizes;
    const full = buttons[target].querySelector("img").src.replace("-216.webp", ".webp");
    image.srcset = `${full.replace(".webp", "-960.webp")} 960w, ${full} 1774w`;
    image.src = full;
    try { await image.decode(); } catch { return; }
    if (id !== request) return;
    const previous = hero.querySelector(".photo");
    image.className = "photo";
    hero.prepend(image);
    previous.className = "fading";
    setTimeout(() => previous.remove(), 550);
    index = target;
    buttons.forEach((button, n) => button.setAttribute("aria-pressed", String(n === index)));
  }
  buttons.forEach((button, n) => {
    button.addEventListener("click", () => show(n));
    button.addEventListener("keydown", event => {
      if (event.key === "ArrowRight" || event.key === "ArrowLeft") {
        event.preventDefault();
        show(n + (event.key === "ArrowRight" ? 1 : -1), true);
      }
    });
  });
  let start;
  hero.addEventListener("touchstart", e => {
    start = e.touches.length === 1 ? e.touches[0] : null;
  }, { passive: true });
  hero.addEventListener("touchend", e => {
    if (!start) return;
    const dx = start.clientX - e.changedTouches[0].clientX;
    const dy = start.clientY - e.changedTouches[0].clientY;
    if (Math.abs(dx) > 65 && Math.abs(dx) > 2 * Math.abs(dy)) show(index + Math.sign(dx));
    start = null;
  });
}

function setupDemo() {
  // This example models an already-loaded provider and one string key.
  const editor = $("#editor");
  const response = $("#response");
  const reason = $("#reason");
  const initial = response.textContent;
  const initialReason = reason.textContent;
  function report(text) {
    reason.textContent = text;
    if (!matchMedia("(prefers-reduced-motion: reduce)").matches && response.animate) {
      response.animate([{ opacity: .45 }, { opacity: 1 }], 340);
    }
  }
  function apply() {
    let data;
    try {
      data = JSON.parse(editor.value);
    } catch {
      report(zh ? "JSON 解析失败，应用保留了上一次的值。" : "JSON parsing failed. The app kept its previous value.");
      return;
    }
    const message = data?.Demo?.Message;
    if (typeof message !== "string" || !message.trim()) {
      report(zh ? "这个示例需要在 Demo.Message 里填一句问候语。" : "Enter a greeting in Demo.Message to run this example.");
      return;
    }
    response.textContent = message;
    report(zh ? "应用已重新加载配置，本次请求读到了新值。" : "The app reloaded the JSON. This request reads the updated greeting.");
  }
  $("#apply").addEventListener("click", apply);
  $("#invalid").addEventListener("click", () => {
    editor.value = editor.defaultValue.trimEnd().slice(0, -1);
    apply();
  });
  $("#remove").addEventListener("click", () => {
    editor.value = "";
    report(zh ? "删除配置不会触发回调，应用仍然读到上一次的值。" : "Deletion sends no callback. The app still reads the previous value.");
  });
  $("#reset").addEventListener("click", () => {
    editor.value = editor.defaultValue;
    response.textContent = initial;
    report(initialReason);
  });
}
if ($(".hero")) {
  setupScenes();
  setupDemo();
} else if ("IntersectionObserver" in window) {
  const observer = new IntersectionObserver(entries => {
    for (const entry of entries) {
      if (!entry.isIntersecting) continue;
      document.querySelectorAll(".contents a").forEach(link => {
        link.classList.toggle("active", link.hash === "#" + entry.target.id);
      });
    }
  }, { rootMargin: "0px 0px -55% 0px" });
  document.querySelectorAll("article h2").forEach(el => observer.observe(el));
}
