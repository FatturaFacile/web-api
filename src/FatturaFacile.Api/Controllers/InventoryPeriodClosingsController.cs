// <copyright file="InventoryPeriodClosingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Periods;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Monthly inventory closings of the active tenant (Laravel "InventoryPeriodClosingController", module "inventory"): the valuation freeze
/// per warehouse, the ledger reconciliation and the audited reopening.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/period-closings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryPeriodClosingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the closings, newest period first, with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of closings, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.period-closings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryPeriodClosingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (warehouse, requested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var query = new ListInventoryPeriodClosingsQuery(GridRequestReader.Read(Request.Query), InventoryQuery.Text(Request.Query, "period"), warehouse, requested, InventoryQuery.Text(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.period_closings.listed", "Inventory period closings retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Closes a period for one warehouse, or for every active warehouse that is not closed yet. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The period and the optional warehouse.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closings made (201), or an empty list (200) when every warehouse was closed already.</returns>
    [HttpPost("", Name = "inventory.period-closings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryPeriodClosingDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryPeriodClosingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<ClosePeriodCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(PeriodPayload.Close(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var made = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.period_closings.closed", "Inventory period closed successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(made.Count == 0 ? StatusCodes.Status200OK : StatusCodes.Status201Created, ApiResponse.Success(made, message));
    }

    /// <summary>
    /// Gets a closing with its valuation lines.
    /// </summary>
    /// <param name="id">The closing to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing.</returns>
    [HttpGet("{id:guid}", Name = "inventory.period-closings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InventoryPeriodClosingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var closing = await mediator.Send(new GetInventoryPeriodClosingQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.period_closings.retrieved", "Inventory period closing retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(closing, message));
    }

    /// <summary>
    /// Reopens a closed period: only the latest closed period of its warehouse, with a reason. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The closing to reopen.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reopened closing.</returns>
    [HttpPost("{id:guid}/reopen", Name = "inventory.period-closings.reopen")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryPeriodClosingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reopen(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ReopenInventoryPeriodCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(PeriodPayload.Reopen(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var closing = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.period_closings.reopened", "Inventory period reopened successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(closing, message));
    }
}
