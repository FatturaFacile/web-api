// <copyright file="PlatformHealthController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>Anonymous liveness probe for the load balancer.</summary>
/// <param name="time">The clock.</param>
[ApiController]
[ApiVersionNeutral]
[AllowAnonymous]
[Route("api")]
[Produces("application/json")]
[EnableRateLimiting(RateLimitingSettings.HealthPolicy)]
public sealed class PlatformHealthController(TimeProvider time) : ControllerBase
{
    /// <summary>Proves the process answers.</summary>
    /// <returns>The status and time.</returns>
    [HttpGet("health", Name = "platform.health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health() => Ok(new { status = "ok", time = time.GetUtcNow() });
}
