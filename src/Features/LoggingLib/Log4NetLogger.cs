using log4net;
using SmallScaleSolution.Abstractions;

namespace SmallScaleSolution.LoggingLib;

public sealed class Log4NetLogger : ILoggerService
{
    private readonly ILog _log;

    public Log4NetLogger(string name) => _log = LogManager.GetLogger(name);
    public Log4NetLogger(Type type) => _log = LogManager.GetLogger(type);

    public void Info(string message) => _log.Info(message);
    public void Warn(string message) => _log.Warn(message);
    public void Error(string message, Exception? ex = null)
    {
        if (ex != null) _log.Error(message, ex);
        else _log.Error(message);
    }
    public void Debug(string message) => _log.Debug(message);
}
