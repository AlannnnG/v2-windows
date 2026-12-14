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
