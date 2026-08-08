using Godot;
using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Oasis.Core
{
    public partial class SaveSystemManager : Node
    {
        private string _dbPath;
        public override void _Ready()
        {
            _dbPath = Path.Combine(OS.GetUserDataDir(), "oasis_master_save.db");
            InitializeDatabaseInstance();
        }

        private void InitializeDatabaseInstance()
        {
            using (var connection = new SqliteConnection($"Data Source={_dbPath}"))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    // تفعيل نظام الـ WAL الفوري السريع لحظر اللاغ وتأمين الداتا
                    command.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;";
                    command.ExecuteNonQuery();

                    command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS PlayerProfile (
                            PlayerUuid TEXT PRIMARY KEY,
                            GoldAmount INTEGER DEFAULT 0,
                            KarmaPoints INTEGER DEFAULT 0,
                            LastSavedTimestamp TEXT
                        );";
                    command.ExecuteNonQuery();
                }
            }
            GD.Print("[Database] ✔️ تم تهيئة وتأمين قاعدة بيانات SQLite بنظام الـ WAL الصارم.");
        }
    }
}
