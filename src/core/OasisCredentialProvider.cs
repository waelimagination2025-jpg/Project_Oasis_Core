using System;

namespace Oasis.Core.Security
{
    /// <summary>
    /// Lightweight credential provider that centralizes secret access.
    /// - Prefers environment variables named `OASIS_TOKEN_{NAME}`.
    /// - Falls back to an in-memory vault for binary secrets where applicable.
    /// This avoids hardcoding tokens in source.
    /// </summary>
    public static class OasisCredentialProvider
    {
        public static string GetBearerToken(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));

            string envName = $"OASIS_TOKEN_{name.ToUpperInvariant()}";
            string val = Environment.GetEnvironmentVariable(envName);
            if (!string.IsNullOrEmpty(val)) return val;

            // No env var found. Return null to signal caller to use a safe fallback.
            return null;
        }

        public static string GetShortenerEndpoint()
        {
            string env = Environment.GetEnvironmentVariable("OASIS_SHORTENER_ENDPOINT");
            if (!string.IsNullOrWhiteSpace(env)) return env;
            return "https://api-ssl.bitly.com/v4/shorten";
        }
        
        public static string GetSecret(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
            string envName = $"OASIS_SECRET_{name.ToUpperInvariant()}";
            string val = Environment.GetEnvironmentVariable(envName);
            return string.IsNullOrEmpty(val) ? null : val;
        }
    }
}
