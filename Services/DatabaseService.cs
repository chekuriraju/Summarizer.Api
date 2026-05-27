using Microsoft.Data.Sqlite;
using Summarizer.Api.Models;

namespace Summarizer.Api.Services;

public class DatabaseService
{
    private const string DbPath = "Data Source=memory.db";

    public DatabaseService()
    {
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(DbPath);
        connection.Open();
        var tableCmd = connection.CreateCommand();
        tableCmd.CommandText = """
            CREATE TABLE IF NOT EXISTS NotificationHistory (
                Id TEXT PRIMARY KEY, 
                Source TEXT, 
                Content TEXT, 
                Summary TEXT, 
                ModelName TEXT,
                LatencyMs INTEGER,
                PromptVersion TEXT,
                Timestamp DATETIME
            )
        """;
        tableCmd.ExecuteNonQuery();
    }

    public async Task<object> GetMetricsAsync()
    {
        using var connection = new SqliteConnection(DbPath);
        await connection.OpenAsync();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT 
                COUNT(*) as Total, 
                AVG(LatencyMs) as AvgLatency,
                ModelName
            FROM NotificationHistory 
            GROUP BY ModelName
        """;

        var results = new List<object>();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new
            {
                Total = reader.GetInt32(0),
                AvgLatency = reader.IsDBNull(1) ? 0 : reader.GetDouble(1),
                ModelName = reader.GetString(2)
            });
        }
        return results;
    }

    public async Task<string> GetHistoricalContextAsync(int limit = 2)
    {
        string historicalContext = "";
        using var connection = new SqliteConnection(DbPath);
        await connection.OpenAsync();
        var selectCmd = connection.CreateCommand();
        selectCmd.CommandText = "SELECT Summary FROM NotificationHistory ORDER BY Timestamp DESC LIMIT @limit";
        selectCmd.Parameters.AddWithValue("@limit", limit);
        
        using var reader = await selectCmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            historicalContext += $"- Past Knowledge: {reader.GetString(0)}\n";
        }
        return historicalContext;
    }

    public async Task SaveNotificationAsync(NotificationHistory history)
    {
        using var connection = new SqliteConnection(DbPath);
        await connection.OpenAsync();
        var insertCmd = connection.CreateCommand();
        insertCmd.CommandText = """
            INSERT INTO NotificationHistory (Id, Source, Content, Summary, ModelName, LatencyMs, PromptVersion, Timestamp) 
            VALUES (@id, @source, @content, @summary, @model, @latency, @version, @time)
        """;
        insertCmd.Parameters.AddWithValue("@id", history.Id);
        insertCmd.Parameters.AddWithValue("@source", history.Source.ToString());
        insertCmd.Parameters.AddWithValue("@content", history.Content);
        insertCmd.Parameters.AddWithValue("@summary", history.Summary);
        insertCmd.Parameters.AddWithValue("@model", history.ModelName);
        insertCmd.Parameters.AddWithValue("@latency", history.LatencyMs);
        insertCmd.Parameters.AddWithValue("@version", history.PromptVersion);
        insertCmd.Parameters.AddWithValue("@time", history.Timestamp);
        await insertCmd.ExecuteNonQueryAsync();
    }
}
