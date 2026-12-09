// <copyright file="AcademyCertificateVerificationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Academy.Certificates;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public verification of a certificate: anybody holding a code can check it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/academy/certificates")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AcademyVerificationPolicy)]
public sealed class AcademyCertificateVerificationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Confirms that a certificate exists and shows what is printed on it.</summary>
    /// <param name="certificateCode">The certificate code.</param>
    /// <param name="locale">The requested language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The printed data.</returns>
    [HttpGet("verify/{certificateCode}", Name = "academy.certificates.verify")]
    [ProducesResponseType<ApiResponse<AcademyCertificateVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Verify(string certificateCode, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyAcademyCertificateQuery(certificateCode, locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("academy.messages.loaded", "Success", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
