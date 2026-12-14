using System;
using System.Data.SQLite;
using System.IO;

namespace KladSim.Data
{
    public class DbManager
    {
        private readonly string _connectionString;

        public DbManager()
        {
            string dbPath = "klad_game.db";
            if (!File.Exists(dbPath)) SQLiteConnection.CreateFile(dbPath);
            _connectionString = $"Data Source={dbPath};Version=3;";
            InitDatabase();
        }

        private void InitDatabase()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            // Добавили поле CurrentLevel
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS SaveData (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PlayerName TEXT NOT NULL,
                    Money INTEGER NOT NULL,
                    CurrentLevel INTEGER NOT NULL DEFAULT 1
                );";
            cmd.ExecuteNonQuery();
        }

        public void SaveGame(string playerName, int money, int level)
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM SaveData;";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "INSERT INTO SaveData(PlayerName, Money, CurrentLevel) VALUES($n, $m, $l)";
            cmd.Parameters.AddWithValue("$n", playerName);
            cmd.Parameters.AddWithValue("$m", money);
            cmd.Parameters.AddWithValue("$l", level);
            cmd.ExecuteNonQuery();
        }

        public (string name, int money, int level) LoadGame()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT PlayerName, Money, CurrentLevel FROM SaveData LIMIT 1";
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (reader.GetString(0), reader.GetInt32(1), reader.GetInt32(2));
            }
            return ("", 0, 1); // По умолчанию 1 уровень
        }
    }
}