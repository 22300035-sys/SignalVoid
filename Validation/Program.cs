using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Security.Cryptography;
using System.IO.Compression;
var root=Path.GetFullPath(args[0]);
int errors=0;
void Check(bool ok,string message) { Console.WriteLine((ok?"PASS ":"FAIL ")+message); if(!ok) errors++; }
foreach(var file in Directory.GetFiles(Path.Combine(root,"Unity/Assets"),"*.cs",SearchOption.AllDirectories))
{
    var tree=CSharpSyntaxTree.ParseText(File.ReadAllText(file));
    var diagnostics=tree.GetDiagnostics().Where(d=>d.Severity==DiagnosticSeverity.Error).ToArray();
    Check(diagnostics.Length==0,"C# syntax: "+Path.GetFileName(file));
    foreach(var d in diagnostics) Console.WriteLine(d);
}
var original=Path.Combine(root,"Original/SignalVoid-main/assets/characters/sprites");
var imported=Path.Combine(root,"Unity/Assets/Resources/Characters");
Check(Directory.GetFiles(imported,"*.png").Length==8,"Eight original character sheets imported");
foreach(var f in Directory.GetFiles(original,"*.png"))
{
    var copy=Path.Combine(imported,Path.GetFileName(f));
    Check(SHA256.HashData(File.ReadAllBytes(f)).SequenceEqual(SHA256.HashData(File.ReadAllBytes(copy))),"Original PNG unchanged: "+Path.GetFileName(f));
    var bytes=File.ReadAllBytes(copy);
    int width=System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16,4));
    int height=System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20,4));
    Check(width==512&&height==512,"4x4 slicing dimensions: "+Path.GetFileName(f));
}
using(var zip=ZipFile.OpenRead(Path.Combine(root,"Backup/SignalVoid-main.zip")))
{
    foreach(var entry in zip.Entries.Where(e=>!e.FullName.EndsWith('/')))
    {
        using var stream=entry.Open();
        var target=Path.Combine(root,"Original",entry.FullName);
        if(!SHA256.HashData(stream).SequenceEqual(SHA256.HashData(File.ReadAllBytes(target)))) errors++;
    }
    Console.WriteLine("Checked every extracted file against ZIP entries");
}
// Navigation now uses the actual Unity world geometry, not a duplicate layout.
// Run Signal Void > Validate navigation, or NavigationValidation.ValidateAndBuildWindows in batch.
Console.WriteLine("Static checks only. Seven-area reachability, desktop and story transitions are verified separately by Unity/Assets/Editor/NavigationValidation.cs; see the latest story-build log.");
Environment.ExitCode=errors==0?0:1;
