// <copyright file="WmsPickingWaveRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The picking wave rules of the company, module "wms" (Laravel "PickingWaveRuleController"): list, create, show, change, delete and the
/// simulation of the wave a rule would plan.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/picking/wave-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPickingWaveRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the picking wave rules by priority.</summary>
    /// <param name="warehouseId">The warehouse to keep.</param>
    /// <param name="isActive">The state to keep.</param>
    /// <param name="search">Part of the name or the code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of rules, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.picking.wave-rules.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PickingWaveRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "warehouse_id")] string? warehouseId,
        [FromQuery(Name = "is_active")] string? isActive,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPickingWaveRulesQuery(GridRequestReader.Read(Request.Query), warehouseId, isActive, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.picking_wave_rules_retrieved", "Picking wave rules", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a picking wave rule for a warehouse of the company. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The rule.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the rule.</returns>
    [HttpPost("", Name = "wms.picking.wave-rules.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingWaveRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePickingWaveRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreatePickingWaveRuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_wave_rule_created", "Picking wave rule created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(rule, message));
    }

    /// <summary>Shows a picking wave rule with its warehouse.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule with its warehouse.</returns>
    [HttpGet("{id:guid}", Name = "wms.picking.wave-rules.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingWaveRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var rule = await mediator.Send(new GetPickingWaveRuleQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_wave_rule_retrieved", "Picking wave rule retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Changes a picking wave rule; a field that is not sent stays as it is and the warehouse never changes. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule as it is now.</returns>
    [HttpPut("{id:guid}", Name = "wms.picking.wave-rules.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingWaveRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdatePickingWaveRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdatePickingWaveRuleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_wave_rule_updated", "Picking wave rule updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>Deletes a picking wave rule (soft delete). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.picking.wave-rules.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePickingWaveRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Simulates the wave an active rule would plan: the orders it takes, their totals and the orders left out. The filters of the body
    /// (all optional) win over the values of the rule; nothing is saved and no stock is held.
    /// </summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The filters, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The simulation.</returns>
    [HttpPost("{id:guid}/preview", Name = "wms.picking.wave-rules.preview")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingWavePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<PreviewPickingWaveQuery> validator,
        CancellationToken cancellationToken)
    {
        var query = await WmsPayload.PreviewPickingWaveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_wave_preview_retrieved", "Wave preview retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }
}
