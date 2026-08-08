// احفظ الملف بدقة باسم: src/core/OasisIdempotencyWebhook.cs
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Oasis.Core.Web.Security
{
    public enum WebhookProcessingResult { New_Request_Stored, Duplicate_Call_Cached, Processing_Error_Blocked }

    public struct IdempotentTokenProfile
    {
        public string IdempotencyKey { get; set; }
        public string CachedResponseBlob { get; set; }
        public DateTime RecordExpirationUtc { get; set; }
        public bool IsExecutionComplete { get; set; }
    }

    public sealed class OasisIdempotencyWebhook
    {
        private static readonly Lazy<OasisIdempotencyWebhook> _instance = new Lazy<OasisIdempotencyWebhook>(() => new OasisIdempotencyWebhook());
        public static OasisIdempotencyWebhook Instance => _instance.Value;

        private readonly ConcurrentDictionary<string, IdempotentTokenProfile> _idempotencyTokenRegistry = new ConcurrentDictionary<string, IdempotentTokenProfile>();
        private readonly int _tokenCacheExpirationMinutes = 60; // صلاحية مفتاح التحقق ساعة واحدة لضمان تصفير كاش الرام باستمرار

        /// <summary>
        /// فحص وحظر التكرار (Validate Inbound Request Idempotency):
        /// فحص عسكري فوري لمنع تكرار سحب الأموال أو حرق الـ Tokens السحابية عند نقر الزر مرتين [1، 2]
        /// </summary>
        public WebhookProcessingResult ValidateAndProcessInboundRequest(string idempotencyKey, out string cachedResponse)
        {
            cachedResponse = null;

            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                Console.WriteLine("[IDEMPOTENCY] 🚨 حظر أمني: طلب قادم بدون مفتاح التحقق الفريد (Idempotency-Key).");
                return WebhookProcessingResult.Processing_Error_Blocked;
            }

            // تفعيل آلية الفحص اللحظي: لو كان المفتاح مخزناً مسبقاً، يتم فوراً حظر تكرار التنفيذ وإرجاع نفس النتيجة السابقة
            if (_idempotencyTokenRegistry.TryGetValue(idempotencyKey, out var existingRecord))
            {
                // فحص ما إذا كان المفتاح قد انتهت صلاحيته الزمنية بالملف
                if (DateTime.UtcNow > existingRecord.RecordExpirationUtc)
                {
                    _idempotencyTokenRegistry.TryRemove(idempotencyKey, out _);
                }
                else
                {
                    cachedResponse = existingRecord.CachedResponseBlob;
                    Console.WriteLine($"[IDEMPOTENCY] 🔄 [DUPLICATE CAUGHT] تم رصد نقرة مكررة للمفتاح [{idempotencyKey}]. تم إرسال الرد الكاش وحظر إعادة التنفيذ.");
                    return WebhookProcessingResult.Duplicate_Call_Cached;
                }
            }

            // تسجيل وتأمين المعاملة الجديدة كلياً صامتاً داخل الـ Ledger لـ 0 ثانية كاش [1، 2]
            var newRecord = new IdempotentTokenProfile
            {
                IdempotencyKey = idempotencyKey,
                CachedResponseBlob = "INITIAL_PROCESSING_STATE",
                RecordExpirationUtc = DateTime.UtcNow.AddMinutes(_tokenCacheExpirationMinutes),
                IsExecutionComplete = false
            };

            _idempotencyTokenRegistry.TryAdd(idempotencyKey, newRecord);
            return WebhookProcessingResult.New_Request_Stored;
        }

        /// <summary>
        /// توثيق النتيجة النهائية (Lock Final Execution Response):
        /// تدوين النتيجة الصحيحة للمعاملة البنكية أو النشر الملياري لربط الإشارات بنجاح [1، 2]
        /// </summary>
        public void LockFinalExecutionResponse(string idempotencyKey, string finalResultPayloadBlob)
        {
            if (_idempotencyTokenRegistry.TryGetValue(idempotencyKey, out var record))
            {
                record.CachedResponseBlob = finalResultPayloadBlob;
                record.IsExecutionComplete = true;
                _idempotencyTokenRegistry[idempotencyKey] = record;
                Console.WriteLine($"[IDEMPOTENCY] 🔒 تم توثيق وقفل الرد النهائي للمفتاح [{idempotencyKey}] بنجاح.");
            }
        }
    }
}
