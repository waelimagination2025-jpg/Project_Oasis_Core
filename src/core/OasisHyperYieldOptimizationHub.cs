using Godot;
using System;
using System.Collections.Concurrent;
using Microsoft.Data.Sqlite;

namespace Oasis.PerformanceOptimization
{
    public partial class OasisHyperYieldOptimizationHub : Node
    {
        [Signal] public delegate void DynamicDropRateThrottledEventHandler(float itemNewChance);

        private string _dbPath;
        private readonly ConcurrentDictionary<string, int> _playerSharingVelocityTracker = new ConcurrentDictionary<string, int>();

        public override void _Ready()
        {
            _dbPath = System.IO.Path.Combine(OS.GetUserDataDir(), "oasis_master_save.db");
        }

        public float CalculateAdaptiveDropChance(float baseDropChance)
        {
            float loyaltyMultiplier = 1.0f;
            int totalVideosShared = 0;

            using (var connection = new SqliteConnection($"Data Source={_dbPath}"))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT TotalVideosShared, LoyaltyMultiplier FROM HyperYieldMetricsLedger WHERE Id = 1;";
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            totalVideosShared = reader.GetInt32(0);
                            loyaltyMultiplier = reader.GetFloat(1);
                        }
                    }
                }
            }

            float optimizedChance = baseDropChance * loyaltyMultiplier * (1.0f + (totalVideosShared * 0.02f));
            optimizedChance = Mathf.Min(optimizedChance, 0.45f); // سقف حماية الحظ الأقصى 45%

            EmitSignal("DynamicDropRateThrottled", optimizedChance);
            return optimizedChance;
        }
    }
}
