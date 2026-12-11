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
using FatturaFacile.Application.Inventory.Counts;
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

    /// <summary>
    /// Creates or updates one plan per ABC class (A, B, C) of a warehouse (owner or admin) with the cadence of the counting policy.
    /// Existing plans are updated, new ones are due at once. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The warehouse, the optional zone and whether the sessions freeze the stock.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plans of the classes A, B and C.</returns>
    [HttpPost("generate", Name = "inventory.cycle-count-plans.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CycleCountPlanDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate([FromBody] JsonElement body, [FromServices] IValidator<GenerateCycleCountPlansCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.GeneratePlans(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var plans = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.cycle_count_plans.generated", "Cycle count plans generated successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(plans, message));
    }

    /// <summary>
    /// Runs every active plan that is due today or earlier (or never ran). Plans that cannot run (previous count still open, nothing
    /// in scope) are skipped. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of count sessions opened.</returns>
    [HttpPost("run-due", Name = "inventory.cycle-count-plans.run-due")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CycleCountRunDueDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RunDue(CancellationToken cancellationToken)
    {
        var opened = await mediator.Send(new RunDueCycleCountPlansCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.cycle_count_plans.run_due", "Due cycle count plans run successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new CycleCountRunDueDto(opened), message));
    }

    /// <summary>
    /// Changes a plan (owner or admin): only the fields that are sent change.
    /// </summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed plan.</returns>
    [HttpPut("{id:guid}", Name = "inventory.cycle-count-plans.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CycleCountPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCycleCountPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.UpdatePlan(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var plan = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.cycle_count_plans.updated", "Cycle count plan updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }

    /// <summary>
    /// Deletes a plan (owner or admin). The sessions it already opened are kept.
    /// </summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "inventory.cycle-count-plans.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCycleCountPlanCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.cycle_count_plans.deleted", "Cycle count plan deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Runs a plan now: opens a count session for the items in its scope and schedules the next run. A plan that is inactive, whose
    /// previous count is still open or that has no item with stock is a 422. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count session with its lines.</returns>
    [HttpPost("{id:guid}/run", Name = "inventory.cycle-count-plans.run")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run(Guid id, CancellationToken cancellationToken)
    {
        var session = await mediator.Send(new RunCycleCountPlanCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.cycle_count_plans.run", "Cycle count plan run successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(session, message));
    }
}
