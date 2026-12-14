> **Windows 10/11 · x64 · English / 简体中文**<br>
> Choose **v2.video-windows-x64-preview2.zip** under **Assets** to run the app.<br>
> 使用软件请下载 **v2.video-windows-x64-preview2.zip**，解压后打开 **v2.video-Windows.exe**。右上角可切换中文。

| Asset / 文件 | Contents / 用途 |
| --- | --- |
| `v2.video-windows-x64-preview2.zip` | Desktop launcher, CLI, guide and licenses · 启动器、命令行、指南和许可 |
| `v2.video-windows-x64-preview2.zip.sha256` | Windows package checksum · 下载校验 |
| `v2.video-windows-source-preview2.zip` | Source snapshot for developers · 开发者源码 |

<details>
<summary>Verify the download in PowerShell / 校验下载文件</summary>

~~~powershell
Get-FileHash .\v2.video-windows-x64-preview2.zip -Algorithm SHA256
~~~

Expected SHA-256 / 预期值

`See the .sha256 file in Assets / 请查看附件中的 .sha256 校验文件`

</details>

Unofficial Windows x64 community port of [agentnativeinc/v2](https://github.com/agentnativeinc/v2), based on [84d51af](https://github.com/agentnativeinc/v2/commit/84d51af9047a6159c18c8f69d4e571481847bd8f). This preview adds a Windows launcher and English / Simplified Chinese controls to the local review page. Save project versions, compare cuts, leave timed comments and restore earlier edits. Use an external editor or coding agent to make cuts. No AI editor is bundled.

## Getting started

Download **v2.video-windows-x64-preview2.zip** from Assets. Check its SHA-256 against the accompanying .sha256 file. Install Git for Windows, FFmpeg with FFprobe and .NET Framework 4.8. Extract the entire ZIP, open **v2.video-Windows.exe** and choose a trusted project. Initialize only an empty folder. [Setup and usage](https://github.com/AlannnnG/v2-windows/blob/windows/windows/README.md)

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

## Data and connectivity

The local review server listens on loopback. The page requests Google Fonts. Linked projects may contact v2.video. The CLI push command can upload media, project files, prompts and history. Review the project and ignore rules before sharing. Do not publish your working video folder.

## 中文说明

这是基于 [agentnativeinc/v2](https://github.com/agentnativeinc/v2) 的非官方 Windows x64 社区预览版，新增 Windows 启动器和本地预览页中英文切换。支持保存、对比、批注和恢复视频项目。剪辑由外部软件或 AI 助手完成。

下载并解压 **v2.video-windows-x64-preview2.zip**，核对 SHA-256，安装 Git、FFmpeg、FFprobe 和 .NET Framework 4.8。双击 **v2.video-Windows.exe**，右上角点击「中文」。仅在空文件夹初始化新项目。[使用指南](https://github.com/AlannnnG/v2-windows/blob/windows/windows/README.md#中文使用指南)

预览服务仅监听本机地址。网页会请求 Google Fonts，关联云端的项目可能访问 v2.video。执行 v2 push 可能上传素材、项目文件、提示词和版本历史。分享前请检查项目内容和忽略规则，切勿把个人视频项目目录作为软件源码发布。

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
