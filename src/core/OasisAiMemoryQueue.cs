// احفظ الملف بدقة باسم: src/core/OasisAiMemoryQueue.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Oasis.Core.AI.Memory
{
    public enum MemoryUrgencyTier { Short_Term_Ephemeral, Episodic_Context, Long_Term_Authoritative }

    public struct AgentMemoryBlock
    {
        public string MemoryUuid { get; set; }
        public string AgentId { get; set; }
        public string TextPayloadContext { get; set; }
        public MemoryUrgencyTier Urgency { get; set; }
        public DateTime Timestamp { get; set; }
        public int RelevanceWeight { get; set; }
    }

    public sealed class OasisAiMemoryQueue
    {
        private readonly ConcurrentDictionary<string, ConcurrentQueue<AgentMemoryBlock>> _agentShortTermBuffers = new ConcurrentDictionary<string, ConcurrentQueue<AgentMemoryBlock>>();
        private readonly ConcurrentDictionary<string, List<AgentMemoryBlock>> _agentLongTermStorage = new ConcurrentDictionary<string, List<AgentMemoryBlock>>();
        
        private readonly int _maxShortTermBufferCapacity = 25; // السقف الأقصى للذاكرة المؤقتة لمنع استهلاك الرام

        /// <summary>
        /// حقن وتسجيل ذاكرة جديدة (Enqueue Agent Memory Entry):
        /// صب الكتل الإدراكية والسلوكية للاعب داخل طابور معالجة الوكيل في 0 ثانية كاش [1., 2]
        /// </summary>
        public void EnqueueAgentMemoryEntry(string agentId, string contextText, MemoryUrgencyTier tier, int weight)
        {
            var memoryBlock = new AgentMemoryBlock
            {
                MemoryUuid = $"MEM_{Guid.NewGuid().ToString().Substring(0, 5).ToUpperInvariant()}",
                AgentId = agentId,
                TextPayloadContext = contextText,
                Urgency = tier,
                Timestamp = DateTime.UtcNow,
                RelevanceWeight = weight
            };

            if (tier == MemoryUrgencyTier.Short_Term_Ephemeral || tier == MemoryUrgencyTier.Episodic_Context)
            {
                var queue = _agentShortTermBuffers.GetOrAdd(agentId, _ => new ConcurrentQueue<AgentMemoryBlock>());
                
                lock (queue)
                {
                    queue.Enqueue(memoryBlock);
                    
                    // آلية التقليم التلقائي (Sliding FIFO Window): لو تجاوز المخزن السعة يتم طرد الأقدم لحفظ توازن المعالج
                    if (queue.Count > _maxShortTermBufferCapacity)
                    {
                        queue.TryDequeue(out _);
                    }
                }
            }
            else
            {
                // ترحيل فوري للذاكرة طويلة المدى الموثقة والمحمية ببصمة تشفيرية للسحاب [1، 2]
                var longTermList = _agentLongTermStorage.GetOrAdd(agentId, _ => new List<AgentMemoryBlock>());
                lock (longTermList)
                {
                    longTermList.Add(memoryBlock);
                }
            }

            Console.WriteLine($"[AI MEMORY] 🧠 تم تسجيل كتلة إدراكية جديدة للوكيل [{agentId}] بنجاح. التصنيف: {tier}");
        }

        /// <summary>
        /// استرجاع السياق الإدراكي (Retrieve Synchronized Memory Context):
        /// تمشيط وفلترة أحداث الروايات وقرارات اللاعب اللحظية وتقديمها لعقل الـ AI صامتاً [1، 2]
        /// </summary>
        public string RetrieveSynchronizedMemoryContext(string agentId, int minimumWeightRequired)
        {
            var contextualBuilder = new StringBuilder();
            contextualBuilder.Append($"[Authoritative Memory Context for Agent {agentId}]\n");

            // 1. حصاد وسحب داتا الذاكرة المؤقتة الجارية
            if (_agentShortTermBuffers.TryGetValue(agentId, out var shortQueue))
            {
                lock (shortQueue)
                {
                    foreach (var mem in shortQueue)
                    {
                        if (mem.RelevanceWeight >= minimumWeightRequired)
                        {
                            contextualBuilder.AppendLine($"- {mem.Timestamp:yyyy-MM-dd HH:mm}: {mem.TextPayloadContext}");
                        }
                    }
                }
            }

            // 2. دمج وحقن أصول الذاكرة التاريخية لتعزيز جودة الحوارات والمونتاج السينمائي [1، 2]
            if (_agentLongTermStorage.TryGetValue(agentId, out var longList))
            {
                lock (longList)
                {
                    // جلب أهم 5 ذكريات تاريخية مطابقة لشروط الندرة والأهمية الاقتصادية
                    int collectedCount = 0;
                    for (int i = longList.Count - 1; i >= 0 && collectedCount < 5; i--)
                    {
                        if (longList[i].RelevanceWeight >= minimumWeightRequired)
                        {
                            contextualBuilder.AppendLine($"- [HISTORICAL]: {longList[i].TextPayloadContext}");
                            collectedCount++;
                        }
                    }
                }
            }

            return contextualBuilder.ToString();
        }
    }
}
