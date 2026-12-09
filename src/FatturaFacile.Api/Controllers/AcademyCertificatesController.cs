// <copyright file="AcademyCertificatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Academy.Certificates;
using FatturaFacile.Application.Academy.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The certificate PDF of the caller.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/academy/tracks")]
[RequireTenantContext]
public sealed class AcademyCertificatesController(ISender mediator) : ControllerBase
{
    /// <summary>Downloads the certificate of a completed track, with a QR code to the public verification.</summary>
    /// <param name="trackId">The track.</param>
    /// <param name="locale">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("{trackId:guid}/certificate", Name = "academy.certificates.download")]
    [ModuleAccess(AcademyModule.Name)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Download(Guid trackId, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var verification = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/api/v1/academy/certificates/verify/";
        var file = await mediator.Send(new DownloadAcademyCertificateQuery(trackId, verification, locale), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), "application/pdf", file.FileName);
    }
}
