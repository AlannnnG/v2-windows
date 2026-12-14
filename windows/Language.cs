using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

sealed partial class Studio {
    bool zh, raw;
    readonly List<Action> translations=new List<Action>();
    readonly List<Func<string>> lines=new List<Func<string>>();
    readonly string languageFile=Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "V2-Studio","language.txt");

    string T(string english, string chinese) { return zh ? chinese : english; }

    void Bind(Control control, string english, string chinese) {
        translations.Add(delegate {control.Text=T(english,chinese);});
    }

    void ReadLanguage() {
        try { zh=File.Exists(languageFile) && File.ReadAllText(languageFile).Trim()=="zh"; }
        catch(IOException) {}
        catch(UnauthorizedAccessException) {}
    }

    void SwitchLanguage() {
        zh=!zh;
        RefreshLanguage();
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(languageFile));
            File.WriteAllText(languageFile,zh?"zh":"en");
        } catch(Exception ex) {
            Write("Language changed for this session only.","语言偏好无法保存，仅在本次运行中生效。",ex.Message);
        }
    }

    void RefreshLanguage() {
        SuspendLayout();
        foreach(var apply in translations) apply();
        ResumeLayout();
        RenderLog();
    }

    // Keep both versions so switching languages never resets the project or an unfinished edit.
    void Write(string english,string chinese,string original=null) {
        lines.Add(()=>raw && original!=null ? original : T(english,chinese));
        RenderLog();
    }

    void RenderLog() {
        output.Text=String.Join("",lines.Select(line=>"  "+line().Trim().Replace("\r\n","\n").Replace("\n","\r\n  ")+"\r\n"));
        output.SelectionStart=output.TextLength;
        output.ScrollToCaret();
    }

    sealed class UserError : Exception {
        public readonly string Chinese;
        public UserError(string en,string cn) : base(en) {Chinese=cn;}
    }

    static readonly Dictionary<string,string> historyLabels=new Dictionary<string,string>{
        {"prompts","提示词"},{"model","模型"},{"changes","改动"},{"recipe","项目文件"},
        {"assets","素材"},{"assemble","渲染命令"},{"render","预览视频"}
    };

    // Translate the CLI envelope only. User text, paths and the on-disk history stay intact.
    static string TranslateOutput(string value,string command) {
        return String.Join("\n",value.Replace("\r\n","\n").Split('\n').Select(line=>TranslateLine(line,command)));
    }

    static string TranslateLine(string line,string command) {
        if(String.IsNullOrWhiteSpace(line) || Regex.IsMatch(line,@"^\s*\d+%$")) return line;
        if(command=="log") {
            var field=Regex.Match(line,@"^    (\w+):\s+(.*)$");
            string label;
            if(field.Success && historyLabels.TryGetValue(field.Groups[1].Value,out label)) {
                string data=field.Groups[2].Value;
                if(data=="(none)") data="无";
                if(field.Groups[1].Value=="changes")
                    data=Regex.Replace(data,@"^restored (v\d+) exactly$","已完整恢复到 $1");
                return "    "+label+"："+data;
            }
            if(line.Contains(" UTC  ")) return Regex.Replace(line,@" UTC  restore (v\d+)$"," UTC  恢复到 $1");
            if(line.StartsWith("no versions")) return "还没有保存版本，请先保存。";
        }
        if(line.StartsWith("v2 project ready in ")) return "项目已初始化："+line.Substring("v2 project ready in ".Length);
        if(line.StartsWith("media goes in assets/")) return "素材放在 assets/，剪辑文件放在 src/，脚本放在 scripts/，成片放在 out/。";
        if(line.StartsWith("imported ")) return "已导入："+line.Substring(9);
        if(line.StartsWith("copying ")) return "正在复制 "+line.Substring(8);
        if(line.StartsWith("warning: no assembly command")) return "未记录重新渲染命令。需要复现剪辑时，可在 .v2/config.json 中设置 assemble。";
        if(line.StartsWith("warning:") && line.Contains("no video")) return "此版本没有可播放的成片。请检查预览文件路径。";
        if(line.StartsWith("warning:")) return "有一条警告，请查看原始命令行输出。";
        if(line.Contains("nothing changed") || line.Contains("nothing to restore")) return "内容没有变化，无需创建新版本。";
        var saved=Regex.Match(line,@"^saved (.+) \((\d+) files, (\d+) binaries\)$");
        if(saved.Success) return saved.Result("已保存 $1（共 $2 个文件，其中 $3 个二进制文件）");
        var restored=Regex.Match(line,@"^restored (.+) \(saved as (.+)\)$");
        if(restored.Success) return restored.Result("已恢复到 $1，另存为 $2");
        if(line.Contains("v2 needs ffmpeg")) return "找不到 FFmpeg 或 FFprobe，请安装后重启程序。";
        if(line.Contains("v2 needs git")) return "找不到 Git，请安装 Git for Windows 后重启程序。";
        if(line.Contains("dubious ownership")) return "Git 检测到目录所有者不一致。请用创建项目的账户打开。";
        if(line.Contains("already exists with different content")) return "已有同名文件且内容不同，请重命名后再导入。";
        if(line.Contains("unsaved")) return "项目有未保存的改动，请先保存再试。";
        if(line.Contains("no version ")) return "找不到该版本，请打开版本历史核对版本号。";
        if(line.Contains("won't track all of")) return "请为视频新建专用文件夹。";
        if(line.Contains("Access is denied")) return "访问被拒绝，请检查文件权限或占用情况。";
        if(line.StartsWith("Error:")) return "命令执行失败，请勾选「原始命令行输出」查看详情。";
        return line;
    }
}
