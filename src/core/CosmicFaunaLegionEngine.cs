// احفظ الملف بدقة وباسم فريد وغير مكرر: src/core/CosmicFaunaLegionEngine.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Godot;

namespace Oasis.Core.Simulation.Fauna
{
    public enum LegionTacticalState { Grazing_Cozy, Patrolling_Border, Under_Attack_Evade, Siege_Defend }
    public enum CreatureCombatClass { Astral_Wolf, Shadow_Panther, Healing_Stag }

    public struct FaunaLegionProfile
    {
        public string LegionUuid { get; set; }
        public CreatureCombatClass CreatureClass { get; set; }
        public int LegionSizeCount { get; set; }
        public Vector3 CurrentGlobalPosition { get; set; }
        public LegionTacticalState TacticalState { get; set; }
        public int LoyaltyBondScore { get; set; }
    }

    public sealed class CosmicFaunaLegionEngine
    {
        private static readonly Lazy<CosmicFaunaLegionEngine> _instance = new Lazy<CosmicFaunaLegionEngine>(() => new CosmicFaunaLegionEngine());
        public static CosmicFaunaLegionEngine Instance => _instance.Value;

        private readonly ConcurrentDictionary<string, FaunaLegionProfile> _activeFaunaLegions = new ConcurrentDictionary<string, FaunaLegionProfile>();
        private readonly Random _proceduralPathGenerator = new Random();

        private CosmicFaunaLegionEngine() {}

        /// <summary>
        /// استدعاء وحشد فيلق الكائنات (Mobilize New Fauna Legion):
        /// حشد وحقن فيالق الحيوانات المروضة إجرائياً في البيئة الفانتازية وربط ولائها باللاعب [1, 2]
        /// </summary>
        public void MobilizeNewFaunaLegion(string legionUuid, CreatureCombatClass combatClass, int size, Vector3 spawnPosition, int loyaltyScore)
        {
            var newLegion = new FaunaLegionProfile
            {
                LegionUuid = legionUuid.ToUpperInvariant(),
                CreatureClass = combatClass,
                LegionSizeCount = Math.Clamp(size, 1, 150), // سقف حماية لمنع انفجار كاش المعالج
                CurrentGlobalPosition = spawnPosition,
                TacticalState = LegionTacticalState.Grazing_Cozy,
                LoyaltyBondScore = Math.Clamp(loyaltyScore, 0, 100)
            };

            _activeFaunaLegions.TryAdd(legionUuid.ToUpperInvariant(), newLegion);
            Console.WriteLine($"[FAUNA LEGION] 🐺 تم حشد وتعبئة فيلق [{combatClass}] بالعدد [{size}] لحراسة حدود المملكة بنجاح.");
        }

        /// <summary>
        /// معالجة المناورات والـ Pathfinding (Process Dynamic Tactical Steering):
        /// حساب متجهات الحركة وتوجيه الجيوش التكتيكية ليلًا لحراسة المنشآت وشجرة الحياة في 0 ثانية لاغ [1, 2]
        /// </summary>
        public Vector3 ProcessDynamicTacticalSteering(string legionUuid, Vector3 threatSourcePosition, bool isNightAlarmActive, Vector3 treeOfLifeCorePosition)
        {
            if (!_activeFaunaLegions.TryGetValue(legionUuid.ToUpperInvariant(), out var legion))
            {
                return Vector3.Zero;
            }

            Vector3 computedTargetVelocity = Vector3.Zero;

            // خوارزمية التوجيه التكتيكي الذكي: إذا حل الليل وثارت الأخطار، تندفع الجيوش فوراً لحصار وحراسة شجرة الحياة
            if (isNightAlarmActive)
            {
                legion.TacticalState = LegionTacticalState.Siege_Defend;
                
                // متجّه الهروب أو الهجوم: حساب المسافة الجغرافية الفاصلة بين الفيلق ونواة القصر أو شجرة الحياة
                Vector3 directionalVectorToTree = treeOfLifeCorePosition - legion.CurrentGlobalPosition;
                computedTargetVelocity = directionalVectorToTree.Normalized() * 4.5f; // سرعة الاندفاع الدفاعي عالي الكفاءة
            }
            else
            {
                legion.TacticalState = LegionTacticalState.Grazing_Cozy;
                // محاكاة طواف تجوالي هادئ (Cozy Wandering Patrolling) حول بيئة المزارع الشبكية
                double randomAngle = _proceduralPathGenerator.NextDouble() * Math.PI * 2;
                computedTargetVelocity = new Vector3((float)Math.Cos(randomAngle), 0.0f, (float)Math.Sin(randomAngle)) * 1.2f;
            }

            // تحديث الإحداثيات الجغرافية للفيلق في قاعدة البيانات الفورية لـ 0 ثانية كاش [1, 2]
            legion.CurrentGlobalPosition += computedTargetVelocity;
            _activeFaunaLegions[legionUuid.ToUpperInvariant()] = legion;

            return legion.CurrentGlobalPosition;
        }

        public bool TryGetLegionSnapshot(string legionUuid, out FaunaLegionProfile profile)
        {
            return _activeFaunaLegions.TryGetValue(legionUuid.ToUpperInvariant(), out profile);
        }
    }
}
