import { useLanguage, Failure } from "./Language";
import { useRef, useState } from "react";
import { api, mmssd, type Comment, type Version } from "./lib";
import { usePlayer } from "./hooks";
import { PlayButton, Scrub, type Mark } from "./Player";
import { Box, Top } from "./Chrome";
import { Ink, frameWithStrokes, type Stroke } from "./Ink";

// One version: the video, a box under it for timed comments (with a drawing on the
// frame), and the prompt that made the version above its comments.
export function CommentMode({
  project,
  V,
  comments,
  refresh,
}: {
  project: string;
  V: Version;
  comments: Comment[];
  refresh: () => Promise<void>;
}) {
  const { tr, message } = useLanguage();
  const ver = V.id;
  const video = useRef<HTMLVideoElement>(null);
  const [dur, setDur] = useState(V.dur);
  const { t, paused, seek, toggle } = usePlayer(video, dur);

  const [text, setText] = useState("");
  const [drawing, setDrawing] = useState(false);
  const [strokes, setStrokes] = useState<Stroke[]>([]);
  const [selected, setSelected] = useState<string>();
  const [showDone, setShowDone] = useState(false);
  const [error, setError] = useState("");

  const mine = comments.filter((c) => c.version === ver).toSorted((a, b) => a.at - b.at);
  const open = mine.filter((c) => !c.done_in);
  const shown = showDone ? mine : open;
  const sel = mine.find((c) => c.id === selected);

  const marks: Mark[] = [
    ...V.changes.map((c, i): Mark => ({ at: c.from, kind: "chg", key: `s${i}` })),
    ...V.cuts.map((c, i): Mark => ({ at: c.at, kind: "cut", key: `c${i}` })),
    ...open.map((c): Mark => ({ at: c.at, kind: "comment", key: c.id })),
  ];

  const startDrawing = () => {
    video.current?.pause();
    setDrawing(true);
    setSelected(undefined);
  };

  const send = async (e: React.FormEvent) => {
    e.preventDefault();
    const v = video.current;
    if (!v || !text.trim()) return;
    const at = v.currentTime;
    const form = new FormData();
    form.set("version", ver);
    form.set("at", String(Math.round(at * 10) / 10));
    form.set("text", text.trim());
    try {
      if (strokes.length > 0) form.set("drawing", await frameWithStrokes(v, strokes), "drawing.png");
      const c = await api<Comment>("/api/comments", { method: "POST", body: form });
      setText("");
      setStrokes([]);
      setDrawing(false);
      setError("");
      await refresh();
      setSelected(c.id);
    } catch (err) {
      setError((err as Error).message);
    }
  };
  const act = async (id: string, action: "done" | "reopen" | "delete") => {
    try {
      await api(`/api/comments/${id}/${action}`, { method: "POST" });
      await refresh();
    } catch (err) {
      setError((err as Error).message);
    }
  };
  const pick = (c: Comment) => {
    video.current?.pause();
    seek(c.at);
    setSelected(c.id);
    setDrawing(false);
  };

  // A comment's drawing shows over the video while paused on its moment.
  const overlay =
    sel?.drawing && paused && Math.abs(t - sel.at) < 0.15 ? { src: `/comments/${sel.drawing}`, id: sel.id } : undefined;

  return (
    <>
      <Top crumbs={[project, ver]} back={{ href: "#", label: tr("All versions", "全部版本") }}>
        <span className="muted small">
          {tr('Then tell your agent "fix my comments"', "接着告诉 AI「请按我的评论修改」")}
        </span>
      </Top>
      <div className="cm">
        <div className="stage">
          <div className="big" style={{ aspectRatio: V.ar }}>
            {/* oxlint-disable-next-line jsx-a11y/media-has-caption -- user renders have no caption track */}
            <video
              ref={video}
              src={`/video/${ver}`}
              playsInline
              preload="auto"
              onLoadedMetadata={(e) => setDur(e.currentTarget.duration)}
              onClick={() => !drawing && toggle()}
            />
            {overlay && (
              <img
                className="drawn"
                src={overlay.src}
                alt={tr(`Drawing for ${overlay.id}`, `${overlay.id} 的画面标注`)}
              />
            )}
            <Ink on={drawing} strokes={strokes} onStroke={(st) => setStrokes((s) => [...s, st])} />
          </div>

          <form className="composer" onSubmit={send}>
            <button
              type="button"
              className={`tool${drawing ? " on" : ""}`}
              onClick={() => (drawing ? setDrawing(false) : startDrawing())}
              title={tr("Draw on the frame", "在画面上标注")}
              aria-label={tr("Draw on the frame", "在画面上标注")}
              aria-pressed={drawing}
            >
              <svg viewBox="0 0 24 24" aria-hidden="true">
                <path d="M4 20l4-1 11-11-3-3L5 16z" />
              </svg>
            </button>
            <input
              value={text}
              onChange={(e) => setText(e.target.value)}
              placeholder={tr(`Comment at ${mmssd(t)}`, `在 ${mmssd(t)} 添加评论`)}
              aria-label={tr("Comment at the current time", "在当前时间添加评论")}
            />
            {strokes.length > 0 && (
              <button type="button" className="tag" onClick={() => setStrokes([])}>
                {tr("Remove drawing ×", "移除标注 ×")}
              </button>
            )}
            <button className="send" disabled={!text.trim()} aria-label={tr("Add comment", "添加评论")}>
              →
            </button>
          </form>
          {error && <Failure detail={error} />}

          <div className="scrub">
            <PlayButton paused={paused} onClick={toggle} />
            <button
              className="btn skip mono"
              onClick={() => seek(t - 5)}
              aria-label={tr("Back 5 seconds", "后退 5 秒")}
            >
              {tr("−5s", "−5秒")}
            </button>
            <span className="mono time">
              {mmssd(t)} <span className="muted">/ {mmssd(dur || 0)}</span>
            </span>
            {dur > 0 && <Scrub t={t} dur={dur} marks={marks} onSeek={seek} />}
          </div>
        </div>

        <aside className="side">
          <Box title={tr(`Prompt${V.prompts.length > 1 ? "s" : ""} that made ${ver}`, `生成 ${ver} 的提示词`)}>
            <div className="box-body">
              {(V.prompts.length > 0 ? V.prompts : [V.prompt]).map((p, i) => (
                <p key={i} className="first-prompt">
                  {V.prompts.length > 0 ? p : message(p)}
                </p>
              ))}
            </div>
          </Box>
          <Box
            title={
              <>
                {tr("Comments", "评论")}
                {open.length > 0 ? <span className="count">{open.length}</span> : null}
              </>
            }
            action={
              mine.length > open.length && (
                <button className="btn text" onClick={() => setShowDone(!showDone)}>
                  {showDone
                    ? tr("Hide done", "隐藏已处理")
                    : tr(`Show ${mine.length - open.length} done`, `显示已处理的 ${mine.length - open.length} 条`)}
                </button>
              )
            }
          >
            {shown.length > 0 ? (
              <ul className="c-list">
                {shown.map((c) => (
                  <li key={c.id} className={`c${c.id === selected ? " on" : ""}${c.done_in ? " done" : ""}`}>
                    <button
                      type="button"
                      className="c-pick"
                      onClick={() => pick(c)}
                      aria-label={tr(`Go to ${c.id} at ${mmssd(c.at)}`, `跳到 ${mmssd(c.at)} 的评论 ${c.id}`)}
                    />
                    <div className="c-who">
                      <b>{c.id}</b>
                      <span className="stamp">{mmssd(c.at)}</span>
                    </div>
                    <p className="c-text">{c.text}</p>
                    {c.drawing && (
                      <img
                        className="thumb"
                        src={`/comments/${c.drawing}`}
                        alt={tr("Drawing on the frame", "画面标注")}
                      />
                    )}
                    <div className="acts">
                      {c.done_in ? (
                        <>
                          <span className="muted">
                            {c.done_in === "you"
                              ? tr("Done by you", "你已处理")
                              : tr(`Done in ${c.done_in}`, `已在 ${c.done_in} 处理`)}
                          </span>
                          <button className="btn text" onClick={() => act(c.id, "reopen")}>
                            {tr("Reopen", "重新打开")}
                          </button>
                        </>
                      ) : (
                        <button className="btn text" onClick={() => act(c.id, "done")}>
                          {tr("Done", "标为已处理")}
                        </button>
                      )}
                      <button
                        className="btn text"
                        onClick={() => act(c.id, "delete")}
                        aria-label={tr(`Delete ${c.id}`, `删除评论 ${c.id}`)}
                      >
                        {tr("Delete", "删除")}
                      </button>
                    </div>
                  </li>
                ))}
              </ul>
            ) : (
              <div className="box-body">
                <p className="c-empty muted">
                  {tr(
                    "Pause where you want something different and write what you want. Draw on the frame to show where.",
                    "在需要修改的位置暂停，写下修改意见。也可以直接在画面上标注。",
                  )}
                </p>
              </div>
            )}
          </Box>
          {mine.some((c) => c.done_in) && (
            <p className="muted">
              {tr("Done comments are cleared on the next save.", "下次保存时会清除已处理的评论。")}
            </p>
          )}
        </aside>
      </div>
    </>
  );
}
