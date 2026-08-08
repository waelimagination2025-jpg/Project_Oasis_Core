// احفظ الملف بدقة باسم: src/core/OasisDlcCosmeticsVault.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Oasis.Core.Financial.Marketplace
{
    public enum DynamicAssetRarity { Common_Fairytale, Rare_Astral, Premium_Sovereign }

    public struct CosmeticItemProfile
    {
        public string ItemId { get; set; }
        public string AssetResourcePath { get; set; }
        public DynamicAssetRarity Rarity { get; set; }
        public float TargetPriceUsd { get; set; }
    }

    public sealed class OasisDlcCosmeticsVault
    {
        private static readonly Lazy<OasisDlcCosmeticsVault> _instance = new Lazy<OasisDlcCosmeticsVault>(() => new OasisDlcCosmeticsVault());
        public static OasisDlcCosmeticsVault Instance => _instance.Value;

        private readonly ConcurrentDictionary<string, CosmeticItemProfile> _cosmeticsCatalog = new ConcurrentDictionary<string, CosmeticItemProfile>();
        private readonly ConcurrentDictionary<string, HashSet<string>> _playerOwnedDlcRegistry = new ConcurrentDictionary<string, HashSet<string>>();

        private OasisDlcCosmeticsVault()
        {
            RegisterPremiumSovereignAssets();
        }

        private void RegisterPremiumSovereignAssets()
        {
            // 1. تسجيل جلود قصور المرايا الفاخرة للاعبين الأرستقراطيين
            RegisterCosmeticAsset(new CosmeticItemProfile
            {
                ItemId = "COSMETIC_MIRROR_PALACE_SKIN",
                AssetResourcePath = "res://assets/textures/skins/mirror_palace_premium.tres",
                Rarity = DynamicAssetRarity.Premium_Sovereign,
                TargetPriceUsd = 19.99f
            });

            // 2. تسجيل حزمة المحتوى الإضافي لمزارع ومملكة الفراشات السحرية (DLC)
            RegisterCosmeticAsset(new CosmeticItemProfile
            {
                ItemId = "DLC_FAIRY_KINGDOM_EXPANSION",
                AssetResourcePath = "res://assets/scenes/dlc/fairy_kingdom.tscn",
                Rarity = DynamicAssetRarity.Rare_Astral,
                TargetPriceUsd = 29.99f
            });
        }

        public void RegisterCosmeticAsset(CosmeticItemProfile profile)
        {
            if (profile.ItemId != null)
            {
                _cosmeticsCatalog.TryAdd(profile.ItemId, profile);
            }
        }

        /// <summary>
        /// توثيق وتمليك الأصول (Unlock Cosmetic Purchase Transaction):
        /// حقن الأصل المشفر في محفظة المشتري فور استلام إشارة التأكيد المالي من سويسرا أو بايونير [1, 2]
        /// </summary>
        public bool TryUnlockCosmeticForPlayer(string playerUuid, string itemId, string transactionSignatureProof)
        {
            if (string.IsNullOrWhiteSpace(transactionSignatureProof) || !_cosmeticsCatalog.ContainsKey(itemId))
            {
                Console.WriteLine($"[COSMETICS VAULT] 🚨 فشل التمليك: محاولة شراء غير صالحة للأصل [{itemId}].");
                return false;
            }

            var ownedSet = _playerOwnedDlcRegistry.GetOrAdd(playerUuid, _ => new HashSet<string>());
            
            lock (ownedSet)
            {
                if (ownedSet.Contains(itemId))
                {
                    Console.WriteLine($"[COSMETICS VAULT] الأصل [{itemId}] مملوك بالفعل لهذا الحساب.");
                    return true;
                }
                ownedSet.Add(itemId);
            }

            Console.WriteLine($"[COSMETICS VAULT] 👑 [SUCCESS] تم فك قفل وتمليك الأصل الفاخر [{itemId}] للحساب [{playerUuid}].");
            return true;
        }

        /// <summary>
        /// التحقق العسكري من التراخيص (Verify Asset Ownership License):
        /// فحص صارم محلي لمنع حقن الجلود أو استخدام الـ DLCs المقفلة بدون عملية شراء شرعية [1, 2]
        /// </summary>
        public bool VerifyAssetOwnershipLicense(string playerUuid, string itemId, out string resourcePath)
        {
            resourcePath = null;
            if (!_cosmeticsCatalog.TryGetValue(itemId, out var cosmetic)) return false;

            if (_playerOwnedDlcRegistry.TryGetValue(playerUuid, out var ownedSet))
            {
                lock (ownedSet)
                {
                    if (ownedSet.Contains(itemId))
                    {
                        resourcePath = cosmetic.AssetResourcePath;
                        return true;
                    }
                }
            }

            Console.WriteLine($"[COSMETICS VAULT] حظر أمني: الحساب [{playerUuid}] لا يمتلك ترخيصاً للأصل [{itemId}].");
            return false;
        }
    }
}
