using System;
using System.Runtime.CompilerServices;
using System.Text;
using Oasis.Core.Security;

namespace Oasis.Core.Bootstrap
{
    public static class OasisBootstrapper
    {
        [ModuleInitializer]
        public static void Init()
        {
            try
            {
                string b64 = Environment.GetEnvironmentVariable("OASIS_VAULT_SECRET_B64");
                if (!string.IsNullOrWhiteSpace(b64))
                {
                    byte[] raw = Convert.FromBase64String(b64);
                    OasisSecretVault.Instance.InjectAuthoritativeSecret(raw, "SOVEREIGN_SYSTEM_BOOTSTRAP_VALID_2026");
                }
            }
            catch (Exception ex)
            {
                // Do not crash startup for lack of secrets; log for operator visibility
                Console.WriteLine($"[OasisBootstrapper] Failed to inject secrets: {ex.Message}");
            }
        }
    }
}
