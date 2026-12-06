// <copyright file="LoggingBehavior.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Behaviors;

/// <summary>
/// Outermost pipeline behavior: logs every request with its outcome and duration (structured, Serilog-friendly).
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
/// <param name="logger">The logger.</param>
public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    /// <inheritdoc/>
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        return HandleCoreAsync(next, cancellationToken);
    }

    private async Task<TResponse> HandleCoreAsync(RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var started = Stopwatch.GetTimestamp();
        var succeeded = false;
        try
        {
            var response = await next(cancellationToken).ConfigureAwait(false);
            succeeded = true;
            return response;
        }
        finally
        {
            var elapsed = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            if (succeeded)
            {
                BehaviorLog.RequestHandled(logger, requestName, elapsed);
            }
            else
            {
                BehaviorLog.RequestFailed(logger, requestName, elapsed);
            }
        }
    }
}
