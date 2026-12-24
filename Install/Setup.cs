// RoboGenesis public setup helper. Source is shipped alongside the executable.
// Downloads only the pinned, existing public v3 archive. No elevation, security
// setting changes, telemetry, paid service or automatic application execution.
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;

namespace RoboGenesis.PublicSetup {
public sealed class Part {
    public string Name, Sha256; public long Bytes;
    public Part(string name,long bytes,string hash) { Name=name;Bytes=bytes;Sha256=hash; }
}
public static class SetupCore {
    public const string Release="https://github.com/saad-nahid/robogenesis-demo/releases/download/demo-2026.12.20-v3/";
    public const string ArchiveHash="104b79672d2cfda228a3a40edff23ab7e840a18db15cfdab0fb272300fefcaa3";
    public const long ArchiveBytes=2654375215L;
    public static readonly Part[] Parts={
        new Part("RoboGenesis-Demo-Windows-x64-v3.zip.part01",1800000000L,"755e474abb8cec5ad189a39f392a277ba72c3a388c0514805c918540dc8e1f9d"),
        new Part("RoboGenesis-Demo-Windows-x64-v3.zip.part02",854375215L,"6707936c6566995bfa2b97085af6b7d687949922b83e0261c290fc0ae52ee271")
    };
    public static string Sha(string file) { using(var h=SHA256.Create())using(var f=File.OpenRead(file))return BitConverter.ToString(h.ComputeHash(f)).Replace("-","").ToLowerInvariant(); }
    public static void Verify(string file,long size,string hash) {
        if(!File.Exists(file)||new FileInfo(file).Length!=size)throw new IOException("Missing or incomplete download: "+Path.GetFileName(file));
        if(Sha(file)!=hash)throw new IOException("Checksum mismatch: "+Path.GetFileName(file)+". Use a fresh download folder or replace this named part.");
    }
    public static string SafeEntry(string root,string entry) {
        if(String.IsNullOrEmpty(entry)||entry.Contains(":")||entry.Contains("\\")||Path.IsPathRooted(entry))throw new IOException("Unsafe archive entry.");
        var full=Path.GetFullPath(Path.Combine(root,entry.Replace('/',Path.DirectorySeparatorChar)));
        var prefix=Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
        if(!full.StartsWith(prefix,StringComparison.OrdinalIgnoreCase))throw new IOException("Archive path leaves destination.");
        return full;
    }
    public static void ValidateDestination(string destination) {
        destination=Path.GetFullPath(destination);
        if(destination.Length>135)throw new IOException("Choose a shorter destination path (under 136 characters).");
        if(File.Exists(destination)||Directory.Exists(destination))throw new IOException("Destination already exists. Choose a new folder; existing files are never overwritten.");
        var parent=Directory.GetParent(destination);
        if(parent==null||!parent.Exists)throw new IOException("Choose an existing parent folder.");
        var p=parent;
        while(p!=null) { if((p.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Choose a local folder outside symbolic links/junctions.");p=p.Parent; }
        if(new Uri(destination).IsUnc)throw new IOException("Choose a local disk, not a network share.");
    }
    public static void CheckSpace(string destination,long minimumBytes=10000000000L) {
        var d=new DriveInfo(Path.GetPathRoot(Path.GetFullPath(destination)));
        if(!d.IsReady||d.AvailableFreeSpace<minimumBytes)throw new IOException("At least 10 GB free is required. Choose another local drive.");
    }
    public static string Assemble(string cache,Action<string> log,CancellationToken token) {
        foreach(var p in Parts) { token.ThrowIfCancellationRequested();log("Verifying "+p.Name);Verify(Path.Combine(cache,p.Name),p.Bytes,p.Sha256); }
        var archive=Path.Combine(cache,"RoboGenesis-Demo-Windows-x64-v3.zip");
        if(File.Exists(archive)) { Verify(archive,ArchiveBytes,ArchiveHash);return archive; }
        var temporary=archive+".joining-"+Guid.NewGuid().ToString("N");
        try {
            using(var output=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                var buffer=new byte[1024*1024];
                foreach(var p in Parts)using(var input=File.OpenRead(Path.Combine(cache,p.Name))) { int n;while((n=input.Read(buffer,0,buffer.Length))>0){token.ThrowIfCancellationRequested();output.Write(buffer,0,n);} }
            }
            Verify(temporary,ArchiveBytes,ArchiveHash);File.Move(temporary,archive);return archive;
        } finally { if(File.Exists(temporary))File.Delete(temporary); }
    }
    public static string Extract(string archive,string destination,Action<string> log,CancellationToken token) {
        ValidateDestination(destination);Verify(archive,ArchiveBytes,ArchiveHash);
        var staging=destination+".preparing-"+Guid.NewGuid().ToString("N");Directory.CreateDirectory(staging);
        try {
            using(var z=ZipFile.OpenRead(archive)) {
                if(z.Entries.Count!=620)throw new IOException("Unexpected archive file count.");
                int count=0;
                foreach(var e in z.Entries) {
                    token.ThrowIfCancellationRequested();
                    if(!e.FullName.StartsWith("RoboGenesis-Demo/",StringComparison.Ordinal))throw new IOException("Unexpected archive root.");
                    var file=SafeEntry(staging,e.FullName);
                    if(e.FullName.EndsWith("/")){Directory.CreateDirectory(file);continue;}
                    Directory.CreateDirectory(Path.GetDirectoryName(file));
                    using(var input=e.Open())using(var output=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                        var buffer=new byte[1024*1024];int n;long copied=0;
                        while((n=input.Read(buffer,0,buffer.Length))>0){token.ThrowIfCancellationRequested();output.Write(buffer,0,n);copied+=n;}
                        if(copied!=e.Length)throw new IOException("Extraction size mismatch.");
                    }
                    if(++count%40==0)log("Extracting "+count+" / 620 files");
                }
            }
            var app=Path.Combine(staging,"RoboGenesis-Demo","RoboGenesis","RoboGenesis.exe");
            if(!File.Exists(app))throw new IOException("Application missing after extraction.");
            if(Directory.Exists(destination)||File.Exists(destination))throw new IOException("Destination appeared during setup; no existing files replaced.");
            Directory.Move(staging,destination);
            return Path.Combine(destination,"RoboGenesis-Demo");
        } finally {
            // Only the unique staging directory this invocation created is removed.
            if(Directory.Exists(staging))Directory.Delete(staging,true);
        }
    }
    static bool AllowedDownload(Uri uri) {
        return uri.Scheme=="https"&&(uri.Host=="github.com"||uri.Host=="release-assets.githubusercontent.com"||uri.Host=="objects.githubusercontent.com");
    }
    public static async Task Download(Part p,string cache,Action<string> log,Action<int> progress,CancellationToken token) {
        var file=Path.Combine(cache,p.Name);
        if(File.Exists(file)) { log("Checking cached "+p.Name);Verify(file,p.Bytes,p.Sha256);return; }
        var temporary=file+".downloading-"+Guid.NewGuid().ToString("N");
        try {
            using(var handler=new HttpClientHandler {AllowAutoRedirect=false})using(var client=new HttpClient(handler)) {
                client.Timeout=TimeSpan.FromMinutes(30);client.DefaultRequestHeaders.UserAgent.ParseAdd("RoboGenesis-Public-Setup/1.0");
                var uri=new Uri(Release+p.Name);HttpResponseMessage response=null;
                for(int redirects=0;redirects<=5;redirects++) {
                    if(!AllowedDownload(uri))throw new IOException("Download redirect outside official GitHub HTTPS hosts.");
                    response=await client.GetAsync(uri,HttpCompletionOption.ResponseHeadersRead,token);
                    int code=(int)response.StatusCode;
                    if(code>=300&&code<400) {var location=response.Headers.Location;response.Dispose();response=null;if(location==null)throw new IOException("Missing redirect location.");uri=location.IsAbsoluteUri?location:new Uri(uri,location);continue;}
                    break;
                }
                if(response==null)throw new IOException("Too many redirects.");
                using(response) {
                    response.EnsureSuccessStatusCode();
                    if(response.Content.Headers.ContentLength.HasValue&&response.Content.Headers.ContentLength.Value!=p.Bytes)throw new IOException("Unexpected download length.");
                    using(var input=await response.Content.ReadAsStreamAsync())using(var output=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None,1024*1024,true)) {
                        var buffer=new byte[1024*1024];long copied=0;int n,last=-1;
                        while((n=await input.ReadAsync(buffer,0,buffer.Length,token))>0){copied+=n;if(copied>p.Bytes)throw new IOException("Download exceeds pinned size.");await output.WriteAsync(buffer,0,n,token);int percent=(int)(copied*100/p.Bytes);if(percent!=last){progress(percent);last=percent;}}
                    }
                }
            }
            token.ThrowIfCancellationRequested();Verify(temporary,p.Bytes,p.Sha256);File.Move(temporary,file);
        } finally {if(File.Exists(temporary))File.Delete(temporary);}
    }
}

public sealed class SetupWindow:Form {
    TextBox folder=new TextBox(),status=new TextBox();Button browse=new Button(),start=new Button(),cancel=new Button(),open=new Button();ProgressBar progress=new ProgressBar();
    CancellationTokenSource cancellation;string installed;
    public SetupWindow() {
        Text="RoboGenesis AI · Verified demo setup";ClientSize=new Size(740,500);MinimumSize=MaximumSize=Size;StartPosition=FormStartPosition.CenterScreen;BackColor=Color.FromArgb(18,28,43);ForeColor=Color.White;Font=new Font("Segoe UI",10);
        Controls.Add(new Label{Text="RoboGenesis AI",Font=new Font("Segoe UI",23,FontStyle.Bold),Location=new Point(28,24),AutoSize=true});
        Controls.Add(new Label{Text="Download → verify → extract. No administrator access needed.",Location=new Point(30,80),AutoSize=true});
        Controls.Add(new Label{Text="Windows x64 · WebView2 required · 2.65 GB download · allow 10 GB free",Location=new Point(30,111),AutoSize=true});
        Controls.Add(new Label{Text="New destination folder:",Location=new Point(30,151),AutoSize=true});
        folder.SetBounds(30,180,550,29);folder.Text=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RoboGenesis-Demo-v3");Controls.Add(folder);
        browse.Text="Browse…";browse.SetBounds(594,177,110,34);browse.Click+=(s,e)=>{using(var d=new FolderBrowserDialog()){d.Description="Choose an existing parent folder; setup creates RoboGenesis-Demo-v3 inside it.";if(d.ShowDialog()==DialogResult.OK)folder.Text=Path.Combine(d.SelectedPath,"RoboGenesis-Demo-v3");}};Controls.Add(browse);
        progress.SetBounds(30,230,674,18);Controls.Add(progress);
        status.SetBounds(30,268,674,126);status.Multiline=true;status.ReadOnly=true;status.ScrollBars=ScrollBars.Vertical;status.BackColor=Color.FromArgb(28,41,58);status.ForeColor=Color.White;status.Text="Pinned release: demo-2026.12.20-v3\r\nThe application and this helper are unsigned. Do not bypass Windows protections.\r\nSetup never launches the application automatically.";Controls.Add(status);
        start.Text="Download and set up";start.SetBounds(30,418,210,42);start.BackColor=Color.FromArgb(50,170,130);start.ForeColor=Color.Black;start.Click+=Start;Controls.Add(start);
        cancel.Text="Cancel";cancel.SetBounds(257,418,110,42);cancel.Enabled=false;cancel.Click+=(s,e)=>{if(cancellation!=null)cancellation.Cancel();};Controls.Add(cancel);
        open.Text="Open demo folder";open.SetBounds(480,418,224,42);open.Enabled=false;open.Click+=(s,e)=>{if(installed!=null)Process.Start("explorer.exe",installed);};Controls.Add(open);
        FormClosing+=(s,e)=>{if(cancellation!=null){e.Cancel=true;cancellation.Cancel();Log("Cancelling safely; close again once setup stops.");}};
    }
    void Log(string text) {if(IsDisposed)return;if(InvokeRequired){BeginInvoke(new Action<string>(Log),text);return;}status.AppendText("\r\n"+text);}
    void Percent(int value){if(IsDisposed)return;if(InvokeRequired){BeginInvoke(new Action<int>(Percent),value);return;}progress.Value=Math.Max(0,Math.Min(100,value));}
    async void Start(object sender,EventArgs e) {
        string destination;
        try{destination=Path.GetFullPath(folder.Text);SetupCore.ValidateDestination(destination);SetupCore.CheckSpace(destination);}catch(Exception error){MessageBox.Show(this,error.Message,"Choose destination",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}
        start.Enabled=browse.Enabled=folder.Enabled=false;cancel.Enabled=true;cancellation=new CancellationTokenSource();var token=cancellation.Token;
        try {
            ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
            var cache=destination+"-downloads";Directory.CreateDirectory(cache);
            if((new DirectoryInfo(cache).Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Download cache must not be a symbolic link or junction.");
            foreach(var p in SetupCore.Parts){Log("Downloading "+p.Name);await SetupCore.Download(p,cache,Log,Percent,token);}
            installed=await Task.Run(()=>{var archive=SetupCore.Assemble(cache,Log,token);return SetupCore.Extract(archive,destination,Log,token);},token);
            Percent(100);Log("Verified and ready: "+installed);Log("Open the folder, then double-click Open RoboGenesis.cmd. Keep the resources and Notices together.");open.Enabled=true;
        }catch(OperationCanceledException){Log("Cancelled. Completed verified downloads remain available for retry.");}
        catch(Exception error){Log("Stopped: "+error.Message);Log("No existing application or project files were replaced.");}
        finally{cancellation.Dispose();cancellation=null;cancel.Enabled=false;start.Enabled=browse.Enabled=folder.Enabled=true;}
    }
}
public static class Program {
    [STAThread] public static int Main(string[] args) {
        if(args.Length>0) {
            try {
                if(args.Length==3&&args[0]=="--verify-local") {
                    var cache=Path.GetFullPath(args[1]);var destination=Path.GetFullPath(args[2]);SetupCore.ValidateDestination(destination);SetupCore.CheckSpace(destination);
                    string archive=SetupCore.Assemble(cache,Console.WriteLine,CancellationToken.None);
                    string result=SetupCore.Extract(archive,destination,Console.WriteLine,CancellationToken.None);Console.WriteLine(result);return 0;
                }
                throw new ArgumentException("Supported diagnostic: --verify-local PARTS_FOLDER NEW_DESTINATION. No download or launch in this mode.");
            }catch(Exception e){Console.Error.WriteLine(e.Message);return 1;}
        }
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new SetupWindow());return 0;
    }
}
}
