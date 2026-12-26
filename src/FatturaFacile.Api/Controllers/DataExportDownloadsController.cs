// <copyright file="DataExportDownloadsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application.DataExport;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The download of a stored export: no sign-in, the signature of the expiring link is the credential.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/export-downloads")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ReportDownloadPolicy)]
public sealed class DataExportDownloadsController(ISender mediator) : ControllerBase
{
    /// <summary>The stored file of an export.</summary>
    /// <param name="job">The export.</param>
    /// <param name="signature">The signature of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{job:guid}", Name = "exports.download")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid job, [FromQuery] string? signature, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadExportJobCommand(job, signature), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "private, no-store";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
