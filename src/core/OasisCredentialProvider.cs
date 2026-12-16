using System;
namespace Oasis.Core.Security.Credentials
{
    public static class OasisCredentialProvider
    {
        public static string GetBearerToken(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return string.Empty;
            return Environment.GetEnvironmentVariable("OASIS_TOKEN_" + key.ToUpperInvariant()) ?? string.Empty;
        }

        public static string GetEnvironmentEndpoint(string endpoint, string fallback)
        {
            if (string.IsNullOrWhiteSpace(endpoint)) return fallback;
            return Environment.GetEnvironmentVariable("OASIS_ENDPOINT_" + endpoint.ToUpperInvariant()) ?? fallback;
        }
    }
}