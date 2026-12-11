// <copyright file="InventoryPutawayController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Movements;
using FatturaFacile.Application.Inventory.Putaway;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Putaway of the active tenant (Laravel "PutawayController", module "inventory"): suggests the bins for incoming stock and moves the
/// stock from its receiving or staging bin to its storage bin.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/putaway")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryPutawayController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Puts stock away: moves it from a receiving or staging bin to the destination bin (or else the best suggestion) as a "PUTAWAY"
    /// movement. Stock in quarantine, a destination that is locked, not storable, in another warehouse or without capacity, and
    /// missing stock are a 422. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The source bin, item, quantity and optional destination bin and lot.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement that was recorded.</returns>
    [HttpPost("", Name = "inventory.putaway.execute")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Execute([FromBody] JsonElement body, [FromServices] IValidator<ExecutePutawayCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(PutawayPayload.Execute(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var movement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.putaway.executed", "Stock put away successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(movement, message));
    }

    /// <summary>
    /// Suggests the bins where incoming stock should be stored, best first. Read-only: nothing moves.
    /// </summary>
    /// <param name="body">The warehouse, item, quantity and optional lot, limit, temperature control, packaging unit and ABC class.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggested bins.</returns>
    [HttpPost("suggest", Name = "inventory.putaway.suggest")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PutawaySuggestionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Suggest([FromBody] JsonElement body, [FromServices] IValidator<SuggestPutawayQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(PutawayPayload.Suggest(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var suggestions = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.putaway.suggested", "Putaway suggestions retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(suggestions, message));
    }
}
