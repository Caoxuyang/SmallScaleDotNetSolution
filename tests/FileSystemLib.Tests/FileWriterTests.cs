using SmallScaleSolution.FileSystemLib;
using Xunit;

namespace SmallScaleSolution.FileSystemLib.Tests;

public class FileWriterTests : IDisposable
{
    private readonly string _testDir = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid()}");
    private readonly FileWriter _writer = new();

    [Fact]
    public async Task WriteAsync_WritesContent()
    {
        var path = Path.Combine(_testDir, "test.txt");
        await _writer.WriteAsync(path, "Hello");
        Assert.True(File.Exists(path));
        Assert.Equal("Hello", await File.ReadAllTextAsync(path));
    }

    [Fact]
    public async Task ReadAsync_ReadsContent()
    {
        Directory.CreateDirectory(_testDir);
        var path = Path.Combine(_testDir, "read.txt");
        await File.WriteAllTextAsync(path, "World");
        Assert.Equal("World", await _writer.ReadAsync(path));
    }

    public void Dispose() { if (Directory.Exists(_testDir)) Directory.Delete(_testDir, true); }
}
