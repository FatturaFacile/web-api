// <copyright file="ObservabilityMetricsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Observability;
using FatturaFacile.Application.Observability;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>The Prometheus scrape endpoint; never a user session, see <see cref="MetricsScrapeAccess"/>.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="options">The settings.</param>
[ApiController]
[Route("/metrics")]
[ApiVersionNeutral]
[ApiExplorerSettings(IgnoreApi = true)]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.MetricsScrapePolicy)]
public sealed class ObservabilityMetricsController(ISender mediator, IOptions<ObservabilityOptions> options) : ControllerBase
{
    /// <summary>The metrics of this instance.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exposition, 403 for an unknown scraper, or 404 when scraping is not configured.</returns>
    [HttpGet(Name = "observability.metrics")]
    public async Task<IActionResult> Metrics(CancellationToken cancellationToken)
    {
        var access = MetricsScrapeAccess.Check(options.Value, Request);
        if (access != StatusCodes.Status200OK)
        {
            return StatusCode(access);
        }

        var body = await mediator.Send(new GetMetricsExpositionQuery(), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return Content(body, PrometheusWriter.ContentType);
    }
}
