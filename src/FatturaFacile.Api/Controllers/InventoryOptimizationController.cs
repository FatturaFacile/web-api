// <copyright file="InventoryOptimizationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.InventoryOptimization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.InventoryOptimization;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The multi-echelon inventory optimization: policies, classification, safety stock, analytics and simulation, module "inventory".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory-optimization")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryOptimizationController(ISender mediator, ResourceMessages messages) : InventoryOptimizationControllerBase(messages)
{
    /// <summary>The optimization policies.</summary>
    /// <param name="warehouseId">Warehouse filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("policies", Name = "inventory-optimization.policies.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Policies([FromQuery(Name = "warehouse_id")] Guid? warehouseId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOptimizationPoliciesQuery(warehouseId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>Saves the company default or a warehouse policy.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("policies", Name = "inventory-optimization.policies.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> SavePolicy([FromBody] SaveOptimizationPolicyCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return SavePolicyCoreAsync(body, cancellationToken);
    }

    /// <summary>Classifies the items and recalculates the stock parameters.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("recalculate", Name = "inventory-optimization.recalculate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Recalculate([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] WarehouseBody? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecalculateOptimizationCommand(body?.WarehouseId), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "recalculated", "Recalculated.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The ABC/XYZ matrix.</summary>
    /// <param name="warehouseId">Warehouse filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("matrix", Name = "inventory-optimization.matrix.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Matrix([FromQuery(Name = "warehouse_id")] Guid? warehouseId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOptimizationMatrixQuery(warehouseId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>The classified items.</summary>
    /// <param name="warehouseId">Warehouse filter.</param>
    /// <param name="quadrant">Quadrant filter.</param>
    /// <param name="search">Search by SKU or name.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("matrix/items", Name = "inventory-optimization.matrix.items")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> MatrixItems(
        [FromQuery(Name = "warehouse_id")] Guid? warehouseId,
        [FromQuery] string? quadrant,
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMatrixItemsQuery(warehouseId, quadrant, search, page, perPage), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result));
    }

    /// <summary>The seasonal indices.</summary>
    /// <param name="stockItemId">Stock item filter.</param>
    /// <param name="warehouseId">Warehouse filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("seasonal-indices", Name = "inventory-optimization.seasonal-indices.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SeasonalIndices(
        [FromQuery(Name = "stock_item_id")] Guid? stockItemId,
        [FromQuery(Name = "warehouse_id")] Guid? warehouseId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSeasonalIndicesQuery(stockItemId, warehouseId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>The safety stock and reorder parameters.</summary>
    /// <param name="warehouseId">Warehouse filter.</param>
    /// <param name="quadrant">Quadrant filter.</param>
    /// <param name="reorderStatus">Reorder status filter.</param>
    /// <param name="suggestedAction">Suggested action filter.</param>
    /// <param name="search">Search by SKU or name.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("parameters", Name = "inventory-optimization.parameters.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One parameter per query string filter.")]
    public async Task<IActionResult> Parameters(
        [FromQuery(Name = "warehouse_id")] Guid? warehouseId,
        [FromQuery] string? quadrant,
        [FromQuery(Name = "reorder_status")] string? reorderStatus,
        [FromQuery(Name = "suggested_action")] string? suggestedAction,
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListParametersQuery(warehouseId, quadrant, reorderStatus, suggestedAction, search, page, perPage), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result));
    }

    /// <summary>One parameter with its lead time samples.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("parameters/{id:guid}", Name = "inventory-optimization.parameters.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Parameter(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetParameterQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>Immobilized capital, turnover and slow or obsolete stock.</summary>
    /// <param name="warehouseId">Warehouse filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("analytics", Name = "inventory-optimization.analytics.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Analytics([FromQuery(Name = "warehouse_id")] Guid? warehouseId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOptimizationAnalyticsQuery(warehouseId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>Simulates other service levels without saving them.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("simulate", Name = "inventory-optimization.simulate")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Simulate([FromBody] ServiceLevelsBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return SimulateCoreAsync(body, cancellationToken);
    }

    /// <summary>Applies the simulated service levels to the policy.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("simulate/apply", Name = "inventory-optimization.simulate.apply")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Apply([FromBody] ServiceLevelsBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ApplyCoreAsync(body, cancellationToken);
    }

    private async Task<IActionResult> SavePolicyCoreAsync(SaveOptimizationPolicyCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "policy_saved", "Policy saved.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SimulateCoreAsync(ServiceLevelsBody body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SimulateServiceLevelsQuery(body.WarehouseId, body.ServiceLevels), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "simulated", "Simulation ready.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> ApplyCoreAsync(ServiceLevelsBody body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApplyServiceLevelsCommand(body.WarehouseId, body.ServiceLevels), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "simulation_applied", "Service levels applied.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }
}
