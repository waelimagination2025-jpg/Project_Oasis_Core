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
            // إطلاق المصنع فوراً في خيط مستقل يعمل 24/7 صامتاً دون التأثير على إطارات اللعبة
            Task.Run(() => StartPerpetualProductionAutopilotLoop());
        }

        private async Task StartPerpetualProductionAutopilotLoop()
        {
            while (_running)
            {
                try
                {
                    // محاكاة إجرائية لاختيار قصة من الـ 100,000 رواية عالمية
                    int index = new Random().Next(1, 100001);
                    string novelId = $"novel_mythos_{index}";

                    // توليد وتصنيف المنتجات الـ 8 بالتوازي صامتاً
                    foreach (ProductionCatalogType type in Enum.GetValues(typeof(ProductionCatalogType)))
                    {
                        string title = $"Oasis_Legacy_{novelId}_{type}";
                        string cloudFolder = $"https://cloudflare.com{type}/{novelId}/";

                        EmitSignal("FactoryTickCompleted", (int)type, title, cloudFolder);
                    }
                    
                    // فترة تبريد تكتيكية لضمان نعومة وسلاسة تماسك تدفق البيانات أونلاين
                    await Task.Delay(2000); 
                }
                catch (Exception ex) 
                { 
                    GD.PrintErr($"[FactoryEngine] استثناء في دورة الإنتاج: {ex.Message}"); 
                    await Task.Delay(5000); 
                }
            }
        }

        public override void _Notification(int what)
        {
                        if (what == Godot.NotificationConstants.NotificationWMCloseRequest)
            {
                _running = false;
            }
        }
    }
}
