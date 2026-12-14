# v2.video for Windows

**Unofficial Windows x64 community port · Preview 2**　[English guide](windows/README.md) · [中文使用指南](windows/README.md#中文使用指南) · [MIT](LICENSE)

Save, compare and restore video projects on Windows. The launcher and local review page support English and Simplified Chinese. Use your editor or coding agent to make the cuts.

This is an unofficial Windows port of [agentnativeinc/v2](https://github.com/agentnativeinc/v2), based on [84d51af](https://github.com/agentnativeinc/v2/commit/84d51af9047a6159c18c8f69d4e571481847bd8f). Credit goes to Agent Native Inc., Shreyansh Gupta and the [upstream contributors](https://github.com/agentnativeinc/v2/graphs/contributors). Copyright © 2026 Agent Native Inc. Original MIT license retained. The Windows community build is independently maintained and unsigned.

[Download Windows x64 / 下载预览版](https://github.com/AlannnnG/v2-windows/releases/tag/v0.1.0-preview.2) · [Known limitations / 已知限制](#limitations)

## Why I made this port

Hi, I’m Alan. I’m a university student and I’m new to GitHub. After recording a video, I wanted some help from AI with the edit. That’s when I found [v2.video](https://v2.video). I could compare different cuts and go back to an earlier version. With a coding agent connected to my project, I could ask for changes just by chatting. That was exactly what I needed.

At the time, I couldn’t find a native Windows version, so I tried porting v2 to my own PC. I’m sharing it now in the hope that it helps others too.

**This Windows port is free to download, use, modify and share under the MIT license.** Optional third-party services may charge their own fees.

## 关于我和这个移植版

大家好，我是 Alan。我是一名大学生，也是 GitHub 的新用户。我在录制了一段视频之后，想让 AI 帮我剪辑，于是发现了 [v2.video](https://v2.video)。它能对比多个剪辑版本，也能恢复到之前的版本，这正是我需要的功能。配合能访问项目的 AI 编程助手，我只需要和它对话，就能告诉它怎么改。

当时我没找到适用于 Windows 的原生版本，于是就尝试将 v2 移植到了自己的电脑上。现在我把它分享出来，希望能对其他人有所帮助。

**该 Windows 移植版采用 MIT 许可证，您可以免费下载、使用、修改和分享。** 可选的第三方服务可能另行收费。

## Special thanks

Thank you to [Riley Brown](https://x.com/rileybrown) for showing how he saves and compares edits in the [original v2.video announcement](https://x.com/rileybrown/status/2126431351914233943). That post inspired me to try this Windows port.

Thank you to [@shreyg258](https://x.com/shreyg258) for building v2 with Riley, to Shreyansh Gupta for the [upstream commits](https://github.com/agentnativeinc/v2/commits/84d51af9047a6159c18c8f69d4e571481847bd8f/), and to Agent Native Inc. and all the [contributors](https://github.com/agentnativeinc/v2/graphs/contributors) for making [v2](https://github.com/agentnativeinc/v2) open source.

## 特别致谢

感谢 [Riley Brown](https://x.com/rileybrown) 在 [v2.video 发布原帖](https://x.com/rileybrown/status/2126431351914233943) 中演示如何保存和对比不同剪辑版本。这篇分享让我萌生了移植 Windows 版的想法。

感谢与 Riley 共同开发 v2 的 [@shreyg258](https://x.com/shreyg258)、上游代码提交者 Shreyansh Gupta，以及 Agent Native Inc. 和所有贡献者。感谢你们开源 [v2 原项目](https://github.com/agentnativeinc/v2)，让这次移植成为可能。

Copyright © 2026 Agent Native Inc. · [Original MIT license](https://github.com/agentnativeinc/v2/blob/84d51af9047a6159c18c8f69d4e571481847bd8f/LICENSE) · Unofficial community port / 非官方社区移植版

## Quick start

1. Extract the whole Windows x64 package. Install Git for Windows, FFmpeg and FFprobe, then reopen the launcher. Alternatively, put ffmpeg.exe and ffprobe.exe in a tools folder beside v2.exe. The launcher needs .NET Framework 4.8. The package is unsigned.
2. Open **v2.video-Windows.exe**. Click **Select project** and choose an empty folder dedicated to your video. Click **Initialize**, then **Import media**. For an existing trusted v2 project, select its root folder and skip initialization.
3. Enter a change description. Click **Save with video…** and choose the imported clip under assets/imported. To save another cut, export it to out/final.mp4, enter a new description and click **Save version**.
4. Use **Compare in browser** to review cuts and leave comments. Keep the launcher open while reviewing. Enter a version such as v1 and choose **Restore** to bring it back as a new version.

**Language** · English is the default. Click **中文** or **English** at the top right. The launcher remembers your choice and passes it to new preview pages. The browser switch changes the current review without discarding drafts. Native dialogs and media controls follow the operating system or browser. Raw CLI diagnostics remain in their original language.

Saves cover the project folder. Keep backups of your original media, including the hidden .git and .v2 directories when moving a project. Only open trusted projects. Check the files, media and prompts before running v2 push. Live cloud collaboration and plugin installation have not been verified on this port. Update manually by replacing both executables.

## Windows 中文版

桌面启动器和本地预览页均支持简体中文和英文。首次打开默认英文，点击右上角 **中文** 即可切换，点击 **English** 可切回英文。启动器记住语言偏好，新开的预览页沿用启动器语言。网页也可独立切换。系统对话框和原生播放器控件跟随系统或浏览器语言。命令行和原始诊断信息保留原文。

## Windows 快速开始

1. 安装 Git for Windows 和 FFmpeg。解压 Windows 发布包，也可按下方步骤自行构建。
2. 双击 **v2.video-Windows.exe**，选择空文件夹，初始化后导入素材。输入改动说明，点「选视频保存」，在 assets/imported 中选原片。
3. 把新剪辑导出到 out/final.mp4，输入本次改动后点击「保存版本」，再点「在浏览器中对比」。

<a id="limitations"></a>

## Known limitations / 已知限制

**Preview 2 targets local editing on Windows x64.** All 26 selected Windows tests passed, including saving, restoring, comparing versions, commenting and local branch merges. A packaged video round trip also passed. The full upstream suite has **not** passed on Windows.

- **Executable scripts.** In TestOwnerSyncsWithAMergedVersion, scripts/render.sh lost its Unix executable bit after sync. The script may fail when run directly on Linux or macOS. Before moving a project, back up the entire folder including .git and .v2. On the destination, review trusted scripts, check their permissions and restore the executable bit where needed. Windows needs a compatible shell to run .sh scripts.
- **Links and filenames.** Creating symbolic links may require additional Windows privileges. Reserved names, case collisions, invalid characters and long paths can prevent checkout. Use ordinary files with unique Windows-compatible names and test a copy first.
- **Recovery and cloud workflows.** Some upstream tests rely on Unix shell wrappers, permission bits or disk images. An earlier run timed out after 20 minutes with 128 passes and 27 failures. Some cases later passed individually. These counts describe that run only. The latest fail-fast run stopped at the script-permission check. Interrupted operations, cross-platform sync, real cloud collaboration and plugin installation remain incompletely verified.
- **Distribution.** Unsigned community build. Install Git and FFmpeg separately. Automatic updates are disabled. Keep a separate backup before trying a new build.

**本预览版主要面向 Windows x64 本地项目。** 26 项 Windows 专项测试和发布包视频实测通过，包括保存、恢复、对比、批注与本地分支合并。上游完整测试尚未通过。

- **脚本执行权限**　上游同步测试发现 scripts/render.sh 丢失 Unix 可执行标记。项目回到 Linux 或 macOS 后，直接运行脚本可能提示权限不足。跨平台前请完整备份项目，包括 .git 和 .v2。在目标系统检查可信脚本，必要时恢复执行权限。Windows 运行 .sh 还需要兼容的 Shell。
- **符号链接和路径**　创建链接可能需要额外权限。保留名、大小写冲突、非法字符和超长路径可能阻止检出。建议使用普通文件和 Windows 兼容的唯一文件名，先在副本上验证。
- **中断恢复与云端协作**　部分上游测试依赖 Unix 脚本、权限位或磁盘镜像。早期全量测试在 20 分钟时超时，当时通过 128 项、失败 27 项，之后部分用例已单独通过。这不是当前版本的最终统计。最近一次遇错即停的测试在脚本权限检查处停止。中断后的恢复、跨平台同步、真实云端协作和插件安装尚未充分验证。
- **分发与更新**　社区版未签名，需另装 Git 和 FFmpeg。自动更新已禁用。升级前请单独备份项目。


## Build and test on Windows

Use Windows x64, Go 1.26.12 or compatible, Node.js 24+, Git, FFmpeg including ffprobe, PowerShell 7 and .NET Framework 4.8 with the built-in C# compiler. Run from the repository root.

~~~powershell
./windows/build.ps1
./windows/test.ps1
./windows/check-video.ps1
~~~

The build creates out/v2.video-windows-x64-preview2.zip and a SHA-256 file. The zip contains both applications, instructions and license notices. Download dependencies separately. The build does not install tools system-wide. The Windows workflow also builds and tests this package on GitHub Actions without publishing a release.

The Windows suite exercises the local workflow. Some upstream tests use POSIX shell shims, Unix permissions, disk images or upstream-only updates. The legacy updater is disabled on Windows. See [implementation notes](docs/decisions.md#windows-community-port).

---

## Upstream README

The installation and signed update instructions below apply to the original macOS and Linux distribution.

<img src="plugin/.claude-plugin/icon.png" alt="v2 logo" width="96" height="96">

# v2

v2 saves every version of a video project. Code and text go through git. Footage, music and renders go into v2's own store. Any version comes back exactly.

It's built for making videos with a coding agent such as Claude Code or Codex. `v2 init` teaches the agent to save a version after each edit, with the prompt that asked for it. `v2 diff` opens every version in the browser, so you can watch one, compare two and leave timed comments for the agent to fix. `v2 push` shares them on [v2.video](https://v2.video).

## Install

macOS and Linux:

```sh
curl -fsSL https://v2.video/install.sh | sh
```

v2 needs git and ffmpeg. Releases are signed, and `v2 update` checks the signature before it replaces itself.

## Use

```sh
cd your-video-project   # or a new empty folder
v2 init                 # set up the project and teach your agent to use v2
claude                  # ask for edits as usual; the agent saves a version after each one
v2 log                  # list versions, newest first
v2 diff                 # watch, compare and comment in the browser
v2 restore v3            # bring back version 3 exactly, saved as a new version
v2 push                 # upload to v2.video and print a private link
```

Run `v2 --help` for every command.

## Build from source

Go (see `go.mod`) and Node 24:

```sh
(cd web && npm ci && npm run build)   # the v2 diff page, embedded in the binary
go build -o v2 ./cmd/v2
```

`go install` doesn't work: the page has to be built first, and Go would name the binary `cmd`.

See [CONTRIBUTING.md](CONTRIBUTING.md) to run the checks and tests, and [docs/decisions.md](docs/decisions.md) for why v2 works the way it does.

## License

[MIT](LICENSE)
