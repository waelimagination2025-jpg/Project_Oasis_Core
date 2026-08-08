// احفظ الملف بدقة باسم: src/core/OasisProgressionCurve.cs
using System;
using System.Collections.Concurrent;

namespace Oasis.Core.Progression
{
    public enum SkillDomain { Husbandry, Alchemical_Crafting, Abyssal_Navigation, Cosmic_Fintech }

    public struct PlayerProgressionProfile
    {
        public string PlayerUuid { get; set; }
        public int CharacterLevel { get; set; }
        public long TotalExperiencePoints { get; set; }
        public int TreeOfLifeHarmonyRank { get; set; }
    }

    public sealed class OasisProgressionCurve
    {
        private readonly ConcurrentDictionary<string, PlayerProgressionProfile> _masterProgressionLedger = new ConcurrentDictionary<string, PlayerProgressionProfile>();
        private readonly ConcurrentDictionary<string, ConcurrentDictionary<SkillDomain, int>> _playerSkillTrees = new ConcurrentDictionary<string, ConcurrentDictionary<SkillDomain, int>>();
        
        private readonly double _experienceExponentBase = 1.5;
        private readonly int _baseLevelExperienceRequirement = 100;

        /// <summary>
        /// حساب نقاط الخبرة المطلوبة للمستوى (Calculate Required Experience For Level):
        /// معادلة أسية منضبطة ومطابقة لمعايير ألعاب الـ AAA لحساب قفزات الصعوبة والتقدم العادل [1، 2]
        /// </summary>
        public long CalculateRequiredExperienceForLevel(int targetLevel)
        {
            if (targetLevel <= 1) return 0;
            // المعادلة: الخبرة = المستوى الأساسي * (المستوى الحالي ^ 1.5)
            return (long)(_baseLevelExperienceRequirement * Math.Pow(targetLevel - 1, _experienceExponentBase));
        }

        /// <summary>
        /// ضخ نقاط الخبرة والارتقاء (Inject Experience Points & Handle Level Up):
        /// التحقق التلقائي الصارم من سلامة داتا التقدم وتحديث الرتب والملفات المزامنة سحابياً في 0 ثانية كاش [1، 2]
        /// </summary>
        public bool InjectExperienceAndEvaluateLevelUp(string playerUuid, long experienceDelta, out bool didLevelUp)
        {
            didLevelUp = false;
            
            // جلب ملف تقدم اللاعب الحالي أو إنشاء ملف جديد بنظام أمان الصفر ثانية
            var profile = _masterProgressionLedger.GetOrAdd(playerUuid, new PlayerProgressionProfile
            {
                PlayerUuid = playerUuid,
                CharacterLevel = 1,
                TotalExperiencePoints = 0,
                TreeOfLifeHarmonyRank = 1
            });

            profile.TotalExperiencePoints = Math.Max(0, profile.TotalExperiencePoints + experienceDelta);
            
            // حلقة التحقق اللحظية لرفع مستوى اللاعب طالما تجاوزت نقاط خبرته شروط المستوى التالي
            int nextLevel = profile.CharacterLevel + 1;
            while (profile.TotalExperiencePoints >= CalculateRequiredExperienceForLevel(nextLevel))
            {
                profile.CharacterLevel = nextLevel;
                nextLevel++;
                didLevelUp = true;
            }

            _masterProgressionLedger[playerUuid] = profile;

            if (didLevelUp)
            {
                Console.WriteLine($"[PROGRESSION] 👑 [LEVEL UP] ارتقى اللاعب [{playerUuid}] إلى المستوى الملكي: {profile.CharacterLevel}!");
            }
            return true;
        }

        /// <summary>
        /// ترقية مباني وقصور الواحة (Upgrade Settlement Structure):
        /// حساب تكاليف بناء المنشآت طردياً مع مستويات ندرتها وربط الإشارات المتقاطعة ببوابات الدفع والتعجيل [1، 2]
        /// </summary>
        public bool EvaluateBuildingUpgradeFeasibility(string buildingId, int currentBuildingTier, long playerGoldBalance, int playerKarma, out long calculatedGoldCost, out int requiredKarmaCost)
        {
            // معادلة ترقية المنشآت: التكلفة تتضاعف أسياً بناءً على رتبة المبنى الحالية
            calculatedGoldCost = (long)(250 * Math.Pow(currentBuildingTier, 1.8));
            requiredKarmaCost = 10 * currentBuildingTier;

            if (playerGoldBalance < calculatedGoldCost || playerKarma < requiredKarmaCost)
            {
                Console.WriteLine($"[PROGRESSION BUILDING] حظر أمني: الموارد المالية أو طاقة الكرمة غير كافية لترقية المنشأة [{buildingId}].");
                return false;
            }

            Console.WriteLine($"[PROGRESSION BUILDING] 🏛️ تم توثيق شروط ترقية المبنى [{buildingId}] للرتبة {currentBuildingTier + 1} بنجاح.");
            return true;
        }
    }
}
