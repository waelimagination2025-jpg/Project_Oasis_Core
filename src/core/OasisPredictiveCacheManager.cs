// احفظ الملف بدقة باسم: src/core/OasisPredictiveCacheManager.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Oasis.Core.Storage.Cache
{
    public enum CacheTier { L1_Immediate_Ram, L2_Local_Ledger }

    public struct CachedDataPacket
    {
        public string CacheKey { get; set; }
        public string RawDataPayloadBlob { get; set; }
        public DateTime TimestampUtc { get; set; }
        public int ReadHitCount { get; set; }
    }

    public sealed class OasisPredictiveCacheManager
    {
        private static readonly Lazy<OasisPredictiveCacheManager> _instance = new Lazy<OasisPredictiveCacheManager>(() => new OasisPredictiveCacheManager());
        public static OasisPredictiveCacheManager Instance => _instance.Value;

        private readonly ConcurrentDictionary<string, CachedDataPacket> _l1RamCacheBuffer = new ConcurrentDictionary<string, CachedDataPacket>();
        private readonly ConcurrentDictionary<string, int> _predictionWeightTracker = new ConcurrentDictionary<string, int>();
        
        private readonly int _maxCacheCapacity = 1000; // سقف حجم الكاش لمنع تسريب الذاكرة (Memory Leaks)

        private OasisPredictiveCacheManager() {}

        /// <summary>
        /// حقن داتا الكاش (Inject Dynamic Cache Entry):
        /// صب الحزم والبيانات الجارية داخل الرام L1 في أجزاء من الثانية ومنع ثقل المعالج [1، 2]
        /// </summary>
        public void InjectCacheEntry(string key, string dataPayload)
        {
            if (string.IsNullOrEmpty(key)) return;

            // آلية التقليم التلقائي (Sliding LFU Window): لو تجاوز الكاش السعة يتم طرد الأقل استخداماً لحفظ توازن الجهاز
            if (_l1RamCacheBuffer.Count >= _maxCacheCapacity)
            {
                EvictLeastFrequentlyUsedCachePacket();
            }

            var newPacket = new CachedDataPacket
            {
                CacheKey = key,
                RawDataPayloadBlob = dataPayload,
                TimestampUtc = DateTime.UtcNow,
                ReadHitCount = 1
            };

            _l1RamCacheBuffer.AddOrUpdate(key, newPacket, (k, oldPacket) => 
            {
                newPacket.ReadHitCount = oldPacket.ReadHitCount + 1;
                return newPacket;
            });
        }

        /// <summary>
        /// الاستدعاء التنبؤي الفوري (Fetch Predictive Cache Context):
        /// جلب البيانات في 0 ثانية وإعادة ترتيب أولويات الذاكرة بناءً على معدل القراءة [1، 2]
        /// </summary>
        public bool TryFetchCacheContext(string key, out string dataPayload)
        {
            dataPayload = null;
            if (string.IsNullOrEmpty(key)) return false;

            if (_l1RamCacheBuffer.TryGetValue(key, out var packet))
            {
                packet.ReadHitCount++;
                _l1RamCacheBuffer[key] = packet; // تحديث عداد النقرات بالخلفية
                
                _predictionWeightTracker.AddOrUpdate(key, 1, (k, currentWeight) => currentWeight + 1);

                dataPayload = packet.RawDataPayloadBlob;
                return true; // تم جلب الداتا بنجاح في 0 ثانية كاش
            }

            return false; // Cache Miss - يتم التوجه لقاعدة البيانات الـ SQLite
        }

        private void EvictLeastFrequentlyUsedCachePacket()
        {
            string lowestKey = null;
            int lowestHits = int.MaxValue;

            foreach (var item in _l1RamCacheBuffer)
            {
                if (item.Value.ReadHitCount < lowestHits)
                {
                    lowestHits = item.Value.ReadHitCount;
                    lowestKey = item.Key;
                }
            }

            if (lowestKey != null)
            {
                _l1RamCacheBuffer.TryRemove(lowestKey, out _);
                _predictionWeightTracker.TryRemove(lowestKey, out _);
            }
        }
    }
}
