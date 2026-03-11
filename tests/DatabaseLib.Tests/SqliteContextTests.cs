using SmallScaleSolution.DatabaseLib;
using Xunit;

namespace SmallScaleSolution.DatabaseLib.Tests;

public class SqliteContextTests : IDisposable
{
    private readonly SqliteContext _context = new("Data Source=:memory:");

    [Fact]
    public async Task ExecuteAsync_CreatesTable()
    {
        await _context.ExecuteAsync("CREATE TABLE Test (Id INTEGER)");
        var count = await _context.QueryFirstOrDefaultAsync<int>(
            "SELECT COUNT(*) FROM sqlite_master WHERE name='Test'");
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task QueryFirstOrDefaultAsync_ReturnsValue()
    {
        await _context.ExecuteAsync("CREATE TABLE Nums (V INTEGER)");
        await _context.ExecuteAsync("INSERT INTO Nums VALUES (42)");
        Assert.Equal(42, await _context.QueryFirstOrDefaultAsync<int>("SELECT V FROM Nums"));
    }

    public void Dispose() => _context.Dispose();
}
