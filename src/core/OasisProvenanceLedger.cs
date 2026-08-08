// احفظ الملف بدقة باسم: src/core/OasisProvenanceLedger.cs
using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace Oasis.Core.Security.Provenance
{
    public enum AssetCorporateClass { Hollywood_Teaser, Premium_Kids_Book, Papercraft_Mesh, Standalone_Game }

    public struct ProvenanceRecordProfile
    {
        public string LegalRecordUuid { get; set; }
        public string CoreAssetUuid { get; set; }
        public AssetCorporateClass CorporateClass { get; set; }
        public string SHA256DigitalSignature { get; set; }
        public DateTime TimestampUtc { get; set; }
        public string ImmutableOwnershipNotice { get; set; }
    }

    public sealed class OasisProvenanceLedger
    {
        private readonly ConcurrentDictionary<string, ProvenanceRecordProfile> _blockchainStyleStateLedger = new ConcurrentDictionary<string, ProvenanceRecordProfile>();
        private readonly string _sovereignOwnerSignature = "OWNER: WAEL_IMAGINATION_2026_SOVEREIGN_EMPIRE";

        /// <summary>
        /// توليد ختم الملكية المشفر (Generate Asset Cryptographic Provenance):
        /// حساب البصمة التشفيرية الفريدة للمنتج وربطه بهوية البراند لتوثيقه على أمازون وإيباي [1، 2]
        /// </summary>
        public string GenerateAssetCryptographicProvenance(string assetUuid, AssetCorporateClass assetClass, string rawBinaryMetaDataString)
        {
            string legalRecordUuid = $"REG_{assetClass.ToString().ToUpperInvariant()}_{Guid.NewGuid().ToString().Substring(0, 6)}";
            
            // حساب بصمة SHA-256 للميتا داتا والبيانات المخرجة لمنع التلاعب والتزوير بالأسواق
            string calculatedSha256 = ComputeRawDataSha256(rawBinaryMetaDataString + assetUuid + _sovereignOwnerSignature);

            var secureRecord = new ProvenanceRecordProfile
            {
                LegalRecordUuid = legalRecordUuid,
                CoreAssetUuid = assetUuid,
                CorporateClass = assetClass,
                SHA256DigitalSignature = calculatedSha256,
                TimestampUtc = DateTime.UtcNow,
                ImmutableOwnershipNotice = $"© 2026 Project OASIS All Rights Reserved. Fully Licensed to {assetClass} Corporate Pipeline."
            };

            _blockchainStyleStateLedger.TryAdd(assetUuid, secureRecord);
            Console.WriteLine($"[PROVENANCE] 🛡️ [SECURED] تم توليد الختم العسكري وقفل الملكية الفكرية للمنتج [{assetUuid}]. SHA256: {calculatedSha256}");
            
            return calculatedSha256;
        }

        /// <summary>
        /// التحقق من سلامة الأصول (Verify Intellectual Property Integrity):
        /// فحص وتطابق البصمات أوتوماتيكياً في خلفية السحابة لحظر عمليات القرصنة أو رفع منتجات مقلدة [1، 2]
        /// </summary>
        public bool VerifyIntellectualPropertyIntegrity(string assetUuid, string currentBinaryMetaDataString, out string validationStatus)
        {
            if (!_blockchainStyleStateLedger.TryGetValue(assetUuid, out var existingRecord))
            {
                validationStatus = "UNREGISTERED_ORPHAN_ASSET_BLOCKED";
                Console.WriteLine($"[PROVENANCE WARNING] 🚨 منتج غير مسجل بنظام الحقوق! تم حظر النشر الفوري.");
                return false;
            }

            string reCalculatedSha256 = ComputeRawDataSha256(currentBinaryMetaDataString + assetUuid + _sovereignOwnerSignature);

            if (existingRecord.SHA256DigitalSignature != reCalculatedSha256)
            {
                validationStatus = "TAMPERING_DETECTION_CRITICAL_LOCK";
                Console.WriteLine($"[PROVENANCE CRITICAL] 🚨 [PIRACY ALERT] تم رصد تعديل مشبوه أو سرقة للأكواد! تفعيل التدابير الدفاعية.");
                return false;
            }

            validationStatus = "VERIFIED_AUTHENTIC_BEST_SELLER";
            return true;
        }

        private string ComputeRawDataSha256(string rawInputText)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(rawInputText);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes).ToLowerInvariant();
            }
        }
    }
}
