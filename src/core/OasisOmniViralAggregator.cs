using Godot;
using System;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace Oasis.GrowthHacking
{
    public partial class OasisOmniViralAggregator : Node
    {
        [Signal] public delegate void ViralCampaignLaunchedEventHandler(string platform, string campaignId, string shortUrl);

        private string _dbPath;
        private readonly string _bitlyApiUrl = "https://bitly.com";
        // obtain bitly token from environment via OasisCredentialProvider
        private readonly string _bitlyToken = Oasis.Core.Security.OasisCredentialProvider.GetBearerToken("BITLY") ?? Oasis.Core.Security.OasisCredentialProvider.GetSecret("BITLY");

        public override void _Ready()
        {
            _dbPath = Path.Combine(OS.GetUserDataDir(), "oasis_master_save.db");
        }

        public async Task TriggerAutomatedSocialCampaign(string novelId, string rawAssetCloudUrl, string platform)
        {
            string campaignUuid = $"CAMP_{novelId}_{platform}_{Guid.NewGuid().ToString().Substring(0, 5)}";
            string longReferralLink = $"https://project-oasis-game.com{campaignUuid}";

            string shortenedUrl = await FetchShortenedTrackingLink(longReferralLink);

            string hookText = platform switch
            {
                "TikTok" => $"😱 حكايتي السرية مع بنات الفراشات تغيرت بسبب هذا الخيار! حمل اللعبة وتحداني: {shortenedUrl} #Project_OASIS",
                "Pinterest" => $"🎨 كتيب تلوين الأطفال الفاخر لقصة [{novelId}] جاهز مجاناً! حمله من أمازون: {shortenedUrl}",
                _ => $"📚 مغامرة أسطورية حية من الأدب العالمي تنبض بالحياة الآن! شاهد قصتك: {shortenedUrl}"
            };

            var sharingPlugin = GetNodeOrNull("/root/GodotSharingPlugin");
            if (sharingPlugin != null)
            {
                sharingPlugin.Call("post_to_social_media_api", platform, rawAssetCloudUrl, hookText);
                EmitSignal("ViralCampaignLaunched", platform, campaignUuid, shortenedUrl);
            }
        }

        private async Task<string> FetchShortenedTrackingLink(string longUrl)
        {
            var httpRequest = new HttpRequest();
            AddChild(httpRequest);

            string[] headers = new string[] {
                "Content-Type: application/json",
                $"Authorization: Bearer {_bitlyToken}"
            };

            string jsonPayload = $"{{\"long_url\": \"{longUrl}\", \"domain\": \"bit.ly\"}}";
            httpRequest.Request(_bitlyApiUrl, headers, Godot.HttpClient.Method.Post, jsonPayload);

            var response = await ToSignal(httpRequest, "request_completed");
            int responseCode = (int)response;
            byte[] body = (byte[])response;

            httpRequest.QueueFree();

            if (responseCode == 200 || responseCode == 201)
            {
                var json = new Json();
                if (json.Parse(Encoding.UTF8.GetString(body)) == Error.Ok)
                {
                    var resData = json.Data.AsGodotDictionary();
                    if (resData.ContainsKey("link")) return resData["link"].AsString();
                }
            }
            return longUrl;
        }
    }
}
