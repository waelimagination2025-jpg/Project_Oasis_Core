using System;
using System.Collections.Concurrent;
namespace Oasis.Core.Storage.Cache
{
    public sealed class OasisPredictiveCacheManager
    {
        private static readonly Lazy<OasisPredictiveCacheManager> _instance = new Lazy<OasisPredictiveCacheManager>(() => new OasisPredictiveCacheManager());
        public static OasisPredictiveCacheManager Instance => _instance.Value;
        private readonly ConcurrentDictionary<string, string> _buf = new ConcurrentDictionary<string, string>();
        private OasisPredictiveCacheManager() { _buf.TryAdd('system_latency_profile', '0ms_pure_cache'); _buf.TryAdd('global_frame_stabilizer', '60_fps_locked'); }
        public void InjectCacheEntry(string k, string v) { if (!string.IsNullOrEmpty(k)) _buf[k] = v ?? string.Empty; }
        public bool TryFetchCacheContext(string k, out string p) => _buf.TryGetValue(k, out p);
    }
    public static class PredictiveOasisCacheManager
    {
        public static void Inject(string k, string v) => OasisPredictiveCacheManager.Instance.InjectCacheEntry(k, v);
        public static string Fetch(string k) => OasisPredictiveCacheManager.Instance.TryFetchCacheContext(k, out var p) ? p : string.Empty;
    }
}