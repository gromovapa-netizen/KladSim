using System;
using System.Data.SQLite;
using System.IO;
using KladSim.Models;

namespace KladSim.Data
{
    public class SqliteGameSaveRepository : IGameSaveRepository
    {
        private readonly string _connectionString;

        public SqliteGameSaveRepository()
        {
            string databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "klad_game.db");
            _connectionString = new SQLiteConnectionStringBuilder
            {
                DataSource = databasePath,
                Version = 3
            }.ConnectionString;

            InitializeDatabase();
        }

        public PlayerProgress? LoadGame(string playerName)
        {
            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT PlayerName, Money, CurrentLevel
                FROM PlayerSaves
                WHERE PlayerName = $playerName COLLATE NOCASE
                LIMIT 1;";
            command.Parameters.AddWithValue("$playerName", playerName);

            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return new PlayerProgress(
                reader.GetString(0),
                reader.GetInt32(1),
                reader.GetInt32(2));
        }

        public void SaveGame(PlayerProgress progress)
        {
            if (string.IsNullOrWhiteSpace(progress.PlayerName))
                throw new ArgumentException("Имя игрока не может быть пустым.", nameof(progress));

            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO PlayerSaves(PlayerName, Money, CurrentLevel)
                VALUES($playerName, $money, $currentLevel)
                ON CONFLICT(PlayerName) DO UPDATE SET
                    Money = excluded.Money,
                    CurrentLevel = excluded.CurrentLevel;";
            command.Parameters.AddWithValue("$playerName", progress.PlayerName.Trim());
            command.Parameters.AddWithValue("$money", progress.Money);
            command.Parameters.AddWithValue("$currentLevel", progress.CurrentLevel);
            command.ExecuteNonQuery();
        }

        private void InitializeDatabase()
        {
            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS PlayerSaves (
                    PlayerName TEXT NOT NULL PRIMARY KEY COLLATE NOCASE,
                    Money INTEGER NOT NULL DEFAULT 0,
                    CurrentLevel INTEGER NOT NULL DEFAULT 1
                );";
            command.ExecuteNonQuery();

            command.CommandText = @"
                SELECT name
                FROM sqlite_master
                WHERE type = 'table' AND name = 'SaveData'
                LIMIT 1;";
            bool legacyTableExists = command.ExecuteScalar() is not null;

            if (legacyTableExists)
            {
                command.CommandText = @"
                    INSERT INTO PlayerSaves(PlayerName, Money, CurrentLevel)
                    SELECT TRIM(PlayerName), Money, MAX(1, CurrentLevel)
                    FROM SaveData
                    WHERE PlayerName IS NOT NULL AND TRIM(PlayerName) <> ''
                    ON CONFLICT(PlayerName) DO NOTHING;";
                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
    }
}
