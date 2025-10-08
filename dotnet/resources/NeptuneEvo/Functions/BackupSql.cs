using MySql.Data.MySqlClient;
using Calamity.SDK;
using System;
using Calamity.SDK.Models;

namespace NeptuneEvo.Functions
{
    class BackupSql
    {
        public static void Backup()
        {
            Main.Log.Write("Backup Main Starting");
            
            var config = Settings.ReadAsync("mainDB", new MysqlSettings());
            
            var connection =
                $"Host={config.Server};" +
                $"User={config.User};" +
                $"Password={config.Password};" +
                $"Database={config.DataBase};" +
                $"SslMode=None;";

            using (MySqlConnection conn = new MySqlConnection(connection))
            {
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    using (MySqlBackup mb = new MySqlBackup(cmd))
                    {
                        cmd.Connection = conn;
                        conn.Open();
                        var date = DateTime.Now;
                        mb.ExportToFile($"backups/main/Calamity_main_[{date.Day}].sql");
                        conn.Close();
                    }
                }
            }

            Main.Log.Write("Backup Main End");
        }
    }
}
