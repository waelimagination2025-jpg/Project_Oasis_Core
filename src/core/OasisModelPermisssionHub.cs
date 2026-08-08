// احفظ الملف بدقة باسم: src/core/OasisModelPermissionHub.cs
using System;
using System.Collections.Concurrent;

namespace Oasis.Core.AI.Security
{
    public enum ModelCapabilityTier { Text_Inference, Audio_Symphony, High_Res_Render }

    public struct ModelPermissionProfile
    {
        public string ModelNameId { get; set; }
        public ModelCapabilityTier Capability { get; set; }
        public bool IsAccessAllowed { get; set; }
        public float TokenCostLimitUsd { get; set; }
        public float CurrentAccumulatedCostUsd { get; set; }
    }

    public sealed class OasisModelPermissionHub
    {
        private static readonly Lazy<OasisModelPermissionHub> _instance = new Lazy<OasisModelPermissionHub>(() => new OasisModelPermissionHub());
        public static OasisModelPermissionHub Instance => _instance.Value;

        private readonly ConcurrentDictionary<string, ModelPermissionProfile> _globalModelAclRegistry = new ConcurrentDictionary<string, ModelPermissionProfile>();
        private bool _systemOperational = false;

        private OasisModelPermissionHub()
        {
            InitializeSovereignModelAccessControl();
        }

        private void InitializeSovereignModelAccessControl()
        {
            // 1. تسجيل صلاحيات نموذج النصوص الفاخر (DeepSeek-V3 Free Tier)
            RegisterModelProfile(new ModelPermissionProfile
            {
                ModelNameId = "deepseek/deepseek-chat:free",
                Capability = ModelCapabilityTier.Text_Inference,
                IsAccessAllowed = true,
                TokenCostLimitUsd = 0.00f, // مجاني تماماً وصفر فواتير
                CurrentAccumulatedCostUsd = 0.00f
            });

            // 2. تسجيل صلاحيات نموذج الجرافيكس والريندر (Stable Diffusion 3)
            RegisterModelProfile(new ModelPermissionProfile
            {
                ModelNameId = "stability-ai/stable-diffusion-3:free",
                Capability = ModelCapabilityTier.High_Res_Render,
                IsAccessAllowed = true,
                TokenCostLimitUsd = 10.00f, // سقف حماية تجريبي
                CurrentAccumulatedCostUsd = 0.00f
            });

            _systemOperational = true;
            Console.WriteLine("[PERMISSION HUB] 🏛️ تم تشغيل حاكم صلاحيات النماذج وبوابات حصص الاستهلاك بنجاح.");
        }

        public void RegisterModelProfile(ModelPermissionProfile profile)
        {
            if (profile.ModelNameId != null)
            {
                _globalModelAclRegistry.TryAdd(profile.ModelNameId, profile);
            }
        }

        /// <summary>
        /// فحص وتفويض العمليات (Verify and Deduct Inference Budget):
        /// التحقق التلقائي الصارم من ميزانية الوكيل المحددة بالسكربت الماستر وحظر عمليات التوليد الفجائية [1، 2]
        /// </summary>
        public bool VerifyAndDeductInferenceBudget(string modelNameId, ModelCapabilityTier requiredTier, float estimatedCallCostUsd)
        {
            if (!_systemOperational) return false;

            if (!_globalModelAclRegistry.TryGetValue(modelNameId, out var model))
            {
                Console.WriteLine($"[PERMISSION HUB] 🚨 حظر أمني: النموذج المستهدف [{modelNameId}] غير مسجل أو غير مصرح له بالعمل.");
                return false;
            }

            // فحص الصلاحيات ومطابقة القدرات الفنية المطلوبة بالملف لحظر الـ Bypass [1، 2]
            if (!model.IsAccessAllowed || model.Capability != requiredTier)
            {
                Console.WriteLine($"[PERMISSION HUB] تم رفض الطلب: الموديل [{modelNameId}] لا يمتلك صلاحيات الوصول لـ {requiredTier}.");
                return false;
            }

            // قفل الأمان المالي للحسابات المجانية والمدفوعة: منع استهلاك الـ Tokens في حال تجاوز الميزانية المحددة
            if (model.TokenCostLimitUsd > 0.00f && (model.CurrentAccumulatedCostUsd + estimatedCallCostUsd) > model.TokenCostLimitUsd)
            {
                Console.WriteLine($"[PERMISSION HUB] 🛑 [BUDGET EXCEEDED] تم تفعيل زر الحماية الصامت! الموديل [{modelNameId}] استهلك كامل حصته المالية الليلة.");
                return false;
            }

            // تحديث سجل الاستهلاك التراكمي وتصفير كاش الرام والمزامنة الفورية [1، 2]
            model.CurrentAccumulatedCostUsd += estimatedCallCostUsd;
            _globalModelAclRegistry[modelNameId] = model;

            Console.WriteLine($"[PERMISSION HUB] 🚀 [AUTHORIZED] تفويض آمن للموديل [{modelNameId}] لمعالجة عملية الاستدلال الحالية.");
            return true;
        }

        public void ResetAllAccumulatedCosts()
        {
            foreach (var key in _globalModelAclRegistry.Keys)
            {
                if (_globalModelAclRegistry.TryGetValue(key, out var model))
                {
                    model.CurrentAccumulatedCostUsd = 0.00f;
                    _globalModelAclRegistry[key] = model;
                }
            }
            Console.WriteLine("[PERMISSION HUB] 🔄 تم تصفير سجلات الاستهلاك المالي التراكمية لبدء باقة إنتاجية جديدة.");
        }
    }
}
