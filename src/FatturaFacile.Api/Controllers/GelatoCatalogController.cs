// <copyright file="GelatoCatalogController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.ArtisanalGelato;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArtisanalGelato.Ingredients;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The artisanal gelato technical ingredient catalog (global reference catalog plus tenant ingredients).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/gelato")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GelatoCatalogController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module code for artisanal gelato.</summary>
    public const string Module = "artisanal_gelato";

    /// <summary>Lists active technical ingredients, optionally filtered by category and search text.</summary>
    /// <param name="category">Optional category filter.</param>
    /// <param name="q">Optional search text against code or localized name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching ingredients.</returns>
    [HttpGet("ingredients", Name = "gelato.ingredients.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GelatoIngredientDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery] string? category,
        [FromQuery] string? q,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGelatoIngredientsQuery(category, q), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.ingredients_listed", "Ingredients retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a tenant-scoped technical ingredient.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created ingredient.</returns>
    [HttpPost("ingredients", Name = "gelato.ingredients.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoIngredientDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveGelatoIngredientCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.IngredientAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.ingredient_created", "Ingredient created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Updates a tenant-scoped technical ingredient.</summary>
    /// <param name="id">The ingredient identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated ingredient.</returns>
    [HttpPut("ingredients/{id:guid}", Name = "gelato.ingredients.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoIngredientDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveGelatoIngredientCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.IngredientAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.ingredient_updated", "Ingredient updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
