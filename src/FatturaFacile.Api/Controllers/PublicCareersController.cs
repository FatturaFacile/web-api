// <copyright file="PublicCareersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The public careers page of a company: no sign-in, the careers slug selects the company and no candidate data are returned.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/careers")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.CareersPolicy)]
public sealed class PublicCareersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Shows the careers page: company name, introduction, privacy notice and the languages available. A slug that matches no enabled page answers 404.</summary>
    /// <param name="careersSlug">The careers slug of the company.</param>
    /// <param name="locale">The language of the texts: it-CH, de-CH, fr-CH, it-IT or en; another value is ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("{careersSlug}", Name = "public.careers.show")]
    [ProducesResponseType<ApiResponse<CareersPageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Show(string careersSlug, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var page = await mediator.Send(new GetCareersPageQuery(careersSlug, locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.careers_page", "Careers page", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page, message));
    }
}
