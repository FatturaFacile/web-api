// <copyright file="LiquidityManualItemsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.LiquidityPlanning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LiquidityPlanning.ManualItems;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The manual forecast items: the assumptions of the CFO projected with the flows read from the ledgers, module "liquidity_planning".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/liquidity-planning/manual-items")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LiquidityManualItemsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = LiquiditySettingsController.Module;

    /// <summary>Lists the manual forecast items by first date and label.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    [HttpGet(Name = "liquidity-planning.manual-items.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ManualItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListManualItemsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.manual_items", "Manual forecast items", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a manual forecast item. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved item.</returns>
    [HttpPost(Name = "liquidity-planning.manual-items.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManualItemDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateManualItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LiquidityPlanningPayload.ManualItemAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.manual_item_saved", "Forecast item saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a manual forecast item.</summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved item.</returns>
    [HttpPut("{id:guid}", Name = "liquidity-planning.manual-items.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManualItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateManualItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LiquidityPlanningPayload.ManualItemChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lpApi.message.manual_item_saved", "Forecast item saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a manual forecast item (soft delete).</summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{id:guid}", Name = "liquidity-planning.manual-items.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteManualItemCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
