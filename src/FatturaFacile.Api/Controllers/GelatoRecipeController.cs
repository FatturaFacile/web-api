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

    /// <summary>Creates a balanced gelato recipe and computes its physico-chemical vector.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created recipe with its lines.</returns>
    [HttpPost("recipes", Name = "gelato.recipes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoRecipeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveGelatoRecipeCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.SaveRecipeAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.recipe_created", "Recipe created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Computes real-time balancing metrics (preview) or runs the constrained auto-balance solver.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview metrics or auto-balance solution.</returns>
    [HttpPost("recipes/balance", Name = "gelato.recipes.balance")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoBalanceResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Balance(
        [FromBody] JsonElement body,
        [FromServices] IValidator<BalanceGelatoRecipeCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.BalanceRecipeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.recipe_balanced", "Recipe balanced.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Retrieves a balanced gelato recipe with its lines.</summary>
    /// <param name="id">The recipe identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipe with its lines.</returns>
    [HttpGet("recipes/{id:guid}", Name = "gelato.recipes.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<GelatoRecipeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGelatoRecipeQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.recipe_retrieved", "Recipe retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Replaces a balanced gelato recipe and recomputes its physico-chemical vector.</summary>
    /// <param name="id">The recipe identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated recipe with its lines.</returns>
    [HttpPut("recipes/{id:guid}", Name = "gelato.recipes.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoRecipeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveGelatoRecipeCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.SaveRecipeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.recipe_updated", "Recipe updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Clones a balanced gelato recipe and its lines under a new code.</summary>
    /// <param name="id">The source recipe identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cloned recipe with its lines.</returns>
    [HttpPost("recipes/{id:guid}/clone", Name = "gelato.recipes.clone")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoRecipeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Clone(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<CloneGelatoRecipeCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.CloneRecipeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.recipe_cloned", "Recipe cloned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Stores or refreshes the chocolate ganache spec and tempering curve validation for a recipe.</summary>
    /// <param name="id">The recipe identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved ganache spec, water activity calculation, and tempering validation.</returns>
    [HttpPut("recipes/{id:guid}/ganache-spec", Name = "gelato.ganache.spec")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoSaveGanacheSpecResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveGanacheSpec(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveGanacheSpecCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.SaveGanacheSpecAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.ganache_spec_saved", "Ganache spec saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Scales a balanced gelato recipe to a target batch weight in grams.</summary>
    /// <param name="id">The recipe identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scaled lines and batch food cost.</returns>
    [HttpPost("recipes/{id:guid}/scale", Name = "gelato.recipes.scale")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoScaledRecipeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Scale(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<ScaleGelatoRecipeCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.ScaleRecipeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.recipe_scaled", "Recipe scaled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
