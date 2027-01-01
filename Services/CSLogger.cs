using System;
using System.Diagnostics;
using System.IO;
using Bannerlord.ButterLib.Common.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TaleWorlds.MountAndBlade;

namespace CulturedStartReloaded.Services
{
    public static class CSLogger
    {

        private static ILogger? _butterLibLogger;
        private static string? _logFilePath;
        private static readonly object _lock = new();
        private static bool _isInitialized;
        private static bool _setupTried;

        public static void Initialize(MBSubModuleBase subModule)
        {
            if (_isInitialized) return;

            SetupFileLogging();

            _isInitialized = true;
            Log("INFO", "Logger initialized.");
        }

        public static void ResolveLogger(MBSubModuleBase subModule)
        {
            try
            {
                var provider = subModule.GetServiceProvider();
                if (provider != null)
                {
                    _butterLibLogger = provider.GetService<ILoggerFactory>()?.CreateLogger("CulturedStartReloaded");
                    Log("INFO", "ButterLib logger resolved successfully.");
                }
            }
            catch (Exception)
            {
                Log("WARN", "Failed to resolve ButterLib logger. Continuing with file logging.");
            }
        }

        public static void Info(string message) => Log("INFO", message);
        public static void Warn(string message) => Log("WARN", message);
        public static void Error(string message) => Log("ERROR", message);
        public static void Debug(string message) => Log("DEBUG", message);

        public static void Error(string message, Exception ex)
        {
            if (_butterLibLogger != null)
            {
                _butterLibLogger.LogError(ex, message);
            }

            WriteToFile("ERROR", $"{message} | Exception: {ex}");
        }

        private static void Log(string level, string message)
        {
            if (_butterLibLogger != null)
            {
                switch (level)
                {
                    case "INFO": _butterLibLogger.LogInformation(message); break;
                    case "WARN": _butterLibLogger.LogWarning(message); break;
                    case "ERROR": _butterLibLogger.LogError(message); break;
                    case "DEBUG": _butterLibLogger.LogDebug(message); break;
                }
            }

            WriteToFile(level, message);
        }

        private static void WriteToFile(string level, string message)
        {
            if (_logFilePath == null && !_setupTried) { _setupTried = true; SetupFileLogging(); }
            if (_logFilePath == null) return;

            lock (_lock)
            {
                try
                {
                    var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}";
                    File.AppendAllText(_logFilePath, line);
                }
                catch
                {
                    // Cannot log if file writing fails: avoid infinite recursion
                }
            }
        }

        private static void SetupFileLogging()
        {
            _logFilePath = ModPaths.StartLog();
        }
    }
}
