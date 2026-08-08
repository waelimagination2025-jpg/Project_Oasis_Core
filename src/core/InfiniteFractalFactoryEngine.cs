using Godot;
using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Oasis.EnterpriseFactory
{
    public partial class InfiniteFractalFactoryEngine : Node
    {
        private string _dbPath;
        public override void _Ready()
        {
            _dbPath = Path.Combine(OS.GetUserDataDir(), "oasis_master_save.db");
        }

        public void ArchiveSeedMetadataToSqlite(string assetUuid, string novelId, int assetClass, string prompt, string cloudUrl)
        {
            using (var connection = new SqliteConnection($"Data Source={_dbPath}"))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    // حفظ البذور الرقمية والبرومبتات بدلاً من الملفات الثقيلة لتصفير المساحة والتكلفة
                    command.CommandText = @"
                        INSERT OR REPLACE INTO InfiniteFractalLedger (AssetUuid, SourceNovelId, AssetClass, PromptPayload, CloudUrl, CreationDate)
                        VALUES (@Uuid, @NovelId, @Class, @Payload, @Url, @Date);";
                    command.Parameters.AddWithValue("@Uuid", assetUuid);
                    command.Parameters.AddWithValue("@NovelId", novelId);
                    command.Parameters.AddWithValue("@Class", assetClass);
                    command.Parameters.AddWithValue("@Payload", prompt);
                    command.Parameters.AddWithValue("@Url", cloudUrl);
                    command.Parameters.AddWithValue("@Date", DateTime.UtcNow.ToString("o"));
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
