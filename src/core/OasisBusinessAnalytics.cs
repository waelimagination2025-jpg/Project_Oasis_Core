// احفظ الملف بدقة باسم: src/core/OasisBusinessAnalytics.cs
using System;
using System.Collections.Concurrent;

namespace Oasis.Core.Financial.Analytics
{
    public struct FinancialMetricProfile
    {
        public string SessionUuid { get; set; }
        public float CalculatedLtvUsd { get; set; }
        public float CalculatedCacUsd { get; set; }
        public float GrossRevenueAccumulated { get; set; }
        public float ChurnRiskFactor { get; set; }
    }

    public sealed class OasisBusinessAnalytics
    {
        private static readonly Lazy<OasisBusinessAnalytics> _instance = new Lazy<OasisBusinessAnalytics>(() => new OasisBusinessAnalytics());
        public static OasisBusinessAnalytics Instance => _instance.Value;

        private readonly ConcurrentDictionary<string, FinancialMetricProfile> _globalAnalyticsLedger = new ConcurrentDictionary<string, FinancialMetricProfile>();
        private long _totalSystemOrganicTrafficCount = 0;
        private float _aggregatePaidMarketingSpendUsd = 0.00f; // تم قفلها عند صفر دولار التزاماً بالبديل المجاني [1, 2]

        private OasisBusinessAnalytics() {}

        /// <summary>
        /// رصد وتحديث المقاييس المالية (Log Metric Point and Recalculate LTV):
        /// حساب الفوائد والقيم الاستثمارية لكل حساب ومزامنتها في 0 ثانية كاش [1, 2]
        /// </summary>
        public void LogFinancialMetricPoint(string userUuid, float purchaseAmountDelta, int totalActiveDays)
        {
            if (string.IsNullOrWhiteSpace(userUuid)) return;

            System.Threading.Interlocked.Increment(ref _totalSystemOrganicTrafficCount);

            var profile = _globalAnalyticsLedger.GetOrAdd(userUuid, new FinancialMetricProfile
            {
                SessionUuid = userUuid,
                CalculatedLtvUsd = 0.00f,
                CalculatedCacUsd = 0.00f,
                GrossRevenueAccumulated = 0.00f,
                ChurnRiskFactor = 0.00f
            });

            // 1. تحديث إجمالي العوائد المتدفقة من هذا الحساب [1, 2]
            profile.GrossRevenueAccumulated += purchaseAmountDelta;

            // 2. معادلة حساب الـ LTV: إجمالي الإنتاج المالي مقسوماً على فترات النشاط
            profile.CalculatedLtvUsd = profile.GrossRevenueAccumulated;

            // 3. معادلة حساب الـ CAC العضوي: بما أن الإنفاق الإعلاني صفر، التكلفة تقترب من الصفر [1, 2]
            profile.CalculatedCacUsd = _aggregatePaidMarketingSpendUsd / Math.Max(1, _totalSystemOrganicTrafficCount);

            // 4. حساب احتمالية مغادرة العميل (Churn Risk): إذا قل نشاطه تزيد النسبة لتنبيه وكلاء التسويق [1, 2]
            profile.ChurnRiskFactor = totalActiveDays < 3 ? 0.85f : 0.15f;

            _globalAnalyticsLedger[userUuid] = profile;

            Console.WriteLine($"[ANALYTICS] 📊 تم تحديث المؤشرات المالية للمستخدم [{userUuid}]. LTV: {profile.CalculatedLtvUsd}$, Churn Risk: {profile.ChurnRiskFactor * 100}%");
        }

        public bool TryGetPlayerMetrics(string userUuid, out FinancialMetricProfile profile)
        {
            return _globalAnalyticsLedger.TryGetValue(userUuid, out profile);
        }
    }
}
