using Godot;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Oasis.FinTech
{
    public enum RevenueRoutingTarget
    {
        Dukascopy_Swiss_Iban,   // ØªÙˆØ¬ÙŠÙ‡ Ø£Ù…ÙˆØ§Ù„ Ø§Ù„ÙŠÙˆØ±Ùˆ ÙˆØ£ÙˆØ±ÙˆØ¨Ø§ Ø¥Ù„Ù‰ Ø³ÙˆÙŠØ³Ø±Ø§
        Payoneer_Global_Account, // ØªÙˆØ¬ÙŠÙ‡ Ø£Ù…ÙˆØ§Ù„ Ø§Ù„Ø¯ÙˆÙ„Ø§Ø± ÙˆØ£Ù…Ø±ÙŠÙƒØ§ Ø¥Ù„Ù‰ Ø¨Ø§ÙŠÙˆÙ†ÙŠØ±
        Tap_Gulf_Gateway         // ØªÙˆØ¬ÙŠÙ‡ Ø£Ù…ÙˆØ§Ù„ Ø§Ù„Ø±ÙŠØ§Ù„ ÙˆØ§Ù„Ø¯Ø±Ù‡Ù… ÙˆØ§Ù„ÙƒÙŠ Ù†Øª Ø¥Ù„Ù‰ Ø§Ù„Ø®Ù„ÙŠØ¬ (Tap)
    }

    public partial class DukascopyMerchantFintechBridge : Node
    {
        [Signal] public delegate void MultiChannelTransactionApprovedEventHandler(string platformUsed, string transactionId, float amountUsd);
        [Signal] public delegate void MultiChannelTransactionDeclinedEventHandler(string platformUsed, string errorReason);

        // Ù„ÙˆØ­Ø© Ø§Ù„ØªØ­ÙƒÙ… Ø§Ù„ÙÙˆÙ‚ÙŠØ© Ù„Ù„Ù…Ø·ÙˆØ±: Ø§Ø®ØªØ± Ø¨Ø±Ù…Ø¬ÙŠØ§Ù‹ Ø£ÙŠÙ† ØªØªØ¬Ù‡ Ø§Ù„Ø£Ø±Ø¨Ø§Ø­ Ø§Ù„Ù„ÙŠÙ„Ø© Ø¨Ù†Ù‚Ø±Ø© Ø²Ø± ÙˆØ§Ø­Ø¯Ø©
        [Export] public RevenueRoutingTarget ActiveRevenueRoute = RevenueRoutingTarget.Dukascopy_Swiss_Iban;

        // Ù…ÙØ§ØªÙŠØ­ Ø§Ù„Ø§ØªØµØ§Ù„ ÙˆØ§Ù„Ø­Ø³Ø§Ø¨Ø§Øª Ø§Ù„ÙÙˆÙ‚ÙŠØ© Ø§Ù„Ù…Ø¤Ù…Ù†Ø© Ù„ØµÙØ± ØªÙƒÙ„ÙØ© ØªØ´ØºÙŠÙ„ÙŠØ©
        private readonly string _swissIban = System.Environment.GetEnvironmentVariable("OASIS_SWISS_IBAN") ?? "CH8900700123456789M01";
        private readonly string _payoneerReceivingId = System.Environment.GetEnvironmentVariable("OASIS_PAYONEER_RECEIVER") ?? "PAYONEER_USD_RECEIVER_9876543";

        /// <summary>
        /// Ø®ÙˆØ§Ø±Ø²Ù…ÙŠØ© Ø§Ù„ØªÙˆØ¬ÙŠÙ‡ Ø§Ù„Ù…Ø§Ù„ÙŠ Ø§Ù„Ø°ÙƒÙŠ (ç¨‹åº Dynamic Sovereign Revenue Router):
        /// ÙØ­Øµ Ø®ÙŠØ§Ø±Ùƒ Ø§Ù„Ù†Ø´Ø·ØŒ ÙˆØªÙ…Ø±ÙŠØ± Ø§Ù„Ø·Ù„Ø¨ Ù„Ù„Ø¨ÙˆØ§Ø¨Ø© Ø§Ù„Ù…Ø·Ø§Ø¨Ù‚Ø© Ù„Ù…Ù†Ø¹ Ø¹Ù…ÙˆÙ„Ø§Øª Ø§Ù„ØªØ­ÙˆÙŠÙ„ Ø§Ù„ØµØ±ÙÙŠ Ø§Ù„Ù…Ø²Ø¯ÙˆØ¬
        /// </summary>
        public async Task InitiateSovereignPaymentPipeline(string playerUuid, float costUsd, string assetKey)
        {
            string txId = $"TX_OASIS_{DateTime.UtcNow.Ticks}";
            var httpRequest = new HttpRequest();
            AddChild(httpRequest);

            string targetUrl = "";
            string[] headers = null;
            Godot.Collections.Dictionary payload = new Godot.Collections.Dictionary();

            // Ù…ÙŠÙƒØ§Ù†ÙŠÙƒÙŠØ© ØªØ¨Ø¯ÙŠÙ„ ÙˆØªÙˆØ¬ÙŠÙ‡ Ù…Ø³Ø§Ø±Ø§Øª Ø§Ù„Ø£Ù…ÙˆØ§Ù„ Ø§Ù„ÙÙˆØ±ÙŠØ©
            switch (ActiveRevenueRoute)
            {
                case RevenueRoutingTarget.Payoneer_Global_Account:
                    targetUrl = "https://payoneer.com";
                    headers = new string[] { "Content-Type: application/json", $"X-Payoneer-Account: {_payoneerReceivingId}" };
                    payload.Add("amount", costUsd);
                    payload.Add("currency", "USD"); // Ø¯ÙØ¹ Ù…Ø¨Ø§Ø´Ø± Ø¨Ø§Ù„Ø¯ÙˆÙ„Ø§Ø± Ø¨Ø¯ÙˆÙ† ØªØ­ÙˆÙŠÙ„Ø§Øª
                    payload.Add("merchant_tx_id", txId);
                    break;

                case RevenueRoutingTarget.Tap_Gulf_Gateway:
                    targetUrl = "https://tap.company";
                    var tapToken = Oasis.Core.Security.OasisCredentialProvider.GetBearerToken("TAP");
                    if (string.IsNullOrEmpty(tapToken)) tapToken = Oasis.Core.Security.OasisCredentialProvider.GetSecret("TAP") ?? string.Empty;
                    headers = new string[] { "Content-Type: application/json", $"Authorization: Bearer {tapToken}" };
                    payload.Add("amount", costUsd);
                    payload.Add("currency", "SAR"); // ØªØ­ÙˆÙŠÙ„ Ø¢Ù„ÙŠ Ù„Ù„Ø±ÙŠØ§Ù„ ÙˆØ§Ù„Ø¹Ù…Ù„Ø§Øª Ø§Ù„Ù…Ø­Ù„ÙŠØ© Ù„ØªÙ‚Ù„ÙŠÙ„ Ø§Ù„Ø¹Ù…ÙˆÙ„Ø§Øª Ø§Ù„Ø¨ÙŠÙ†ÙŠØ©
                    payload.Add("source", new Godot.Collections.Dictionary { { "id", "src_all" } }); // Ø¯Ø¹Ù… Apple Pay Ùˆ Mada Ùˆ KNET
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
                GD.Print($"[FinTechSovereign] ðŸ‘‘ Ø§Ù†ØªØµØ§Ø± Ù…Ø§Ù„ÙŠ! ØªØ¯ÙÙ‚ ÙƒØ§Ø´ Ø¨Ù‚ÙŠÙ…Ø© [{costUsd}$] Ù…Ø¨Ø§Ø´Ø±Ø© Ø¥Ù„Ù‰ Ù‚Ù†ÙˆØ§Øª: [{ActiveRevenueRoute}]");
            }
            else
            {
                EmitSignal("MultiChannelTransactionDeclined", ActiveRevenueRoute.ToString(), $"Server Code: {responseCode}");
                GD.PrintErr($"[FinTechSovereign] ØªØ­Ø°ÙŠØ±: Ø±ÙØ¶Øª Ø§Ù„Ø¨ÙˆØ§Ø¨Ø© [{ActiveRevenueRoute}] Ø§Ù„Ù…Ø¹Ø§Ù…Ù„Ø© Ø§Ù„Ù…Ø§Ù„ÙŠÙ‘Ø©. Ø±Ù…Ø² Ø§Ù„Ø®Ø·Ø£: {responseCode}");
            }

            httpRequest.QueueFree();
        }
    }
}

