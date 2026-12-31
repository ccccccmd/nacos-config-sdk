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
  const strip = $(".scenes");
  const toggle = $(".rotation");
  const ring = toggle.querySelector(".progress");
  const buttons = [...strip.querySelectorAll("[data-scene]")];
  const first = hero.querySelector(".photo");
  const photos = [first];
  const motion = matchMedia("(prefers-reduced-motion: reduce)");
  const delay = 5000;
  let playing = !motion.matches;
  let pausedByUser = false;
  let inView = !("IntersectionObserver" in window);
  let index = 0;
  let next = 1;
  let request = 0;
  let timer, warmup, progress, start;

  function photoAt(n) {
    if (!photos[n]) {
      const { scene, src, srcset } = buttons[n].dataset;
      const image = new Image();
      image.dataset.cover = scene;
      image.alt = "";
      image.sizes = first.sizes;
      image.srcset = srcset;
      image.src = src;
      photos[n] = image;
    }
    return photos[n];
  }

  function cancel() {
    clearTimeout(warmup);
    clearTimeout(timer);
    timer = null;
    progress?.cancel();
  }

  function schedule() {
    cancel();
    if (!playing || !inView || document.hidden || start || strip.querySelector("[data-scene]:focus-visible")) return;
    // Fetch only the next photo, after the current one has had time to paint.
    warmup = setTimeout(() => photoAt(next), delay / 2);
    timer = setTimeout(() => show(next, timer), delay);
    if (!motion.matches && ring.animate) {
      progress = ring.animate({ strokeDashoffset: [100, 0] }, { duration: delay, fill: "forwards" });
    }
  }

  function setPlaying(enabled) {
    playing = enabled;
    toggle.classList.toggle("paused", !playing);
    toggle.title = playing ? toggle.dataset.pause : toggle.dataset.play;
    toggle.setAttribute("aria-label", toggle.title);
    schedule();
  }

  async function show(position, tick = null) {
    if (tick === null) cancel();
    const id = ++request;
    const target = (position + buttons.length) % buttons.length;
    const image = photoAt(target);
    const ready = await image.decode().then(() => true, () => false);
    // A newer choice, a pause or a hidden tab can invalidate a pending decode.
    if (id !== request || (tick !== null && tick !== timer)) return;
    next = (target + 1) % buttons.length;
    if (!ready && target !== index) {
      // Keep the current cover and retry the failed image on the next lap.
      photos[target] = null;
    } else if (target !== index) {
      hero.querySelector(".fading")?.remove();
      const previous = photos[index];
      if (motion.matches) previous.remove();
      else previous.className = "fading";
      image.className = "photo";
      hero.prepend(image);
      index = target;
      buttons.forEach((button, n) => button.setAttribute("aria-pressed", String(n === index)));
    }
    schedule();
  }

  hero.addEventListener("animationend", event => {
    if (event.target.matches(".fading")) event.target.remove();
  });
  toggle.addEventListener("click", () => {
    pausedByUser = playing;
    setPlaying(!playing);
  });
  motion.addEventListener("change", () => setPlaying(!motion.matches && !pausedByUser));
  document.addEventListener("visibilitychange", schedule);
  if ("IntersectionObserver" in window) {
    new IntersectionObserver(([entry]) => {
      inView = entry.intersectionRatio >= .35;
      schedule();
    }, { threshold: .35 }).observe(hero);
  }
  strip.addEventListener("focusin", schedule);
  strip.addEventListener("focusout", () => queueMicrotask(schedule));
  buttons.forEach((button, n) => {
    button.addEventListener("click", () => show(n));
    button.addEventListener("keydown", event => {
      if (!["ArrowRight", "ArrowLeft"].includes(event.key) || event.altKey || event.metaKey || event.ctrlKey || event.shiftKey) return;
      event.preventDefault();
      const target = (n + (event.key === "ArrowRight" ? 1 : -1) + buttons.length) % buttons.length;
      buttons[target].focus({ preventScroll: true });
      show(target);
    });
  });
  hero.addEventListener("touchstart", e => {
    start = e.touches.length === 1 && !e.target.closest("button, a") ? e.touches[0] : null;
    schedule();
  }, { passive: true });
  hero.addEventListener("touchend", e => {
    if (!start) return;
    const dx = start.clientX - e.changedTouches[0].clientX;
    const dy = start.clientY - e.changedTouches[0].clientY;
    start = null;
    if (Math.abs(dx) > 65 && Math.abs(dx) > 2 * Math.abs(dy)) show(index + Math.sign(dx));
    else schedule();
  });
  hero.addEventListener("touchcancel", () => { start = null; schedule(); });
  setPlaying(playing);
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
