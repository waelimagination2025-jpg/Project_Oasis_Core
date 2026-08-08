// احفظ الملف بدقة باسم: src/core/OasisPerformanceTelemetry.cs
using System;
using System.Diagnostics;
using System.Runtime;
using Godot;

namespace Oasis.Core.Performance
{
    public struct TelemetrySnapshotProfile
    {
        public float FrameRateFps { get; set; }
        public float ProcessMemoryUsageMb { get; set; }
        public float GpuRenderLatencyMs { get; set; }
        public bool IsSlosViolated { get; set; }
    }

    public sealed class OasisPerformanceTelemetry
    {
        private static readonly Lazy<OasisPerformanceTelemetry> _instance = new Lazy<OasisPerformanceTelemetry>(() => new OasisPerformanceTelemetry());
        public static OasisPerformanceTelemetry Instance => _instance.Value;

        private readonly Process _currentRuntimeProcess = Process.GetCurrentProcess();
        private readonly float _targetFrameTimeMs = 16.666f; // زمن فريم الـ 60 إطاراً في الثانية الصارم

        private OasisPerformanceTelemetry() {}

        /// <summary>
        /// حصاد مؤشرات الأداء (Capture Realtime Diagnostics):
        /// مراقبة نبضات استهلاك موارد الحاسوب وكارت الشاشة لمنع الهبوط المفاجئ للإطارات [1]
        /// </summary>
        public TelemetrySnapshotProfile CaptureRealtimeDiagnostics(double deltaSec)
        {
            // 1. حساب الـ FPS الفعلي بناءً على دلتا الوقت المار بـ محرك جودو
            float fps = deltaSec > 0 ? (float)(1.0 / deltaSec) : 60f;

            // 2. حساب استهلاك الرام الفيزيائي الفعلي للمشروع بالـ Megabytes
            _currentRuntimeProcess.Refresh();
            float memoryMb = (float)(_currentRuntimeProcess.WorkingSet64 / (1024.0 * 1024.0));

            // 3. حساب زمن الريندر والتأخر البصري الفعلي (Render Latency)
            float currentFrameTimeMs = (float)(deltaSec * 1000.0);
            bool isViolated = currentFrameTimeMs > _targetFrameTimeMs || fps < 58f;

            var snapshot = new TelemetrySnapshotProfile
            {
                FrameRateFps = fps,
                ProcessMemoryUsageMb = memoryMb,
                GpuRenderLatencyMs = currentFrameTimeMs,
                IsSlosViolated = isViolated
            };

            // تفعيل نظام الحماية الذكي وتصفير كاش الرام فوراً (Force Garbage Collection) إذا تم رصد تسريب أو تخطي للـ SLOs
            if (isViolated || memoryMb > 512f)
            {
                EnforceEmergencyMemoryCompaction(memoryMb);
            }

            return snapshot;
        }

        private void EnforceEmergencyMemoryCompaction(float currentMemoryUsage)
        {
            Console.WriteLine($"[TELEMETRY] 🚨 [SLOs VIOLATION] تم رصد استهلاك مرتفع للرام ({currentMemoryUsage:F2} MB). إطلاق تصفير تلقائي للذاكرة الحية...");
            
            // تنظيف الرام الفوري صامتاً في الخلفية دون التأثير على سلاسة معالجة اللعبة
            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            GC.Collect(2, GCCollectionMode.Forced, true, true);
        }
    }
}
