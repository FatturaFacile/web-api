// <copyright file="ReportTrackingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Reports.Tracking;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public tracking and one-click unsubscribe links of the scheduled ERP report mails (Laravel "ReportTrackingController"):
/// no sign-in, the signature of the link is the credential.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
/// <param name="signer">The link signer.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reports")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ReportTrackingPolicy)]
public sealed class ReportTrackingController(ISender mediator, ResourceMessages messages, ReportLinkSigner signer) : ControllerBase
{
    private static readonly byte[] TransparentGif = Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7");

    /// <summary>Records an open of the mail and answers with a transparent 1x1 GIF.</summary>
    /// <param name="delivery">The delivery.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pixel.</returns>
    [HttpGet("track/open/{delivery:guid}", Name = "reports.track.open")]
    [Produces("image/gif")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "image/gif")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TrackOpen(Guid delivery, CancellationToken cancellationToken)
    {
        EnsureSigned();
        _ = await mediator.Send(new RecordReportOpenCommand(delivery), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate, max-age=0";
        Response.Headers.Pragma = "no-cache";
        return File(TransparentGif, "image/gif");
    }

    /// <summary>Records a followed link of the mail and redirects to an allowed page of the web application.</summary>
    /// <param name="delivery">The delivery.</param>
    /// <param name="target">The requested page, "/dashboard" by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The redirect.</returns>
    [HttpGet("track/click/{delivery:guid}", Name = "reports.track.click")]
    [SuppressMessage("Security", "SCS0027:Open Redirect", Justification = "The target is reduced to an allowed path of the configured web application by ReportClickTargets before the address is built.")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TrackClick(Guid delivery, [FromQuery] string? target, CancellationToken cancellationToken)
    {
        EnsureSigned();
        var location = await mediator.Send(new RecordReportClickCommand(delivery, target), cancellationToken).ConfigureAwait(false);
        return Redirect(location);
    }

    /// <summary>Unsubscribes the owner of a preference from the scheduled reports (also the RFC 8058 one-click POST).</summary>
    /// <param name="preference">The preference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpGet("unsubscribe/{preference:guid}", Name = "reports.unsubscribe")]
    [HttpPost("unsubscribe/{preference:guid}")]
    [Produces("application/json")]
    [ProducesResponseType<ApiResponse<UnsubscribedDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unsubscribe(Guid preference, CancellationToken cancellationToken)
    {
        EnsureSigned();
        var result = await mediator.Send(new UnsubscribeReportCommand(preference), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.unsubscribed", "You have been unsubscribed from scheduled ERP daily reports.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private void EnsureSigned()
    {
        var query = Request.Query.SelectMany(pair => pair.Value.Select(value => new KeyValuePair<string, string>(pair.Key, value ?? string.Empty)));
        if (!signer.IsValid(Request.Path.Value ?? string.Empty, query))
        {
            throw ReportErrors.InvalidSignature();
        }
    }
}
