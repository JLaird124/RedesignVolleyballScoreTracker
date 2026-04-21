using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;
using VolleyballGameManager.src.model;

namespace VolleyballGameManager.src.services
{
    public class DbService
    {
        private readonly string _connStr;

        public DbService(string connStr) => _connStr = connStr;

        public async Task<bool> TrainerExistsAsync(int trainerNumber)
        {
            await using var conn = new NpgsqlConnection(_connStr);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(
                "SELECT 1 FROM \"Trainer_Numbers\".\"Trainers\" WHERE trainer_number = @num LIMIT 1",
                conn);

            cmd.Parameters.AddWithValue("@num", trainerNumber);

            var result = await cmd.ExecuteScalarAsync();
            return result != null;
        }
        public async Task<List<PlayerItem>> GetPlayersAsync(int coachId)
        {
            var players = new List<PlayerItem>();

            await using var conn = new NpgsqlConnection(_connStr);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(
                @"SELECT player_number, first_name, last_name, position
          FROM ""Trainer_Numbers"".""Players""
          WHERE coach_id = @coach
          ORDER BY player_number", conn);

            cmd.Parameters.AddWithValue("@coach", coachId);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                players.Add(new PlayerItem
                {
                    PlayerNumber = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Position = reader.GetString(3)
                });
            }

            return players;
        }

        public async Task InsertPlayerAsync(
        int coachId,
        int playerNumber,
        string firstName,
        string lastName,
        string position,
        bool isCaptain,
        string? medicalInfo)
        {
            await using var conn = new NpgsqlConnection(_connStr);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(
                @"INSERT INTO ""Trainer_Numbers"".""Players""
          (coach_id, player_number, first_name, last_name, position, is_captain, medical_info)
          VALUES (@coach, @num, @fn, @ln, @pos, @cap, @med);", conn);

            cmd.Parameters.AddWithValue("@coach", coachId);
            cmd.Parameters.AddWithValue("@num", playerNumber);
            cmd.Parameters.AddWithValue("@fn", firstName);
            cmd.Parameters.AddWithValue("@ln", lastName);
            cmd.Parameters.AddWithValue("@pos", position);
            cmd.Parameters.AddWithValue("@cap", isCaptain);
            cmd.Parameters.AddWithValue("@med", (object?)medicalInfo ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}
