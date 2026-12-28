// <copyright file="ServerErrorRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Siem;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Siem;

/// <summary>Stores the failures of the API, sanitized and correlated by trace. Recording never raises another error.</summary>
/// <param name="ledger">The ledger.</param>
/// <param name="client">The client of the request.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings.</param>
/// <param name="logger">The logger.</param>
public sealed partial class ServerErrorRecorder(
    ISiemLedger ledger,
    ISiemClientContext client,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IOptions<SiemOptions> options,
    ILogger<ServerErrorRecorder> logger)
{
    private static readonly int[] Ignored = [401, 403, 404, 405, 419, 422, 429];

    /// <summary>Records a failed request, unless its status only answers a bad request.</summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="exception">The failure.</param>
    /// <param name="status">The status of the response.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(HttpContext context, Exception exception, int status)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(exception);
        return options.Value.Enabled && !Ignored.Contains(status)
            ? RecordCoreAsync(context, exception, status)
            : Task.CompletedTask;
    }

    [LoggerMessage(EventId = 3103, Level = LogLevel.Warning, Message = "The technical error could not be stored")]
    private static partial void NotStored(ILogger logger, Exception exception);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Recording an error must not hide the error.")]
    private async Task RecordCoreAsync(HttpContext context, Exception exception, int status)
    {
        try
        {
            var entry = new TelemetryEntry
            {
                TraceId = client.TraceId,
                SpanId = TraceContext.SpanId(client.Header("traceparent")),
                ServiceComponent = ServiceComponents.CoreApiLaravel,
                Severity = status >= 500 ? ErrorSeverities.Error : ErrorSeverities.Warning,
                ExceptionClass = exception.GetType().FullName,
                Message = exception.Message,
                StackTrace = exception.StackTrace,
                RequestRoute = $"{context.Request.Method} {context.Request.Path}",
                HttpStatusCode = status,
            };
            await ledger.AddErrorsAsync([TechnicalErrorFactory.Create(entry, tenants.TenantId, clock.UtcNow)], CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception failure)
        {
            NotStored(logger, failure);
        }
    }
}
