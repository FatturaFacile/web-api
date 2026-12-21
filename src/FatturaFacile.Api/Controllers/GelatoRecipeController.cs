// <copyright file="GelatoRecipeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.ArtisanalGelato;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Application.ArtisanalGelato.Recipes;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Artisanal gelato recipes and ganache water activity calculation.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/gelato")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GelatoRecipeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = GelatoCatalogController.Module;

    /// <summary>Computes the Norrish water activity and estimated shelf life of a ganache formulation.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ganache water activity calculation result.</returns>
    [HttpPost("ganache/calculate", Name = "gelato.ganache.calculate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GanacheCalculationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ganache(
        [FromBody] JsonElement body,
        [FromServices] IValidator<CalculateGanacheCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.GanacheAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.ganache_calculated", "Ganache water activity calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists balanced gelato recipes ordered by code, optionally filtered by kind.</summary>
    /// <param name="kind">Optional recipe kind filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching recipes.</returns>
    [HttpGet("recipes", Name = "gelato.recipes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GelatoRecipeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] string? kind, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGelatoRecipesQuery(kind), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.recipes_listed", "Recipes retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
