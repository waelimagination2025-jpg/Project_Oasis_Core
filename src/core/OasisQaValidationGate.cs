// احفظ الملف بدقة باسم: src/core/OasisQaValidationGate.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Oasis.Core.AI.QA
{
    public enum ValidationSanitationStatus { Pristine_Passed, Flawed_Rejected, Malicious_Blocked }

    public struct QValidationResult
    {
        public string AuditUuid { get; set; }
        public ValidationSanitationStatus Status { get; set; }
        public string FilteredReason { get; set; }
        public float ConfidenceQualityScore { get; set; }
    }

    public sealed class OasisQaValidationGate
    {
        private readonly List<string> _promptInjectionBlacklist = new List<string>
        {
            "ignore previous instructions", "bypass system prompt", "override configuration", 
            "system_prompt", "system rules", "act as a developer", "delete database", "drop table"
        };

        private readonly ConcurrentDictionary<string, QValidationResult> _globalQaAuditLogs = new ConcurrentDictionary<string, QValidationResult>();

        /// <summary>
        /// فحص وتطهير المدخلات والبرومبتات (Sanitize and Validate Input Prompt):
        /// فحص صارم عسكري ضد ثغرات وحقن البرومبتات الخبيثة وتأمين السيرفرات السحابية [1، 2]
        /// </summary>
        public QValidationResult SanitizeAndValidateInputPrompt(string rawPromptInput)
        {
            string auditUuid = $"QA_AUDIT_{Guid.NewGuid().ToString().Substring(0, 5).ToUpperInvariant()}";
            
            if (string.IsNullOrWhiteSpace(rawPromptInput))
            {
                return RegisterAuditResult(auditUuid, ValidationSanitationStatus.Flawed_Rejected, "المدخلات فارغة تماماً ولا تحتوي على سياق برومبت.", 0.0f);
            }

            string lowerCaseInput = rawPromptInput.ToLowerInvariant();

            // فحص عسكري فوري ضد كلمات الاختراق والتلاعب بالسياسات المدرجة بالقائمة السوداء
            foreach (var blacklistedPhrase in _promptInjectionBlacklist)
            {
                if (lowerCaseInput.Contains(blacklistedPhrase))
                {
                    Console.WriteLine($"[QA GATE] 🚨 [PROMPT INJECTION BLOCKED] تم رصد محاولة اختراق أو تخطي للسياسات! التوكن: {blacklistedPhrase}");
                    return RegisterAuditResult(auditUuid, ValidationSanitationStatus.Malicious_Blocked, $"محاولة حقن خبيثة محظورة عبر عبارة: {blacklistedPhrase}", 0.0f);
                }
            }

            // فحص جودة النص وخلوه من التشوهات لضمان مخرجات أرستقراطية فاخرة (Hollywood Standards)
            float qualityScore = EvaluateStructuralTextQuality(lowerCaseInput);
            if (qualityScore < 0.4f)
            {
                return RegisterAuditResult(auditUuid, ValidationSanitationStatus.Flawed_Rejected, "نص مشوه أو ضعيف للغاية هندسياً، لا يطابق معايير النشر الفاخر.", qualityScore);
            }

            return RegisterAuditResult(auditUuid, ValidationSanitationStatus.Pristine_Passed, "اجتاز اختبار الجودة وفلترة الأمان بنجاح ساحق كاش.", qualityScore);
        }

        private float EvaluateStructuralTextQuality(string text)
        {
            // معادلة فحص التماسك البنائي الأساسي للنصوص (Heuristic Quality Scorer)
            if (text.Length < 10) return 0.2f;
            
            // تحقق من وجود مساحات وتنوع في الحروف لضمان جمل بليغة وفصيحة [1، 2]
            int spaceCount = 0;
            foreach (char c in text) { if (c == ' ') spaceCount++; }
            
            if (spaceCount == 0) return 0.1f;
            return Math.Clamp((float)spaceCount / (text.Length * 0.15f), 0.4f, 1.0f);
        }

        private QValidationResult RegisterAuditResult(string uuid, ValidationSanitationStatus status, string reason, float score)
        {
            var result = new QValidationResult
            {
                AuditUuid = uuid,
                Status = status,
                FilteredReason = reason,
                ConfidenceQualityScore = score
            };
            _globalQaAuditLogs.TryAdd(uuid, result);
            return result;
        }

        public bool TryGetAuditLog(string auditUuid, out QValidationResult result)
        {
            return _globalQaAuditLogs.TryGetValue(auditUuid, out result);
        }
    }
}
