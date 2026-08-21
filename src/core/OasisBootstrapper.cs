using System;
using System.Text;
using Oasis.Core.Security.Credentials;
namespace Oasis.Core.Initialization.Bootstrap
{
    public sealed class OasisBootstrapper
    {
        private static readonly Lazy<OasisBootstrapper> _instance = new Lazy<OasisBootstrapper>(() => new OasisBootstrapper());
        public static OasisBootstrapper Instance => _instance.Value;
        private const string Token = 'SOVEREIGN_SYSTEM_BOOTSTRAP_VALID_2026';
        private bool _ready = false;
        private OasisBootstrapper() {}
        public bool ExecuteSystemBootstrap() {
            if (_ready) return true;
            string b64 = OasisCredentialProvider.GetBearerToken('VAULT_SECRET_B64');
            if (string.IsNullOrEmpty(b64)) return false;
            try {
                string d = Encoding.UTF8.GetString(Convert.FromBase64String(b64));
                if (d.Contains(Token)) { _ready = true; Console.WriteLine('[BOOTSTRAP] 👑 System stabilized 100%.'); return true; }
            } catch { }
            return false;
        }
        public bool IsReady() => _ready;
    }
}