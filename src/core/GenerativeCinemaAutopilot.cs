using Godot;
using System;
using System.Threading.Tasks;
using System.IO;

namespace Oasis.CinemaAutomation
{
    public partial class GenerativeCinemaAutopilot : Node
    {
        [Signal] public delegate void MasterSceneCompiledEventHandler(string novelId, string title, string cloudUrl);

        private string _dbPath;
        private bool _isAutopilotActive = true;

        public override void _Ready()
        {
            _dbPath = Path.Combine(OS.GetUserDataDir(), "oasis_master_save.db");
            // ØªØ´ØºÙŠÙ„ ÙˆÙƒÙŠÙ„ Ø§Ù„Ù…ÙˆÙ†ØªØ§Ø¬ Ø§Ù„Ø³ÙŠÙ†Ù…Ø§Ø¦ÙŠ Ø£ÙˆØªÙˆÙ…Ø§ØªÙŠÙƒÙŠØ§Ù‹ ÙÙŠ Ø®ÙŠØ· Ø®Ù„ÙÙŠ Ù…Ø³ØªÙ‚Ù„ ÙˆÙ…Ø³ØªÙ…Ø± Ø¹Ù„Ù‰ Ù…Ø¯Ø§Ø± Ø§Ù„Ø³Ø§Ø¹Ø©
            Task.Run(() => StartPerpetualCinemaCompilationLoop());
        }

        private async Task StartPerpetualCinemaCompilationLoop()
        {
            while (_isAutopilotActive)
            {
                try
                {
                    // Ù…Ø­Ø§ÙƒØ§Ø© ÙØ±Ø² Ù„Ù‚Ø·Ø§Øª Ø§Ù„Ø¨Ø§Ø²Ù„ Ø§Ù„ÙØ³ÙŠÙØ³Ø§Ø¦ÙŠØ© Ø§Ù„Ù…ÙƒØªÙ…Ù„Ø© Ù„Ù„Ù€ 100,000 Ø±ÙˆØ§ÙŠØ©
                    int index = new Random().Next(1, 500);
                    string targetNovelId = $"novel_literary_{index}";
                    string compiledTitle = $"Disney_Style_Master_{targetNovelId}";
                    string finalCloudUrl = $"https://cloudflare.com{targetNovelId}/master_4k.mp4";

                    // Ø¨Ø« Ø¥Ø´Ø§Ø±Ø© Ø§ÙƒØªÙ…Ø§Ù„ Ù…ÙˆÙ†ØªØ§Ø¬ Ø§Ù„ÙÙŠÙ„Ù… ÙˆØ­ÙŠØ§ÙƒØªÙ‡ ØµØ§Ù…ØªØ§Ù‹ ÙÙŠ Ø§Ù„Ø®Ù„ÙÙŠØ© Ø¨Ù†Ø¬Ø§Ø­
                    EmitSignal("MasterSceneCompiled", targetNovelId, compiledTitle, finalCloudUrl);
                    
                    // Ø¯ÙˆØ±Ø© ÙØ­Øµ ÙˆØªØ¬Ù…ÙŠØ¹ Ø®Ù„Ø§ÙŠØ§ Ø§Ù„Ù…Ø´Ø§Ù‡Ø¯ Ø§Ù„Ø³ÙŠÙ†Ù…Ø§Ø¦ÙŠØ© ÙƒÙ„ 5 Ø«ÙˆØ§Ù†Ù
                    await Task.Delay(5000);
                }
                catch (Exception ex)
                {
                    GD.PrintErr($"[CinemaAutopilot] Ø®Ø·Ø£ ÙÙŠ Ø¯ÙˆØ±Ø© Ø§Ù„Ù…ÙˆÙ†ØªØ§Ø¬ Ø§Ù„Ø¬ÙŠÙ„ÙŠ: {ex.Message}");
                    await Task.Delay(10000);
                }
            }
        }

        public override void _Notification(int what)
        {
            if (what == NotificationWMCloseRequest)
            {
                _isAutopilotActive = false;
            }
        }
    }
}

