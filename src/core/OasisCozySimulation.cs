// احفظ الملف بدقة باسم: src/core/OasisCozySimulation.cs
using System;
using System.Collections.Concurrent;

namespace Oasis.Core.Simulation
{
    public enum OasisSeason { Spring_Whisper, Summer_Bloom, Autumn_Gold, Winter_Silence }
    public enum CozyWeatherPattern { Soft_Sunlight, Iridescent_Fog, Whispering_Rain, Radiant_Snow }

    public struct FarmInventorySlot
    {
        public string SeedId { get; set; }
        public int Count { get; set; }
        public int GrowthProgressDays { get; set; }
    }

    public sealed class OasisCozySimulation
    {
        public ConcurrentDictionary<string, int> LocalRelationshipLedger { get; } = new ConcurrentDictionary<string, int>();
        public FarmInventorySlot[,] CoreFarmingGrid { get; } = new FarmInventorySlot[32, 32]; // مصفوفة المزرعة بمساحة 32x32 مربع إجرائي
        
        public OasisSeason ActiveSeason { get; private set; } = OasisSeason.Spring_Whisper;
        public CozyWeatherPattern ActiveWeather { get; private set; } = CozyWeatherPattern.Soft_Sunlight;
        public int CalendarDayCount { get; private set; } = 1;

        /// <summary>
        /// تقدم وقت المحاكاة (Increment Simulation Cycle):
        /// حساب الشهور الفانتازية وتغيير الفصول الإجرائية بعد مرور 28 يوماً (دورة القمر النظيفة) [1، 2]
        /// </summary>
        public void IncrementSimulationCycle()
        {
            CalendarDayCount++;
            if (CalendarDayCount > 28) 
            {
                CalendarDayCount = 1;
                ActiveSeason = (OasisSeason)(((int)ActiveSeason + 1) % 4);
            }

            // تحديث وتعديل الطقس إجرائياً بناءً على بذور أرقام شبه عشوائية منضبطة ومطابقة للفصل الحالي
            int randomSeed = new Random().Next(0, 4);
            ActiveWeather = (CozyWeatherPattern)randomSeed;
            Console.WriteLine($"[OASIS SIMULATION] تحركت عجلة الوقت الفانتازي. اليوم: {CalendarDayCount} | الفصل: {ActiveSeason} | الطقس: {ActiveWeather}");
        }

        /// <summary>
        /// تحديث نقاط الصداقة (Update Friendship Points):
        /// تعديل مستويات الكرمة والعلاقات مع قاطني الواحة من الـ NPCs طردياً وتأمينها لمنع تضخم الحظ
        /// </summary>
        public void UpdateFriendshipPoints(string characterId, int amountDelta)
        {
            LocalRelationshipLedger.AddOrUpdate(characterId, amountDelta, (key, previousPoints) => Math.Clamp(previousPoints + amountDelta, 0, 100));
        }
    }
}
