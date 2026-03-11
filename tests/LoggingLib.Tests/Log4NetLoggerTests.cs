using SmallScaleSolution.LoggingLib;
using Xunit;

namespace SmallScaleSolution.LoggingLib.Tests;

public class Log4NetLoggerTests
{
    [Fact]
    public void Constructor_WithName_DoesNotThrow()
    {
        var ex = Record.Exception(() => new Log4NetLogger("Test"));
        Assert.Null(ex);
    }

    [Fact]
    public void Info_DoesNotThrow()
    {
        var logger = new Log4NetLogger("Test");
        var ex = Record.Exception(() => logger.Info("message"));
        Assert.Null(ex);
    }

    [Fact]
    public void Error_WithException_DoesNotThrow()
    {
        var logger = new Log4NetLogger("Test");
        var ex = Record.Exception(() => logger.Error("error", new Exception()));
        Assert.Null(ex);
    }
}
