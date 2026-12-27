// <copyright file="PlatformReadinessController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Health;
using FatturaFacile.Api.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FatturaFacile.Api.Controllers;

/// <summary>Anonymous readiness probe for the load balancer; no error details are returned.</summary>
/// <param name="health">The health checks.</param>
[ApiController]
[ApiVersionNeutral]
[AllowAnonymous]
[Route("api")]
[Produces("application/json")]
[EnableRateLimiting(RateLimitingSettings.HealthPolicy)]
public sealed class PlatformReadinessController(HealthCheckService health) : ControllerBase
{
    /// <summary>Proves the dependencies answer.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 when every check passes, else 503.</returns>
    [HttpGet("readiness", Name = "platform.readiness")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Readiness(CancellationToken cancellationToken)
    {
        var report = await health.CheckHealthAsync(c => c.Tags.Contains(HealthCheckResponseWriter.ReadyTag), cancellationToken).ConfigureAwait(false);
        var checks = report.Entries.ToDictionary(
            e => e.Key,
            e => new { status = e.Value.Status == HealthStatus.Healthy ? "ok" : "fail", ms = Math.Round(e.Value.Duration.TotalMilliseconds, 2, MidpointRounding.AwayFromZero) },
            StringComparer.Ordinal);
        var ok = report.Status == HealthStatus.Healthy;
        Response.Headers.CacheControl = "no-store";
        return StatusCode(ok ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable, new { status = ok ? "ok" : "degraded", checks });
    }
}
