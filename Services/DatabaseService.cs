using BillsApp.Models;
using SQLite;

namespace BillsApp.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _connection;

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection is not null)
            return _connection;

        var path = Path.Combine(FileSystem.AppDataDirectory, "billsapp.db3");
        _connection = new SQLiteAsyncConnection(path);
        await _connection.CreateTableAsync<Transaction>();
        return _connection;
    }

    public async Task<List<Transaction>> GetTransactionsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<Transaction>()
                       .OrderByDescending(t => t.Date)
                       .ToListAsync();
    }

    public async Task<int> AddAsync(Transaction transaction)
    {
        var db = await GetConnectionAsync();
        return await db.InsertAsync(transaction);
    }

    public async Task<int> DeleteAsync(Transaction transaction)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(transaction);
    }
}