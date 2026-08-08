// احفظ الملف بدقة باسم: src/core/OasisButterflyFairyCore.cs
using System;
using System.Collections.Concurrent;
using Godot;

namespace Oasis.Core.Creatures
{
    public enum FairyMoodState { Serene_Glow, Playful_Swarm, Protective_Shield, Cosmic_Slumber }

    public struct FairyAttributeProfile
    {
        public string FairyId { get; set; }
        public int KarmaHarmonyLevel { get; set; }
        public float LuminescenceIntensity { get; set; }
        public FairyMoodState CurrentMood { get; set; }
    }

    public sealed class OasisButterflyFairyCore
    {
        private readonly ConcurrentDictionary<string, FairyAttributeProfile> _activeFairyLegion = new ConcurrentDictionary<string, FairyAttributeProfile>();
        private readonly Random _proceduralSeedGenerator = new Random();

        /// <summary>
        /// استدعاء فيلق الفراشات (Spawn Fairy Companion):
        /// حقن كائنات الفراشات السحرية إجرائياً في البيئة الفانتازية وربط طاقتها بكرمة اللاعب [1، 2]
        /// </summary>
        public void SpawnFairyCompanion(string fairyId, int initialKarma)
        {
            var newFairy = new FairyAttributeProfile
            {
                FairyId = fairyId,
                KarmaHarmonyLevel = Math.Clamp(initialKarma, 0, 100),
                LuminescenceIntensity = 1.0f,
                CurrentMood = FairyMoodState.Serene_Glow
            };

            _activeFairyLegion.TryAdd(fairyId, newFairy);
            Console.WriteLine($"[FAIRY CORE] 🦋 تم استدعاء الفراشة السحرية [{fairyId}] المرتبطة بطاقتك الكرمية.");
        }

        /// <summary>
        /// حراسة شجرة الحياة والدورة السلوكية (Process Fairy Logic & Tree Protection):
        /// معالجة ميكانيكيات الطيران الفركتلي، وتفعيل دروع الحماية لشجرة الحياة ليلًا بناءً على التوقيت
        /// </summary>
        public void UpdateFairyBehavioralMatrix(string fairyId, bool isNightTime, Vector3 treeOfLifePosition)
        {
            if (!_activeFairyLegion.TryGetValue(fairyId, out var fairy)) return;

            // تحديث السلوك إجرائياً: إذا حل الليل تتحول الفراشات تلقائياً لنمط الدرع الحامي لشجرة الحياة
            if (isNightTime)
            {
                fairy.CurrentMood = FairyMoodState.Protective_Shield;
                fairy.LuminescenceIntensity = 2.5f; // مضاعفة التوهج لإضاءة الغابات الفانتازية
                
                // حساب ميكانيكية الطيران الدائري المحيط بجذع شجرة الحياة (Orbital Swarm Navigation)
                float orbitRadius = 5.0f;
                double angle = _proceduralSeedGenerator.NextDouble() * Math.PI * 2;
                Vector3 swarmPosition = new Vector3(
                    treeOfLifePosition.X + (float)Math.Cos(angle) * orbitRadius,
                    treeOfLifePosition.Y,
                    treeOfLifePosition.Z + (float)Math.Sin(angle) * orbitRadius
                );
            }
            else
            {
                fairy.CurrentMood = _proceduralSeedGenerator.Next(0, 2) == 0 ? FairyMoodState.Serene_Glow : FairyMoodState.Playful_Swarm;
                fairy.LuminescenceIntensity = 1.0f;
            }

            _activeFairyLegion[fairyId] = fairy;
        }

        public bool TryGetFairyProfile(string fairyId, out FairyAttributeProfile profile)
        {
            return _activeFairyLegion.TryGetValue(fairyId, out profile);
        }
    }
}
