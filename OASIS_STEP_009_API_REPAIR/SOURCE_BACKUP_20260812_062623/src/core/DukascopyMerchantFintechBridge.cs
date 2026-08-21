using Godot;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Oasis.FinTech
{
    public enum RevenueRoutingTarget
    {
        Dukascopy_Swiss_Iban,   // توجيه أموال اليورو وأوروبا إلى سويسرا
        Payoneer_Global_Account, // توجيه أموال الدولار وأمريكا إلى بايونير
        Tap_Gulf_Gateway         // توجيه أموال الريال والدرهم والكي نت إلى الخليج (Tap)
    }

    public partial class DukascopyMerchantFintechBridge : Node
    {
        [Signal] public delegate void MultiChannelTransactionApprovedEventHandler(string platformUsed, string transactionId, float amountUsd);
        [Signal] public delegate void MultiChannelTransactionDeclinedEventHandler(string platformUsed, string errorReason);

        // لوحة التحكم الفوقية للمطور: اختر برمجياً أين تتجه الأرباح الليلة بنقرة زر واحدة
        [Export] public RevenueRoutingTarget ActiveRevenueRoute = RevenueRoutingTarget.Dukascopy_Swiss_Iban;

        // مفاتيح الاتصال والحسابات الفوقية المؤمنة لصفر تكلفة تشغيلية
        private readonly string _swissIban = Environment.GetEnvironmentVariable("OASIS_SWISS_IBAN") ?? "CH8900700123456789M01";
        private readonly string _payoneerReceivingId = Environment.GetEnvironmentVariable("OASIS_PAYONEER_RECEIVER") ?? "PAYONEER_USD_RECEIVER_9876543";

        /// <summary>
        /// خوارزمية التوجيه المالي الذكي (程序 Dynamic Sovereign Revenue Router):
        /// فحص خيارك النشط، وتمرير الطلب للبوابة المطابقة لمنع عمولات التحويل الصرفي المزدوج
        /// </summary>
        public async Task InitiateSovereignPaymentPipeline(string playerUuid, float costUsd, string assetKey)
        {
            string txId = $"TX_OASIS_{DateTime.UtcNow.Ticks}";
            var httpRequest = new HttpRequest();
            AddChild(httpRequest);

            string targetUrl = "";
            string[] headers = null;
            Godot.Collections.Dictionary payload = new Godot.Collections.Dictionary();

            // ميكانيكية تبديل وتوجيه مسارات الأموال الفورية
            switch (ActiveRevenueRoute)
            {
                case RevenueRoutingTarget.Payoneer_Global_Account:
                    targetUrl = "https://payoneer.com";
                    headers = new string[] { "Content-Type: application/json", $"X-Payoneer-Account: {_payoneerReceivingId}" };
                    payload.Add("amount", costUsd);
                    payload.Add("currency", "USD"); // دفع مباشر بالدولار بدون تحويلات
                    payload.Add("merchant_tx_id", txId);
                    break;

                case RevenueRoutingTarget.Tap_Gulf_Gateway:
                    targetUrl = "https://tap.company";
                    var tapToken = Oasis.Core.Security.OasisCredentialProvider.GetBearerToken("TAP");
                    if (string.IsNullOrEmpty(tapToken)) tapToken = Oasis.Core.Security.OasisCredentialProvider.GetSecret("TAP") ?? string.Empty;
                    headers = new string[] { "Content-Type: application/json", $"Authorization: Bearer {tapToken}" };
                    payload.Add("amount", costUsd);
                    payload.Add("currency", "SAR"); // تحويل آلي للريال والعملات المحلية لتقليل العمولات البينية
                    payload.Add("source", new Godot.Collections.Dictionary { { "id", "src_all" } }); // دعم Apple Pay و Mada و KNET
                    payload.Add("reference", new Godot.Collections.Dictionary { { "transaction", txId } });
                    break;

                case RevenueRoutingTarget.Dukascopy_Swiss_Iban:
                    targetUrl = "https://dukascopy.bank";
                    var dukascopyToken = Oasis.Core.Security.OasisCredentialProvider.GetBearerToken("DUKASCOPY");
                    if (string.IsNullOrEmpty(dukascopyToken)) dukascopyToken = Oasis.Core.Security.OasisCredentialProvider.GetSecret("DUKASCOPY") ?? string.Empty;
                    headers = new string[] { "Content-Type: application/json", $"X-Merchant-Token: {dukascopyToken}" };
                    payload.Add("merchant_iban", _swissIban);
                    payload.Add("amount", costUsd);
                    payload.Add("currency", "EUR");
                    payload.Add("invoice_id", txId);
                    break;
            }

            httpRequest.Request(targetUrl, headers, Godot.HttpClient.Method.Post, Json.Stringify(payload));
            var response = await ToSignal(httpRequest, "request_completed");
            int responseCode = (int)response;

            if (responseCode == 200 || responseCode == 201)
            {
                EmitSignal("MultiChannelTransactionApproved", ActiveRevenueRoute.ToString(), txId, costUsd);
                GD.Print($"[FinTechSovereign] 👑 انتصار مالي! تدفق كاش بقيمة [{costUsd}$] مباشرة إلى قنوات: [{ActiveRevenueRoute}]");
            }
            else
            {
                EmitSignal("MultiChannelTransactionDeclined", ActiveRevenueRoute.ToString(), $"Server Code: {responseCode}");
                GD.PrintErr($"[FinTechSovereign] تحذير: رفضت البوابة [{ActiveRevenueRoute}] المعاملة الماليّة. رمز الخطأ: {responseCode}");
            }

            httpRequest.QueueFree();
        }
    }
}
