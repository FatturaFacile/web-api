// <copyright file="InventoryCycleCountPlansController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.CountPlans;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The cycle count plans of the active tenant (Laravel "CycleCountController", module "inventory"): listing and creating the plans that
/// count an ABC class of a warehouse every interval.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/cycle-count-plans")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryCycleCountPlansController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the cycle count plans by name, optionally of one warehouse.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plans.</returns>
    [HttpGet("", Name = "inventory.cycle-count-plans.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CycleCountPlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (warehouse, requested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var plans = await mediator.Send(new ListCycleCountPlansQuery(warehouse, requested), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.cycle_count_plans.listed", "Cycle count plans retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plans, message));
    }

    /// <summary>
    /// Creates a cycle count plan (owner or admin). The first run is due at once unless "next_run_on" is given. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The warehouse, name, interval and optional scope.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    [HttpPost("", Name = "inventory.cycle-count-plans.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CycleCountPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCycleCountPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.Plan(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var plan = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.cycle_count_plans.created", "Cycle count plan created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(plan, message));
    }
}
