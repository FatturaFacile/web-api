// <copyright file="RequestMetricsMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using FatturaFacile.Application.Observability;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Observability;

/// <summary>Counts the API requests for the Prometheus scrape.</summary>
/// <param name="next">The next middleware.</param>
/// <param name="registry">The counters.</param>
/// <param name="options">The settings.</param>
public sealed class RequestMetricsMiddleware(RequestDelegate next, MetricsRegistry registry, IOptions<ObservabilityOptions> options)
{
    /// <summary>Runs the request, then counts it.</summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>A task.</returns>
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return options.Value.MetricsEnabled && context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase)
            ? InvokeCoreAsync(context)
            : next(context);
    }

    private async Task InvokeCoreAsync(HttpContext context)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            await next(context).ConfigureAwait(false);
        }
        finally
        {
            var template = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText;
            registry.Record(
                context.Request.Method,
                template is null ? "unmatched" : "/" + template.TrimStart('/'),
                context.Response.StatusCode,
                watch.Elapsed.TotalMilliseconds);
        }
    }
}
