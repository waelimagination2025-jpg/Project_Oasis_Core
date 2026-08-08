// احفظ الملف بدقة باسم: src/core/OasisRateLimiter.cs
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Oasis.Core.AI
{
    public sealed class OasisRateLimiter
    {
        private readonly Queue<Func<Task>> _outboundRequestQueue = new Queue<Func<Task>>();
        private readonly SemaphoreSlim _concurrencyGuard = new SemaphoreSlim(2, 2); // قفل المعالجة على مسارين متوازيين كحد أقصى لحظر التهنيج
        private int _availableRequestTokens = 45; // سقف 45 طلب في الدقيقة للبقاء داخل النطاق المجاني لـ Cloudflare و GitHub
        private DateTime _windowEpochReset = DateTime.UtcNow;

        /// <summary>
        /// جدولة طلبات الاستدلال (Queue External Inference Call):
        /// استقبال وإدراج طلبات إنتاج الميرش والأفلام والقصص داخل طابور المعالجة المنظم [1، 2]
        /// </summary>
        public async Task QueueExternalInferenceCallAsync(Func<Task> inferenceAction)
        {
            lock (_outboundRequestQueue)
            {
                _outboundRequestQueue.Enqueue(inferenceAction);
            }
            await ProcessThrottledQueueAsync();
        }

        /// <summary>
        /// معالجة الدفق المنظم (Process Throttled Queue):
        /// سحب وإطلاق المهام تدريجياً بالتوافق التام مع النوافذ الزمنية المجانية للـ APIs
        /// </summary>
        private async Task ProcessThrottledQueueAsync()
        {
            while (true)
            {
                Func<Task> currentExecutableTask = null;

                lock (_outboundRequestQueue)
                {
                    if (_outboundRequestQueue.Count == 0) break;

                    // تصفير وإعادة تهيئة نافذة الدقيقة أوتوماتيكياً صامتاً في الخلفية للـ Slidng Window
                    if ((DateTime.UtcNow - _windowEpochReset).TotalSeconds >= 60)
                    {
                        _availableRequestTokens = 45;
                        _windowEpochReset = DateTime.UtcNow;
                    }

                    if (_availableRequestTokens > 0)
                    {
                        _availableRequestTokens--;
                        currentExecutableTask = _outboundRequestQueue.Dequeue();
                    }
                }

                if (currentExecutableTask != null)
                {
                    await _concurrencyGuard.WaitAsync();
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await currentExecutableTask();
                        }
                        finally
                        {
                            _concurrencyGuard.Release();
                        }
                    });
                }
                else
                {
                    // تبريد مؤقت (Cooldown) لحين تجدد نافذة الاستهلاك لتجنب فواتير الاستضافة
                    await Task.Delay(250);
                }
            }
        }
    }
}
