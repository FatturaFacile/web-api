// <copyright file="HealthCheckResponseWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FatturaFacile.Api.Health;

/// <summary>
/// JSON writer of the health endpoints: overall status, total duration and per-check status (no exception details).
/// </summary>
public static class HealthCheckResponseWriter
{
    /// <summary>
    /// The tag of the liveness checks.
    /// </summary>
    public const string LiveTag = "live";

    /// <summary>
    /// The tag of the readiness checks.
    /// </summary>
    public const string ReadyTag = "ready";

    /// <summary>
    /// Builds the response payload of a report.
    /// </summary>
    /// <param name="report">The health report.</param>
    /// <returns>The payload.</returns>
    public static object BuildPayload(HealthReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return new
        {
            status = report.Status.ToString(),
            duration_ms = Math.Round(report.TotalDuration.TotalMilliseconds, 2, MidpointRounding.AwayFromZero),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description,
                duration_ms = Math.Round(entry.Value.Duration.TotalMilliseconds, 2, MidpointRounding.AwayFromZero),
            }),
        };
    }

    /// <summary>
    /// Writes the report as JSON.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="report">The health report.</param>
    /// <returns>A task that completes when the response is written.</returns>
    public static Task WriteAsync(HttpContext context, HealthReport report)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Response.ContentType = "application/json; charset=utf-8";
        return context.Response.WriteAsync(JsonSerializer.Serialize(BuildPayload(report)), context.RequestAborted);
    }
}
