// <copyright file="BackgroundFailureSink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Threading.Channels;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Siem;
using Serilog.Core;
using Serilog.Events;

namespace FatturaFacile.Api.Observability;

/// <summary>
/// Collects the failures that background work logs (categories ending in "Runner" or "HostedService" at error level), so
/// that they appear among the technical errors. The queue is bounded and drops the oldest entries.
/// </summary>
/// <param name="clock">The time provider.</param>
public sealed class BackgroundFailureSink(TimeProvider clock) : ILogEventSink
{
    private readonly Channel<TechnicalErrorLog> _queue = Channel.CreateBounded<TechnicalErrorLog>(
        new BoundedChannelOptions(1000) { FullMode = BoundedChannelFullMode.DropOldest });

    /// <summary>Gets the pending failures.</summary>
    public ChannelReader<TechnicalErrorLog> Pending => _queue.Reader;

    /// <inheritdoc/>
    public void Emit(LogEvent logEvent)
    {
        ArgumentNullException.ThrowIfNull(logEvent);
        if (logEvent.Level < LogEventLevel.Error || logEvent.Exception is not { } exception || Source(logEvent) is not { } source)
        {
            return;
        }

        var entry = new TelemetryEntry
        {
            ServiceComponent = ServiceComponents.QueueWorker,
            Severity = ErrorSeverities.Error,
            ExceptionClass = exception.GetType().FullName,
            Message = logEvent.RenderMessage(CultureInfo.InvariantCulture) + ": " + exception.Message,
            StackTrace = exception.StackTrace,
            RequestRoute = source,
        };
        var tenant = Guid.TryParse(Scalar(logEvent, "TenantId")?.ToString(), out var parsed) ? parsed : (Guid?)null;
        _ = _queue.Writer.TryWrite(TechnicalErrorFactory.Create(entry, tenant, clock.GetUtcNow().UtcDateTime));
    }

    private static object? Scalar(LogEvent logEvent, string name) =>
        logEvent.Properties.TryGetValue(name, out var value) && value is ScalarValue scalar ? scalar.Value : null;

    private static bool IsBackgroundWork(string source) =>
        source.StartsWith("FatturaFacile.", StringComparison.Ordinal)
        && (source.EndsWith("Runner", StringComparison.Ordinal) || source.EndsWith("HostedService", StringComparison.Ordinal));

    private static string? Source(LogEvent logEvent) =>
        Scalar(logEvent, Constants.SourceContextPropertyName) is string source && IsBackgroundWork(source)
            ? source.Split('.')[^1]
            : null;
}
