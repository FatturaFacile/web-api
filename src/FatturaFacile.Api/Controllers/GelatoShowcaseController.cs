// <copyright file="GelatoShowcaseController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.ArtisanalGelato;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArtisanalGelato.Showcase;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Active showcase wells of a location and the published multi-language ingredient and allergen book.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/gelato/showcase")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GelatoShowcaseController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = GelatoCatalogController.Module;

    /// <summary>Returns the active showcase wells for a location.</summary>
    /// <param name="locationKey">The showcase location key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active wells with their assigned recipes.</returns>
    [HttpGet("{locationKey}", Name = "gelato.showcase.current")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<GelatoShowcaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Current(string locationKey, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGelatoShowcaseQuery(locationKey), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.showcase_loaded", "Showcase retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Returns the latest published allergen book and signed public QR URLs for a location.</summary>
    /// <param name="locationKey">The showcase location key.</param>
    /// <param name="locale">Optional locale filter ("it", "de", "fr", "en").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The published allergen book and public QR URLs.</returns>
    [HttpGet("{locationKey}/book", Name = "gelato.showcase.book")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<GelatoShowcaseBookViewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Book(string locationKey, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGelatoShowcaseBookQuery(locationKey, locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.showcase_book_loaded", "Allergen book retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Publishes the showcase wells and generates a versioned IT/DE/FR/EN allergen book.</summary>
    /// <param name="locationKey">The showcase location key.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The published allergen book.</returns>
    [HttpPost("{locationKey}/publish", Name = "gelato.showcase.publish")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoShowcaseBookDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Publish(
        string locationKey,
        [FromBody] JsonElement body,
        [FromServices] IValidator<PublishGelatoShowcaseCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.PublishShowcaseAsync(locationKey, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.showcase_published", "Showcase published", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
