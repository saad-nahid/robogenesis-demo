using System;
using System.IO;
using System.Threading;
using RoboGenesis.PublicSetup;
class SetupTests {
 static void Check(bool condition,string message){if(!condition)throw new Exception(message);}
 static void Reject(Action action){bool rejected=false;try{action();}catch(IOException){rejected=true;}Check(rejected,"Expected rejection");}
 static int Main(string[] args){
  var root=Path.Combine(Path.GetTempPath(),"rg-setup-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
  var safe=SetupCore.SafeEntry(root,"RoboGenesis-Demo/a.txt");Check(safe.StartsWith(root),"safe path");
  foreach(var entry in new[]{"../escape","/absolute","C:/absolute","a\\..\\escape","RoboGenesis-Demo/../../escape"})Reject(()=>SetupCore.SafeEntry(root,entry));
  var file=Path.Combine(root,"data");File.WriteAllText(file,"abc");
  SetupCore.Verify(file,3,"ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad");
  Reject(()=>SetupCore.Verify(file,4,"bad"));Reject(()=>SetupCore.Verify(file,3,new string('0',64)));
  Reject(()=>SetupCore.ValidateDestination(root));SetupCore.ValidateDestination(Path.Combine(root,"fresh"));
  var token=new CancellationTokenSource();token.Cancel();bool cancelled=false;
  try{SetupCore.Assemble(root,s=>{},token.Token);}catch(OperationCanceledException){cancelled=true;}Check(cancelled,"cancellation before assembly");
  Check(!File.Exists(Path.Combine(root,"RoboGenesis-Demo-Windows-x64-v3.zip")),"no partial output");
  if(args.Length==1&&args[0]=="--network") {
   System.Net.ServicePointManager.SecurityProtocol=System.Net.SecurityProtocolType.Tls12;
   var manifest=new Part("Download-manifest.json",635,"5b811f3f96f71bdc0794032ae3fb408298b70ee359f9fea2d762a193d38f2197");
   using(var timeout=new CancellationTokenSource(25000))SetupCore.Download(manifest,root,Console.WriteLine,n=>{},timeout.Token).GetAwaiter().GetResult();
   SetupCore.Verify(Path.Combine(root,manifest.Name),manifest.Bytes,manifest.Sha256);
   Console.WriteLine("PASS: actual HTTPS GitHub redirect/download and pinned small manifest verification using the same downloader.");
  }
  Console.WriteLine("PASS: traversal, rooted paths, SHA/size, no overwrite, cancellation. Test files: "+root);return 0;
 }
}
