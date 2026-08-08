using Godot;
using System;
using Microsoft.Data.Sqlite;

namespace Oasis.PerformanceOptimization
{
    public partial class CosmicTimeAccelerationEngine : Node
    {
        [Signal] public delegate void TimeAcceleratedEventHandler(string structureId, int remainingDays);

        private string _dbPath;

        public override void _Ready()
        {
            _dbPath = System.IO.Path.Combine(OS.GetUserDataDir(), "oasis_master_save.db");
        }

        public void ExecuteInstantStructureBuildBypass(string structureId, string coordinateKey)
        {
            using (var connection = new SqliteConnection($"Data Source={_dbPath}"))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    // تصفير عداد البناء للمنشآت والقلاع في صفر ثانية فور نجاح الفاتورة الماليّة
                    command.CommandText = "UPDATE FarmStructures SET DaysInConstruction = 0 WHERE StructureId = @Id;";
                    command.Parameters.AddWithValue("@Id", structureId);
                    command.ExecuteNonQuery();
                }
            }
            EmitSignal("TimeAccelerated", structureId, 0);
            GD.Print($"[Bypass] ⚡ تم تصفير زمن بناء القلعة والمنشأة بنجاح كاش تكتيكي في 0 ثانية.");
        }
    }
}
