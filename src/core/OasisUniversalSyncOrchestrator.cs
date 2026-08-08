using Godot;
using System;
using System.Threading.Tasks;

namespace Oasis.Core
{
    public partial class OasisUniversalSyncOrchestrator : Node
    {
        private Node _databaseManager;
        private Node _cacheManager;
        private Node _fintechBridge;
        private Node _viralAggregator;
        private Node _factoryEngine;

        public override void _Ready()
        {
            GD.Print("[Orchestrator] 🏛️ تشغيل العقل المنسق؛ جاري ربط وصهر الـ 1000 مستودع ونظام لتعمل بكفاءة الصفر ثانية...");
            
            _databaseManager = GetNodeOrNull("/root/World/SaveSystemManager");
            _cacheManager = GetNodeOrNull("/root/World/PredictiveOasisCacheManager");
            _fintechBridge = GetNodeOrNull("/root/World/DukascopyMerchantFintechBridge");
            _viralAggregator = GetNodeOrNull("/root/World/OasisOmniViralAggregator");
            _factoryEngine = GetNodeOrNull("/root/World/PerpetualCosmicFactoryEngine");

            HookSynchronizedSystemSignals();
        }

        private void HookSynchronizedSystemSignals()
        {
            var recorder = GetNodeOrNull("/root/World/CosmicGameplayRecorder");
            if (recorder != null)
            {
                recorder.Connect("RecordingStopped", Callable.From<string>((videoPath) => {
                    _viralAggregator?.Call("TriggerAutomatedSocialCampaign", "novel_active_run", videoPath, "TikTok");
                }));
            }

            if (_fintechBridge != null)
            {
                _fintechBridge.Connect("MultiChannelTransactionApproved", Callable.From<string, string, float>((platform, txId, amount) => {
                    GetNodeOrNull("/root/World/CosmicTimeAccelerationEngine")?.Call("ExecuteInstantStructureBuildBypass", "royal_palace_mirror", "chunk_0_0");
                    GD.Print($"[Orchestrator] 💰 تأكيد المعاملة الناجحة عبر منصة {platform}! المعرف: {txId}. تم فتح القدرات والتعجيل فوراً.");
                }));
            }
        }

        public string RequestSynchronizedDataBypass(string novelId)
        {
            if (_cacheManager != null)
            {
                return _cacheManager.Call("FetchAssetWithZeroLatency", novelId).AsString();
            }
            return "{\"status\":\"orchestrator_cache_fallback\"}";
        }
    }
}
