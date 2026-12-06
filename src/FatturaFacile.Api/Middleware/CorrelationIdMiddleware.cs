// <copyright file="CorrelationIdMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Serilog.Context;

namespace FatturaFacile.Api.Middleware;

/// <summary>
/// Propagates the "X-Correlation-Id" header (a new one when the client sends none or an invalid one), echoes it on the
/// response and pushes it to the Serilog log context.
/// </summary>
/// <param name="next">The next middleware.</param>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    /// <summary>
    /// The correlation header.
    /// </summary>
    public const string HeaderName = "X-Correlation-Id";

    private const int MaxLength = 64;

    /// <summary>
    /// Returns the client value when it is safe to log and echo (1-64 letters, digits, '-', '_', '.'), else a new id.
    /// </summary>
    /// <param name="candidate">The client value.</param>
    /// <returns>The correlation id.</returns>
    public static string Normalize(string? candidate) =>
        candidate is { Length: > 0 and <= MaxLength } && candidate.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.')
            ? candidate
            : Guid.CreateVersion7().ToString("N");

    /// <summary>
    /// Processes the request.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>A task that completes when the request is processed.</returns>
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return InvokeCoreAsync(context);
    }

    private async Task InvokeCoreAsync(HttpContext context)
    {
        var correlationId = Normalize(context.Request.Headers[HeaderName]);
        context.TraceIdentifier = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context).ConfigureAwait(false);
        }
    }
}
