using System;
using System.Collections.Generic;
using System.Linq;
using Serilog.Core;
using Serilog.Events;

namespace ConversionPipeline.Tests.Logging;

public sealed class TestLogSink : ILogEventSink
{
    private readonly List<LogEvent> _events = new();
    private readonly object _sync = new();

    public IReadOnlyList<LogEvent> Events
    {
        get
        {
            lock (_sync)
            {
                return _events.ToArray();
            }
        }
    }

    public void Emit(LogEvent logEvent)
    {
        if (logEvent == null)
        {
            return;
        }

        lock (_sync)
        {
            _events.Add(logEvent);
        }
    }
}
