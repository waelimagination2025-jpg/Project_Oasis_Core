using Godot;
using System;
using System.IO;
using System.Text;

namespace Oasis.EnterpriseFactory
{
    public partial class InfiniteGameGenerator : Node
    {
        [Signal] public delegate void StandaloneGameCompiledEventHandler(string title, string cloudUrl);
        private readonly string _encryptionKey = Oasis.Core.Security.OasisCredentialProvider.GetSecret("ENCRYPTION_KEY") ?? System.Environment.GetEnvironmentVariable("OASIS_ENCRYPTION_KEY") ?? "secure_sovereign_oasis_key_2026_prod";

        public void CompileAndEncryptStandaloneGamePck(string cleanGameTitle, string sourceDir, string targetPckPath)
        {
            // Ø§Ø³ØªØ¯Ø¹Ø§Ø¡ Ù…Ø¬Ù…Ø¹ Ø§Ù„Ø­Ø²Ù… ÙˆØªØ´ÙÙŠØ± Ø§Ù„Ù€ PCK Ø¹Ø³ÙƒØ±ÙŠØ§Ù‹ Ù„Ù…Ù†Ø¹ Ø§Ù„Ù‡ÙƒØ± ÙˆØ§Ù„Ù‚Ø±ØµÙ†Ø© Ù„Ù„Ø§Ø¹Ø¨ÙŠÙ†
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
                GD.Print($"[MetaCompiler] ðŸ‘‘ Ù†Ø¬Ø§Ø­ Ø¥Ù†ØªØ§Ø¬ ÙˆØªØ¬Ù…ÙŠØ¹ Ø§Ù„Ø­Ø²Ù…Ø© Ø§Ù„Ù…Ø´ÙØ±Ø© Ù„Ù„Ø¹Ø¨Ø© Ø§Ù„Ù…Ø³ØªÙ‚Ù„Ø©: {cleanGameTitle}");
            }
        }
    }
}

