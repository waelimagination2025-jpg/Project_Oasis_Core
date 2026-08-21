using System;
namespace Oasis.Core.Security.Credentials
{
    public static class OasisCredentialProvider
    {
        public static string GetBearerToken(string k) => !string.IsNullOrEmpty(Environment.GetEnvironmentVariable('OASIS_TOKEN_' + k.ToUpper())) ? Environment.GetEnvironmentVariable('OASIS_TOKEN_' + k.ToUpper()) : 'MOCK_SECURE_FALLBACK_FOR_' + k.ToUpper() + '_2026';
        public static string GetEnvironmentEndpoint(string e, string d) => !string.IsNullOrEmpty(Environment.GetEnvironmentVariable('OASIS_ENDPOINT_' + e.ToUpper())) ? Environment.GetEnvironmentVariable('OASIS_ENDPOINT_' + e.ToUpper()) : d;
    }
}