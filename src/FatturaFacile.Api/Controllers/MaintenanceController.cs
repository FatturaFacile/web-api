// <copyright file="MaintenanceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AssetManagement;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Preventive maintenance plans and work orders, module "assets" (Laravel "MaintenanceController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/eam/maintenance")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MaintenanceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AssetCatalogController.Module;

    /// <summary>Lists the plans by next due date: query "asset_id", "active" and the grid parameters.</summary>
    /// <param name="assetId">Only this asset.</param>
    /// <param name="active">Only the active ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of plans, or the distinct values of a column.</returns>
    [HttpGet("plans", Name = "eam.maintenance.plans.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MaintenancePlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Plans([FromQuery(Name = "asset_id")] string? assetId, [FromQuery] string? active, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMaintenancePlansQuery(assetId, active, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("assetApi.message.maintenance_plans", "Maintenance plans", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a plan triggered by time, meter or both. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    [HttpPost("plans", Name = "eam.maintenance.plans.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MaintenancePlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StorePlan([FromBody] JsonElement body, [FromServices] IValidator<CreateMaintenancePlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MaintenancePayload.PlanAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.maintenance_plan_saved", "Maintenance plan saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the active asset plans due by a date: query "as_of" (today by default).</summary>
    /// <param name="asOf">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The due plans.</returns>
    [HttpGet("plans/due", Name = "eam.maintenance.plans.due")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MaintenancePlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DuePlans([FromQuery(Name = "as_of")] string? asOf, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDueMaintenancePlansQuery(asOf), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.maintenance_plans_due", "Due maintenance plans", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan found or saved.</returns>
    [HttpGet("plans/{id:guid}", Name = "eam.maintenance.plans.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MaintenancePlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowPlan(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMaintenancePlanQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.maintenance_plan", "Maintenance plan", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a plan. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan found or saved.</returns>
    [HttpPut("plans/{id:guid}", Name = "eam.maintenance.plans.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MaintenancePlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdatePlan(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateMaintenancePlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MaintenancePayload.PlanChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.maintenance_plan_saved", "Maintenance plan saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Opens the work order of an active asset plan. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The work order.</returns>
    [HttpPost("plans/{id:guid}/work-orders", Name = "eam.maintenance.plans.work_orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MaintenanceWorkOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GenerateWorkOrder(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<GenerateWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MaintenancePayload.GenerateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.work_order_created", "Work order created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the work orders, latest first: query "status", "asset_id", "maintenance_type" and the grid parameters.</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="assetId">Only this asset.</param>
    /// <param name="maintenanceType">Only this type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of work orders, or the distinct values of a column.</returns>
    [HttpGet("work-orders", Name = "eam.maintenance.work_orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MaintenanceWorkOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> WorkOrders(
        [FromQuery] string? status,
        [FromQuery(Name = "asset_id")] string? assetId,
        [FromQuery(Name = "maintenance_type")] string? maintenanceType,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWorkOrdersQuery(status, assetId, maintenanceType, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("assetApi.message.work_orders", "Work orders", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a work order; a corrective, emergency or critical one puts the asset under maintenance. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The work order.</returns>
    [HttpPost("work-orders", Name = "eam.maintenance.work_orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MaintenanceWorkOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreWorkOrder([FromBody] JsonElement body, [FromServices] IValidator<CreateWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MaintenancePayload.WorkOrderAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.work_order_created", "Work order created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a work order with its spare parts.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting work order.</returns>
    [HttpGet("work-orders/{id:guid}", Name = "eam.maintenance.work_orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MaintenanceWorkOrderDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowWorkOrder(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWorkOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.work_order", "Work order", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Starts a scheduled work order; with "stops_asset" (default true) the downtime begins. Send an "Idempotency-Key" header.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting work order.</returns>
    [HttpPost("work-orders/{id:guid}/start", Name = "eam.maintenance.work_orders.start")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MaintenanceWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StartWorkOrder(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<StartWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MaintenancePayload.StartAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.work_order_started", "Work order started", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Issues a spare part from the inventory at its cost price. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued part.</returns>
    [HttpPost("work-orders/{id:guid}/parts", Name = "eam.maintenance.work_orders.parts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkOrderPartDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConsumePart(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConsumeWorkOrderPartCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MaintenancePayload.PartAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.work_order_part_issued", "Part issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Completes a work order with costs and downtime; "capitalize_as_upgrade" adds the cost to the asset and posts it. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting work order.</returns>
    [HttpPost("work-orders/{id:guid}/complete", Name = "eam.maintenance.work_orders.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MaintenanceWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CompleteWorkOrder(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<CompleteWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MaintenancePayload.CompleteAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.work_order_completed", "Work order completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cancels a work order without issued parts. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting work order.</returns>
    [HttpPost("work-orders/{id:guid}/cancel", Name = "eam.maintenance.work_orders.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MaintenanceWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CancelWorkOrder(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<CancelWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MaintenancePayload.CancelAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.work_order_cancelled", "Work order cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
