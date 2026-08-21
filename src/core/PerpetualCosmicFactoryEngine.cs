using Godot;
using System;
using System.Threading.Tasks;
using System.IO;

namespace Oasis.EnterpriseFactory
{
    public enum ProductionCatalogType 
    { 
        Standalone_Game, 
        Cinematic_Movie, 
        Episodic_Series, 
        Illustrated_EBook, 
        Coloring_Book_PDF, 
        Digital_Royal_Planner, 
        Fantasy_Sticker_Pack, 
        Printable_Wall_Art 
    }

    public partial class PerpetualCosmicFactoryEngine : Node
    {
        [Signal] public delegate void FactoryTickCompletedEventHandler(int catalogIndex, string title, string cloudUrl);

        private string _dbPath;
        private bool _running = true;

        public override void _Ready()
        {
            _dbPath = Path.Combine(OS.GetUserDataDir(), "oasis_master_save.db");
            // Ø¥Ø·Ù„Ø§Ù‚ Ø§Ù„Ù…ØµÙ†Ø¹ ÙÙˆØ±Ø§Ù‹ ÙÙŠ Ø®ÙŠØ· Ù…Ø³ØªÙ‚Ù„ ÙŠØ¹Ù…Ù„ 24/7 ØµØ§Ù…ØªØ§Ù‹ Ø¯ÙˆÙ† Ø§Ù„ØªØ£Ø«ÙŠØ± Ø¹Ù„Ù‰ Ø¥Ø·Ø§Ø±Ø§Øª Ø§Ù„Ù„Ø¹Ø¨Ø©
            Task.Run(() => StartPerpetualProductionAutopilotLoop());
        }

        private async Task StartPerpetualProductionAutopilotLoop()
        {
            while (_running)
            {
                try
                {
                    // Ù…Ø­Ø§ÙƒØ§Ø© Ø¥Ø¬Ø±Ø§Ø¦ÙŠØ© Ù„Ø§Ø®ØªÙŠØ§Ø± Ù‚ØµØ© Ù…Ù† Ø§Ù„Ù€ 100,000 Ø±ÙˆØ§ÙŠØ© Ø¹Ø§Ù„Ù…ÙŠØ©
                    int index = new Random().Next(1, 100001);
                    string novelId = $"novel_mythos_{index}";

                    // ØªÙˆÙ„ÙŠØ¯ ÙˆØªØµÙ†ÙŠÙ Ø§Ù„Ù…Ù†ØªØ¬Ø§Øª Ø§Ù„Ù€ 8 Ø¨Ø§Ù„ØªÙˆØ§Ø²ÙŠ ØµØ§Ù…ØªØ§Ù‹
                    foreach (ProductionCatalogType type in Enum.GetValues(typeof(ProductionCatalogType)))
                    {
                        string title = $"Oasis_Legacy_{novelId}_{type}";
                        string cloudFolder = $"https://cloudflare.com{type}/{novelId}/";

                        EmitSignal("FactoryTickCompleted", (int)type, title, cloudFolder);
                    }
                    
                    // ÙØªØ±Ø© ØªØ¨Ø±ÙŠØ¯ ØªÙƒØªÙŠÙƒÙŠØ© Ù„Ø¶Ù…Ø§Ù† Ù†Ø¹ÙˆÙ…Ø© ÙˆØ³Ù„Ø§Ø³Ø© ØªÙ…Ø§Ø³Ùƒ ØªØ¯ÙÙ‚ Ø§Ù„Ø¨ÙŠØ§Ù†Ø§Øª Ø£ÙˆÙ†Ù„Ø§ÙŠÙ†
                    await Task.Delay(2000); 
                }
                catch (Exception ex) 
                { 
                    GD.PrintErr($"[FactoryEngine] Ø§Ø³ØªØ«Ù†Ø§Ø¡ ÙÙŠ Ø¯ÙˆØ±Ø© Ø§Ù„Ø¥Ù†ØªØ§Ø¬: {ex.Message}"); 
                    await Task.Delay(5000); 
                }
            }
        }

        public override void _Notification(int what)
        {
                        if (what == NotificationWMCloseRequest)
            {
                _running = false;
            }
        }
    }
}

