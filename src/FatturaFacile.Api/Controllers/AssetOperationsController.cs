// <copyright file="AssetOperationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AssetManagement;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AssetManagement.Allocations;
using FatturaFacile.Application.AssetManagement.Assignments;
using FatturaFacile.Application.AssetManagement.Components;
using FatturaFacile.Application.AssetManagement.Custody;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.AssetManagement.Meters;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The structure and custody of an asset: components, custodians, assignments, project allocations, meter readings and the maintenance
/// totals, module "assets" (Laravel "AssetOperationsController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/eam/assets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssetOperationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AssetCatalogController.Module;

    /// <summary>Lists the components of an asset by code (at most 200).</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The components.</returns>
    [HttpGet("{id:guid}/components", Name = "eam.assets.components.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssetComponentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Components(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListComponentsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_components", "Asset components", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Adds a component to an asset; the cost allocated to the active components cannot exceed the cost of the asset. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The component.</returns>
    [HttpPost("{id:guid}/components", Name = "eam.assets.components.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetComponentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AttachComponent(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AttachComponentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.ComponentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.component_attached", "Component attached", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Marks an active component replaced (the default), detached or failed. The body is optional. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The asset.</param>
    /// <param name="componentId">The component.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The retired component.</returns>
    [HttpPost("{id:guid}/components/{componentId:guid}/retire", Name = "eam.assets.components.retire")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetComponentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RetireComponent(Guid id, Guid componentId, [FromBody] JsonElement? body, [FromServices] IValidator<RetireComponentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.RetireComponentAsync(id, componentId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.component_retired", "Component retired", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gives an asset to a member of the company; the previous custody is returned. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The custody.</returns>
    [HttpPost("{id:guid}/custodians", Name = "eam.assets.custodians.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetCustodianDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AssignCustodian(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignCustodianCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.CustodianAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.custodian_assigned", "Custodian assigned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Assigns an asset to an employee, department, project or site; the previous active assignment is returned. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assignment.</returns>
    [HttpPost("{id:guid}/assignments", Name = "eam.assets.assignments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetAssignmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AssignAsset(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.AssignmentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_assigned", "Asset assigned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Allocates an asset to a project with its utilization rates. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocation.</returns>
    [HttpPost("{id:guid}/project-allocations", Name = "eam.assets.project_allocations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProjectAssetAllocationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AllocateToProject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AllocateAssetToProjectCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.AllocationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.project_allocated", "Asset allocated to the project", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the meter readings of an asset, latest first: query "meter_code" and the grid parameters (25 rows by default).</summary>
    /// <param name="id">The asset.</param>
    /// <param name="meterCode">The meter to list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of readings, or the distinct values of a column.</returns>
    [HttpGet("{id:guid}/meter-readings", Name = "eam.assets.meter_readings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssetMeterReadingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MeterReadings(Guid id, [FromQuery(Name = "meter_code")] string? meterCode, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMeterReadingsQuery(id, meterCode, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("assetApi.message.meter_readings", "Meter readings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Records a cumulative meter reading; it cannot be lower than the previous reading of the same meter. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reading.</returns>
    [HttpPost("{id:guid}/meter-readings", Name = "eam.assets.meter_readings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetMeterReadingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordMeterReading(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordMeterReadingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.MeterReadingAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.meter_reading_recorded", "Meter reading recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads the maintenance totals of an asset (the work orders belong to a later slice, so the figures are zero until then).</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals.</returns>
    [HttpGet("{id:guid}/maintenance-summary", Name = "eam.assets.maintenance_summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MaintenanceSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MaintenanceSummary(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMaintenanceSummaryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.maintenance_summary", "Maintenance summary", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
