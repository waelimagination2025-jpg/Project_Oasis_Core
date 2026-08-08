using Godot;
using System;
using System.IO;
using System.Text;

namespace Oasis.EnterpriseFactory
{
    public partial class InfiniteGameGenerator : Node
    {
        [Signal] public delegate void StandaloneGameCompiledEventHandler(string title, string cloudUrl);
        private readonly string _encryptionKey = Oasis.Core.Security.OasisCredentialProvider.GetSecret("ENCRYPTION_KEY") ?? Environment.GetEnvironmentVariable("OASIS_ENCRYPTION_KEY") ?? "secure_sovereign_oasis_key_2026_prod";

        public void CompileAndEncryptStandaloneGamePck(string cleanGameTitle, string sourceDir, string targetPckPath)
        {
            // استدعاء مجمع الحزم وتشفير الـ PCK عسكرياً لمنع الهكر والقرصنة للاعبين
            var packer = new PCKPacker();
            if (packer.PckStart(targetPckPath, 0, _encryptionKey) == Error.Ok)
            {
                string[] files = Directory.GetFiles(sourceDir, "*.*", SearchOption.AllDirectories);
                foreach (string file in files)
                {
                    string relativePath = "res://" + Path.GetRelativePath(sourceDir, file).Replace("\\", "/");
                    packer.AddFile(relativePath, file);
                }
                packer.Flush();
                
                EmitSignal("StandaloneGameCompiled", cleanGameTitle, $"https://cloudflare.com{cleanGameTitle}.pck");
                GD.Print($"[MetaCompiler] 👑 نجاح إنتاج وتجميع الحزمة المشفرة للعبة المستقلة: {cleanGameTitle}");
            }
        }
    }
}
