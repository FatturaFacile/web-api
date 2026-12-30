// <copyright file="OcrSourceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Middleware;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Application.Reports.Links;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The signed download of the source file of a job, for the viewer of the review screen.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="signer">The signer of the links.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ocr-inbox-downloads")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.OcrSourcePolicy)]
public sealed class OcrSourceController(ISender mediator, ReportLinkSigner signer) : ControllerBase
{
    /// <summary>Streams the source file of a job. The signature of the link, which expires after a few minutes, is the only credential.</summary>
    /// <param name="job">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The signature of the link is not valid or has expired.</exception>
    [HttpGet("{job:guid}", Name = "ocr-inbox.source")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid job, CancellationToken cancellationToken)
    {
        var query = Request.Query.SelectMany(pair => pair.Value.Select(value => new KeyValuePair<string, string>(pair.Key, value ?? string.Empty)));
        if (!signer.IsValid(Request.Path.Value ?? string.Empty, query))
        {
            throw OcrErrors.InvalidSignature();
        }

        var file = await mediator.Send(new GetOcrSourceQuery(job), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        HttpContext.Items[SecurityHeadersMiddleware.ContentSecurityPolicyItem] = "default-src 'none'; sandbox";
        Response.Headers.ContentDisposition = $"inline; filename*=UTF-8''{Uri.EscapeDataString(file.FileName)}";
        return File(file.Content.ToArray(), file.ContentType);
    }
}
