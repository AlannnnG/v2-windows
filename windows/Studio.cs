using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

sealed partial class Studio : Form {
    readonly string app = AppDomain.CurrentDomain.BaseDirectory;
    readonly TextBox folder = new TextBox(), note = new TextBox(), version = new TextBox(), output = new TextBox();
    readonly Color ink = Color.FromArgb(30,39,55), accent = Color.FromArgb(26,91,202);
    Process preview;
    bool busy;
    string project;

    [STAThread]
    static void Main() {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Studio());
    }

    T Add<T>(T control, int x, int y, int w, int h, string text) where T:Control {
        control.SetBounds(x,y,w,h);
        control.Text = text;
        Controls.Add(control);
        return control;
    }

    void ButtonAt(string en, string zh, int x, int y, int w, Func<Task> action, bool primary=false) {
        var b=Add(new Button(),x,y,w,36,"");
        Bind(b,en,zh);
        b.FlatStyle=FlatStyle.Flat;
        b.FlatAppearance.BorderColor=primary ? accent : Color.FromArgb(207,216,229);
        b.BackColor=primary ? accent : Color.White;
        b.ForeColor=primary ? Color.White : ink;
        b.Cursor=Cursors.Hand;
        b.Click+=async delegate {
            if (busy) return;
            busy=true;
            foreach (Button button in Controls.OfType<Button>()) button.Enabled=false;
            try { await action(); }
            catch (UserError ex) { Write(ex.Message,ex.Chinese); }
            catch (Exception ex) { Write("Action failed. Check raw CLI output for details.","操作失败，请勾选「原始命令行输出」查看详情。",ex.Message); }
            finally {
                busy=false;
                foreach (Button button in Controls.OfType<Button>()) button.Enabled=true;
            }
        };
    }

    public Studio() {
        ReadLanguage();
        Font=new Font("Microsoft YaHei UI",10);
        ForeColor=ink;
        BackColor=Color.FromArgb(244,247,251);
        StartPosition=FormStartPosition.CenterScreen;
        FormBorderStyle=FormBorderStyle.FixedSingle;
        MaximizeBox=false;
        ClientSize=new Size(750,558);
        AutoScaleDimensions=new SizeF(96,96);
        AutoScaleMode=AutoScaleMode.Dpi;

        Bind(this,"v2.video  /  Windows Community Edition","v2.video  /  Windows 社区版");
        var heading=Add(new Label(),24,18,490,40,"");
        heading.Font=new Font(Font.FontFamily,18,FontStyle.Bold);
        Bind(heading,"v2.video   Video versions","v2.video   视频版本管理");
        var language=Add(new Button(),616,17,108,34,"");
        language.FlatStyle=FlatStyle.Flat;
        language.ForeColor=accent;
        language.Cursor=Cursors.Hand;
        Bind(language,"中文","English");
        language.Click+=delegate { SwitchLanguage(); };
        folder.ReadOnly=true;
        Add(folder,26,78,539,30,"");
        translations.Add(delegate{ folder.Text=project??T("Choose an empty folder or an existing v2 project","请选择一个空文件夹或已有的 v2 项目"); });
        ButtonAt("Select project","选择项目",577,72,147,SelectProject,true);
        ButtonAt("Initialize","初始化",26,126,108,Init);
        ButtonAt("Import media","导入素材",144,126,132,Import);
        ButtonAt("History","版本历史",286,126,104,()=>Run("log"));
        ButtonAt("Open folder","打开目录",400,126,123,OpenFolder);
        ButtonAt("Compare in browser","在浏览器中对比",533,126,191,Preview,true);

        Bind(Add(new Label(),26,186,698,26,""),@"Describe your changes. Save uses out\final.mp4 by default, or choose a video.",@"输入改动说明。默认预览 out\final.mp4，也可在保存时指定项目内的视频。");
        Add(note,26,222,382,30,"");
        translations.Add(delegate{note.AccessibleName=T("Change description","改动说明"); version.AccessibleName=T("Version to restore","恢复到版本");});
        ButtonAt("Save version","保存版本",420,216,134,()=>Save(false),true);
        ButtonAt("Save with video…","选视频保存",566,216,158,()=>Save(true));
        Bind(Add(new Label(),26,275,112,26,""),"Restore to","恢复到版本");
        Add(version,149,273,112,30,"v1");
        ButtonAt("Restore","恢复",272,267,112,Restore);
        Bind(Add(new Label(),400,275,326,28,""),"Restoring creates a new version.","恢复结果另存为新版本，保留历史记录。");

        output.Multiline=true;
        output.ScrollBars=ScrollBars.Vertical;
        output.ReadOnly=true;
        output.BorderStyle=BorderStyle.None;
        output.BackColor=ink;
        output.ForeColor=Color.White;
        output.Font=new Font("Microsoft YaHei UI",9);
        Add(output,26,321,698,186,"");
        Bind(Add(new Label(),26,521,530,24,""),"Unofficial Windows port of Agent Native Inc.’s v2  ·  MIT","基于 Agent Native Inc. 的 v2.video   ·   MIT   ·   非官方 Windows 移植版");
        var details=Add(new CheckBox(),564,518,160,28,"");
        Bind(details,"Raw CLI output","原始命令行输出");
        details.CheckedChanged+=delegate{raw=details.Checked; RenderLog();};
        RefreshLanguage();
        Write("Select and initialize a project, then import media. Enter a description to save.","先选择项目并初始化，再导入素材。输入本次改动说明后保存。");
        Write("Requires Git, FFmpeg and FFprobe. Only open trusted projects.","需要 Git、FFmpeg 和 FFprobe。请只打开可信项目。");
        FormClosing+=delegate(object sender,FormClosingEventArgs e) {
            if(busy){ e.Cancel=true; Write("Wait for the current action to finish.","请等待当前操作完成。"); }
            else StopPreview();
        };
    }

    void Check() {
        if(project==null) throw new UserError("Select a project folder first.","请先选择一个项目文件夹。");
        if(!File.Exists(Path.Combine(project,@".v2\assets.json"))) throw new UserError("Initialize the project first.","请先初始化项目。");
    }

    Task SelectProject() {
        using(var d=new FolderBrowserDialog {Description=T("Choose a dedicated video folder, outside the application directory.","选择视频专用文件夹，请勿选择桌面、下载目录或软件目录")}) {
            if(d.ShowDialog(this)==DialogResult.OK) {
                StopPreview();
                project=d.SelectedPath;
                folder.Text=project;
                lines.Clear();output.Clear();
                note.Clear();
                version.Text="v1";
                if(File.Exists(Path.Combine(project,@".v2\assets.json"))) Write("Project opened. Click History to see versions.","已打开项目，可查看版本历史。");
                else Write("New project. Click Initialize.","新项目，请点击「初始化」。");
            }
        }
        return Task.FromResult(0);
    }

    Task Init() {
        if(project==null) throw new UserError("Choose a folder first.","请先选择文件夹。");
        if(Directory.EnumerateFileSystemEntries(project).Any())
            throw new UserError("Choose an empty folder for a new project. Existing projects are ready to use.","新项目请选择空目录。已有 v2 项目可以直接使用。");
        return Run("init");
    }

    Task OpenFolder() {
        Check();
        Process.Start(new ProcessStartInfo(project){UseShellExecute=true});
        return Task.FromResult(0);
    }

    async Task Import() {
        Check();
        using(var d=new OpenFileDialog {Multiselect=true,Title=T("Import video, images or audio","导入视频、图片或音频")}) {
            if(d.ShowDialog(this)==DialogResult.OK)
                foreach(string file in d.FileNames) await Run("import","--",file);
        }
    }

    async Task Save(bool choose) {
        Check();
        string value=note.Text.Trim();
        if(value.Length==0) throw new UserError("Describe your changes first, e.g. Trim the intro.","请在输入框写下本次改动，例如「删掉片头停顿」。");
        string[] args={"save","-m",value,"--change",value,"--prompt",value};
        if(choose) {
            using(var d=new OpenFileDialog {InitialDirectory=project,Title=T("Choose a preview video from this project","选择项目中的预览成片"),Filter=T("Video|*.mp4;*.webm;*.mov;*.m4v","视频|*.mp4;*.webm;*.mov;*.m4v")}) {
                if(d.ShowDialog(this)!=DialogResult.OK) return;
                string prefix=project.TrimEnd('\\')+"\\";
                if(!d.FileName.StartsWith(prefix,StringComparison.OrdinalIgnoreCase))
                    throw new UserError("Import the video first, then select it from assets/imported.","请先导入视频，再从 assets\\imported 里选择。");
                args=args.Concat(new[]{"--render",d.FileName.Substring(prefix.Length)}).ToArray();
            }
        }
        await Run(args);
        note.Clear();
    }

    async Task Restore() {
        Check();
        string target=version.Text.Trim().ToLowerInvariant();
        if(!Regex.IsMatch(target,@"^v[1-9][0-9]*$")) throw new UserError("Enter a version such as v1 or v2.","版本号格式应为 v1、v2 等。");
        if(MessageBox.Show(this,T("Restore project files to "+target+" and save a new version?","将当前项目文件恢复到 "+target+" 并保存为新版本？"),T("Confirm restore","确认恢复"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes) {
            StopPreview();
            await Run("restore",target);
        }
    }

    // Windows argv quoting for CreateProcess, including quotes and trailing backslashes.
    static string Quote(string value) {
        var b=new StringBuilder("\"");
        int count=0;
        foreach(char c in value) {
            if(c=='\\'){ count++; continue; }
            b.Append('\\',c=='"' ? count*2+1 : count);
            b.Append(c);
            count=0;
        }
        return b.Append('\\',count*2).Append('"').ToString();
    }

    Process Start(string[] args) {
        if(args[0]!="init") Check();
        var info=new ProcessStartInfo(Path.Combine(app,"v2.exe"),String.Join(" ",args.Select(Quote))) {
            WorkingDirectory=project, UseShellExecute=false, CreateNoWindow=true,
            RedirectStandardOutput=true, RedirectStandardError=true,
            StandardOutputEncoding=Encoding.UTF8, StandardErrorEncoding=Encoding.UTF8
        };
        return Process.Start(info);
    }

    async Task Run(params string[] args) {
        Write("Running v2 "+args[0]+" …","正在执行 v2 "+args[0]+" …");
        using(var p=Start(args)) {
            var stdout=p.StandardOutput.ReadToEndAsync();
            var stderr=p.StandardError.ReadToEndAsync();
            await Task.Run(()=>p.WaitForExit());
            string result=(await stdout)+"\n"+(await stderr);
            if(result.Trim().Length>0) Write(result,TranslateOutput(result,args[0]),result);
            if(p.ExitCode!=0) throw new UserError("See the message above.","请检查上面的提示。");
            Write("Done","完成");
        }
    }

    void StopPreview() {
        if(preview==null) return;
        try { if(!preview.HasExited) preview.Kill(); }
        catch(InvalidOperationException) {}
        preview.Dispose();
        preview=null;
    }

    async Task Preview() {
        StopPreview();
        preview=Start(new[]{"diff","--no-open"});
        var errors=preview.StandardError.ReadToEndAsync();
        string line=await preview.StandardOutput.ReadLineAsync();
        if(line==null) {
            string error=await errors;
            StopPreview();
            Write(error,TranslateOutput(error,"diff"),error);
            throw new UserError("Preview failed.","预览启动失败。");
        }
        // Only open the loopback address printed by the server, never a project name.
        var match=Regex.Match(line,@" at (http://127\.0\.0\.1:\d+/) \(Ctrl-C to stop\)$");
        if(!match.Success) {
            StopPreview();
            throw new UserError("Invalid preview address.","预览地址无效。");
        }
        string url=match.Groups[1].Value+"?lang="+(zh?"zh":"en");
        Write("Preview  "+url,"本地预览  "+url,line);
        Write("Closing this window stops the preview.","关闭本窗口会停止预览。");
        try { Process.Start(new ProcessStartInfo(url){UseShellExecute=true}); }
        catch(System.ComponentModel.Win32Exception) {
            Write("Open the address above in your browser.","请把上方地址复制到浏览器中打开。");
        }
    }
}
