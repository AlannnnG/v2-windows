# v2.video for Windows · Preview 2

Unofficial community port of [agentnativeinc/v2](https://github.com/agentnativeinc/v2) · MIT · [中文使用指南](#中文使用指南)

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

## 中文使用指南

这是基于 [Agent Native Inc. 的 v2](https://github.com/agentnativeinc/v2) 的非官方 Windows x64 社区移植预览版。原版作者与贡献者见 [上游提交记录](https://github.com/agentnativeinc/v2/commits/main/)。基线为 [84d51af](https://github.com/agentnativeinc/v2/commit/84d51af9047a6159c18c8f69d4e571481847bd8f)。原版及本移植的源码采用 MIT 许可证，保留原始版权声明 © 2026 Agent Native Inc.。本项目与上游无官方隶属关系。

v2 为视频项目保存每次修改。剪辑和渲染由你使用的剪辑软件或 Codex 配合 FFmpeg、Remotion 等工具完成。

桌面启动器和本地预览页均支持简体中文和英文。首次打开默认英文，点击右上角 **中文** 即可切换，点击 **English** 可切回英文。启动器记住语言偏好，新开的预览页沿用启动器语言。网页也可独立切换。系统对话框和原生播放器控件跟随系统或浏览器语言。命令行和原始诊断信息保留原文。勾选「原始命令行输出」可查看未翻译的日志。

## 第一次使用

1. 解压整个压缩包，保留两个程序在同一目录。建议使用 Windows 10/11 x64，安装 .NET Framework 4.8、[Git for Windows](https://git-scm.com/download/win) 和 [FFmpeg](https://ffmpeg.org/download.html)。发布包不含这些依赖，也未做代码签名。
2. 如有 winget，可在 PowerShell 运行下列命令。也可把自己下载的 ffmpeg.exe 和 ffprobe.exe 放到 v2.exe 旁的 tools 子目录。安装后重新启动软件。

   ~~~powershell
   winget install -e --id Git.Git
   winget install -e --id Gyan.FFmpeg
   ~~~
3. 双击 **v2.video-Windows.exe**，点击右上角 **中文**，选择一个专用于本视频的空文件夹，点击「初始化」。已有 v2 项目直接选项目根目录。只打开可信项目，Git 操作可能运行项目钩子。
4. 点击「导入素材」，选择视频。导入会复制文件到 assets/imported，并在 .v2/objects 保存独立副本。请预留磁盘空间，保留原始素材的备份。
5. 输入「原始版本」后点「选视频保存」，在项目的 assets/imported 里选择刚导入的视频作为 v1 的预览。用剪辑软件或 Codex 导出新版到 out/final.mp4，再写下改动并点「保存版本」。推荐 H.264 视频和 AAC 音频的 MP4，其他格式能否播放取决于浏览器。
6. 点击「在浏览器中对比」，选择两个版本、播放或留言。若未自动打开，可复制日志中的本地地址。关闭启动器会停止预览。恢复时输入 v1 等版本号并确认，当前文件会更新到该版本，恢复结果另存为新版本。遇到文件占用，请先关闭相关播放器或编辑器。

每次保存覆盖整个项目范围，界面的改动说明会同时作为版本标题、提示词和变更说明。仅选择预览文件不会限定保存范围。未指定时按 .v2/config.json 的 render 设置读取，默认 out/final.mp4。没有成片时也能保存项目，但该版本可能无法播放。没有设置 assemble 时出现的提示表示未记录重新渲染的命令。

## 配合 Codex

将 v2.exe 所在目录加入 PATH 后，在视频项目目录打开 Codex。也可以直接告诉它 v2.exe 的完整路径。初始化会创建或更新项目的 AGENTS.md 和 CLAUDE.md。可以这样描述你的需求：

> 把开头两秒去掉，保留原始文件，导出到 out/final.mp4。用 v2 保存这次修改并记录剪辑命令。只在本地操作，不上传。

命令行示例（已在视频项目根目录，v2.exe 已加入 PATH）：

~~~powershell
v2 init
v2 import "D:\素材\采访.mp4"
v2 save -m "原片" --prompt "保留原始采访" --change "导入原片" --render "assets/imported/采访.mp4"
ffmpeg -n -ss 2 -i "assets/imported/采访.mp4" -c:v libx264 -c:a aac "out/final.mp4"
v2 save -m "精剪" --prompt "删掉开头两秒" --change "缩短片头"
v2 log
v2 diff
# 在命令行按 Ctrl+C 停止预览，再按需运行 v2 restore v1
~~~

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


## 预览版范围

- 本地版本管理和预览为主要测试范围。真实云端登录、上传、跨设备同步以及插件安装尚未验证。启动器没有上传按钮。官方 CLI 仍保留联网功能，已登录和关联站点的项目可能查询远端版本或下载成片。请在执行 push 前检查素材、提示词、项目文件和 .v2ignore。
- 上游更新通道未提供本分支构建，因此禁用了自动检查和 v2 update。升级请替换两个程序或重新构建。Windows 保留名、大小写冲突、符号链接和超长路径可能影响跨平台项目。
- 迁移项目请完整复制项目目录，包括 .git 和 .v2。只上传 Git 仓库无法备份素材。原始 LICENSE 和分发包内的 THIRD-PARTY.txt 请一并保留。
