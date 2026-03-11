using Microsoft.Data.Sqlite;
using SmallScaleSolution.Abstractions;

namespace SmallScaleSolution.DatabaseLib;

public sealed class SqliteContext : IDataContext
{
    private readonly string _connectionString;
    private SqliteConnection? _connection;
    private bool _disposed;

    public SqliteContext(string connectionString) =>
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));

    private async Task<SqliteConnection> GetConnectionAsync()
    {
        if (_connection == null)
        {
            _connection = new SqliteConnection(_connectionString);
            await _connection.OpenAsync();
        }
        return _connection;
    }

    public async Task ExecuteAsync(string sql, object? parameters = null)
    {
        var conn = await GetConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null)
    {
        var conn = await GetConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        var result = await cmd.ExecuteScalarAsync();
        if (result == null || result == DBNull.Value) return default;
        return (T)Convert.ChangeType(result, typeof(T));
    }

    public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null)
    {
        var conn = await GetConnectionAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        var results = new List<T>();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            if (typeof(T) == typeof(string)) results.Add((T)(object)reader.GetString(0));
            else if (typeof(T) == typeof(int)) results.Add((T)(object)reader.GetInt32(0));
        }
        return results;
    }

    public void Dispose()
    {
        if (!_disposed) { _connection?.Dispose(); _disposed = true; }
    }
}
