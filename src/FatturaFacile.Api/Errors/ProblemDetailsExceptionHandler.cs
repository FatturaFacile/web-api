// <copyright file="ProblemDetailsExceptionHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Siem;
using Microsoft.AspNetCore.Diagnostics;

namespace FatturaFacile.Api.Errors;

/// <summary>
/// Global <see cref="IExceptionHandler"/>: every exception becomes an RFC 9457 problem response. Expected (domain)
/// failures are logged at debug level, unexpected ones as errors; the details of a server error are never disclosed.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class ProblemDetailsExceptionHandler(ILogger<ProblemDetailsExceptionHandler> logger) : IExceptionHandler
{
    /// <inheritdoc/>
    public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);
        return TryHandleCoreAsync(httpContext, exception);
    }

    [LoggerMessage(EventId = 3000, Level = LogLevel.Error, Message = "Unhandled exception while processing {Method} {Path}")]
    private static partial void LogUnhandled(ILogger logger, Exception exception, string method, string path);

    [LoggerMessage(EventId = 3001, Level = LogLevel.Debug, Message = "Request failed with {Status} ({Code})")]
    private static partial void LogHandled(ILogger logger, int status, string code);

    private async ValueTask<bool> TryHandleCoreAsync(HttpContext httpContext, Exception exception)
    {
        var problem = ProblemMapper.FromException(exception);
        if (problem.Status >= StatusCodes.Status500InternalServerError && problem.RetryAfterSeconds is null)
        {
            LogUnhandled(logger, exception, httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            LogHandled(logger, problem.Status, problem.Code);
        }

        var writer = httpContext.RequestServices.GetRequiredService<ProblemResponseWriter>();
        if (httpContext.RequestServices.GetService<ServerErrorRecorder>() is { } recorder)
        {
            await recorder.RecordAsync(httpContext, exception, problem.Status).ConfigureAwait(false);
        }

        await writer.WriteAsync(httpContext, problem, exception).ConfigureAwait(false);
        return true;
    }
}
