// <copyright file="WmsSlottingRulesController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.SlottingRules;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The slotting rules of the warehouses, module "wms" (Laravel "SlottingRuleController"): list, create, show, change and delete.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/slotting-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsSlottingRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the slotting rules by priority.</summary>
    /// <param name="warehouseId">The warehouse to keep.</param>
    /// <param name="abcClass">The ABC class to keep ("A", "B" or "C").</param>
    /// <param name="isActive">The state to keep.</param>
    /// <param name="search">Part of the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of rules, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.slotting-rules.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SlottingRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "warehouse_id")] string? warehouseId,
        [FromQuery(Name = "abc_class")] string? abcClass,
        [FromQuery(Name = "is_active")] string? isActive,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSlottingRulesQuery(GridRequestReader.Read(Request.Query), warehouseId, abcClass, isActive, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.slotting_rules_retrieved", "Slotting rules", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a slotting rule for a warehouse of the company. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The rule.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the rule.</returns>
    [HttpPost("", Name = "wms.slotting-rules.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SlottingRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSlottingRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreateSlottingRuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.slotting_rule_created", "Slotting rule created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(rule, message));
    }

    /// <summary>Shows a slotting rule with its warehouse.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule with its warehouse.</returns>
    [HttpGet("{id:guid}", Name = "wms.slotting-rules.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<SlottingRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var rule = await mediator.Send(new GetSlottingRuleQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.slotting_rule_retrieved", "Slotting rule retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Changes a slotting rule; a field that is not sent stays as it is and the warehouse never changes. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule as it is now.</returns>
    [HttpPut("{id:guid}", Name = "wms.slotting-rules.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SlottingRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSlottingRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdateSlottingRuleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.slotting_rule_updated", "Slotting rule updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>Deletes a slotting rule (soft delete). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.slotting-rules.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSlottingRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
