// <copyright file="GelatoPublicShowcaseController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ArtisanalGelato;
using FatturaFacile.Application.ArtisanalGelato.Showcase;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Customer-facing QR allergen book behind a signed URL (no bearer token, no tenant header).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
/// <param name="signer">The signed URL verifier.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/gelato/{tenantId:guid}/showcase")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ReportTrackingPolicy)]
public sealed class GelatoPublicShowcaseController(
    ISender mediator,
    ResourceMessages messages,
    ReportLinkSigner signer) : ControllerBase
{
    /// <summary>Returns the published allergen book for the requested tenant and showcase location.</summary>
    /// <param name="tenantId">The tenant identifier.</param>
    /// <param name="locationKey">The showcase location key.</param>
    /// <param name="locale">Optional locale filter ("it", "de", "fr", "en").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The published allergen book.</returns>
    [HttpGet("{locationKey}/book", Name = "gelato.public.book")]
    [ProducesResponseType<ApiResponse<GelatoShowcaseBookViewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> PublicBook(
        Guid tenantId,
        string locationKey,
        [FromQuery] string? locale,
        CancellationToken cancellationToken)
    {
        EnsureSigned();

        var result = await mediator.Send(new GetPublicGelatoShowcaseBookQuery(tenantId, locationKey, locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.showcase_book_loaded", "Allergen book retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private void EnsureSigned()
    {
        var query = Request.Query.SelectMany(pair =>
            pair.Value.Select(value => new KeyValuePair<string, string>(pair.Key, value ?? string.Empty)));
        if (!signer.IsValid(Request.Path.Value ?? string.Empty, query))
        {
            throw ArtisanalGelatoErrors.InvalidPublicSignature();
        }
    }
}
