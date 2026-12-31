// <copyright file="AnalyticsReportDownloadsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Analytics;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application.Analytics.Schedules;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The signed downloads of the export files: the signature is the credential.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/report-downloads")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ReportDownloadPolicy)]
public sealed class AnalyticsReportDownloadsController(ISender mediator) : ControllerBase
{
    /// <summary>The stored file of a run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="signature">The signature of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("analytics/{run:guid}", Name = "analytics.exports.download")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid run, [FromQuery] string? signature, CancellationToken cancellationToken)
    {
        var export = await mediator.Send(new DownloadExportQuery(run, signature), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "private, no-store";
        return File(export.Content.ToArray(), AnalyticsContentTypes.Of(export.FileName), export.FileName);
    }
}
