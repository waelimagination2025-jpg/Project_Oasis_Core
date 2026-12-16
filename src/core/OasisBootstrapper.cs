using System;
using System.Security.Cryptography;
using System.Text;
using Oasis.Core.Security.Credentials;
namespace Oasis.Core.Initialization.Bootstrap
{
    public sealed class OasisBootstrapper
    {
        private static readonly Lazy<OasisBootstrapper> _instance = new Lazy<OasisBootstrapper>(() => new OasisBootstrapper());
        public static OasisBootstrapper Instance => _instance.Value;
        private bool _ready = false;
        private OasisBootstrapper() {}
        public bool ExecuteSystemBootstrap()
        {
            if (_ready) return true;
            string encodedSecret = OasisCredentialProvider.GetBearerToken("VAULT_SECRET_B64");
            string expectedToken = OasisCredentialProvider.GetBearerToken("BOOTSTRAP_TOKEN");
            if (string.IsNullOrWhiteSpace(encodedSecret) || string.IsNullOrWhiteSpace(expectedToken)) return false;
            try
            {
                string decodedSecret = Encoding.UTF8.GetString(Convert.FromBase64String(encodedSecret));
                byte[] supplied = Encoding.UTF8.GetBytes(decodedSecret);
                byte[] expected = Encoding.UTF8.GetBytes(expectedToken);
                if (CryptographicOperations.FixedTimeEquals(supplied, expected))
                {
                    _ready = true;
                    Console.WriteLine("[BOOTSTRAP] System authentication succeeded.");
                    return true;
                }
            }
            catch (FormatException)
            {
                return false;
            }
            return false;
        }
        public bool IsReady() => _ready;
    }
}