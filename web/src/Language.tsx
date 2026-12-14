import { createContext, useContext, useMemo, useState, useEffect, type ReactNode } from "react";

type Language = "en" | "zh";
const key = "v2.language";
const Context = createContext<{ language: Language; change: (value: Language) => void } | null>(null);

function initialLanguage(): Language {
  const requested = new URL(location.href).searchParams.get("lang");
  if (requested === "zh" || requested === "en") return requested;
  try {
    return localStorage.getItem(key) === "zh" ? "zh" : "en";
  } catch {
    return "en";
  }
}

export function LanguageProvider({ children }: { children: ReactNode }) {
  const [language, setLanguage] = useState(initialLanguage);
  useEffect(() => {
    document.documentElement.lang = language === "zh" ? "zh-CN" : "en";
    document.title = language === "zh" ? "v2.video · 视频版本" : "v2.video · Video versions";
    try {
      localStorage.setItem(key, language);
    } catch {
      /* Storage may be disabled. */
    }
  }, [language]);
  const settings = useMemo(
    () => ({
      language,
      change(value: Language) {
        const url = new URL(location.href);
        url.searchParams.set("lang", value);
        history.replaceState(history.state, "", url);
        setLanguage(value);
      },
    }),
    [language],
  );
  return <Context.Provider value={settings}>{children}</Context.Provider>;
}

export function useLanguage() {
  const context = useContext(Context);
  if (!context) throw new Error("Missing language provider");
  const zh = context.language === "zh";
  const tr = (english: string, chinese: string) => (zh ? chinese : english);
  const when = (iso: string) =>
    new Date(iso).toLocaleString(tr("en-US", "zh-CN"), {
      month: "short",
      day: "numeric",
      hour: "2-digit",
      minute: "2-digit",
    });
  const secs = (n: number) => n.toFixed(1).replace(/\.0$/u, "") + tr(" s", " 秒");
  const message = (raw: string) =>
    zh ? raw.replace(/^restore (v\d+)$/u, "恢复到 $1").replace(/^restored (v\d+) exactly$/u, "已完整恢复到 $1") : raw;
  return { ...context, tr, when, secs, message };
}

export function LanguageSwitch() {
  const { language, change, tr } = useLanguage();
  return (
    <button
      type="button"
      className="btn language"
      lang={tr("zh-CN", "en")}
      title={tr("Switch to Chinese", "切换为英文")}
      onClick={() => change(language === "zh" ? "en" : "zh")}
    >
      {tr("中文", "English")}
    </button>
  );
}

export function Failure({ detail }: { detail: string }) {
  const { tr, language } = useLanguage();
  const errors: Record<string, string> = {
    "Failed to fetch": "无法连接本地预览服务，请重新打开预览。",
    "This browser can't draw on a canvas": "此浏览器不支持画面标注。",
    "Couldn't read the frame": "无法读取当前画面。",
    "a comment needs a version, a time and some text": "请先选择版本和时间，再输入评论。",
    "404 page not found": "找不到这条记录，请刷新页面。",
  };
  return (
    <div className="err" role="alert">
      {tr(detail, errors[detail.trim()] ?? "操作失败，请检查本地预览服务。")}
      {language === "zh" && !errors[detail.trim()] && (
        <details>
          <summary>技术详情</summary>
          {detail}
        </details>
      )}
    </div>
  );
}
