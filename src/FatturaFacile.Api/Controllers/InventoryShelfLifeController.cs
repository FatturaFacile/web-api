// <copyright file="InventoryShelfLifeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The shelf-life dashboard, the audit log of the FEFO overrides and the expired-lot quarantine sweep (Laravel "ShelfLifeController",
/// module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/shelf-life")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryShelfLifeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Gets the shelf-life dashboard: in "meta.kpis" the lots, quantity and value of each traffic-light class (green above 90 days, yellow
    /// 30 to 90, red under 30, black expired), the value in quarantine and scrap areas and the total; in "data" the matrix of lots in bins,
    /// soonest to expire first, with the grid protocol. "traffic_light", "warehouse_id", "stock_item_id", "status" and "search" filter it.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of the matrix with the indicators, or the bare values of a values request.</returns>
    [HttpGet("dashboard", Name = "inventory.shelf-life.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ShelfLifeDashboardRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard([FromServices] IValidator<GetShelfLifeDashboardQuery> validator, CancellationToken cancellationToken)
    {
        var query = new GetShelfLifeDashboardQuery(GridRequestReader.Read(Request.Query), ShelfLifePayload.Filter(Request.Query));
        await validator.ValidateAndThrowAsync(query, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.Rows.IsValues)
        {
            return Ok(ApiResponse.Values(result.Rows.Values!));
        }

        var page = result.Rows.Page!;
        var meta = new Dictionary<string, object?>(page.ToMeta(), StringComparer.Ordinal) { ["kpis"] = result.Kpis };
        var message = await messages.TranslateAsync("inventory.shelf_life.dashboard", "Shelf-life dashboard retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Items, message, meta));
    }

    /// <summary>
    /// Lists the audit log of the manual exceptions to the FEFO sequence or to the minimum residual shelf life of a customer, the latest
    /// first, with the grid protocol. "from", "to", "stock_item_id", "override_reason_code", "violation_type", "authorized_by_user_id",
    /// "sales_order_id" and "pick_list_id" filter it.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of the log, or the bare values of a values request.</returns>
    [HttpGet("override-logs", Name = "inventory.shelf-life.override-logs")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AllocationOverrideLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OverrideLogs([FromServices] IValidator<ListAllocationOverrideLogsQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(ShelfLifePayload.OverrideLogs(InventoryQuery.AsObject(Request.Query), reader, GridRequestReader.Read(Request.Query)), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.shelf_life.override_logs", "Override log retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Runs the expired-lot quarantine sweep for the active tenant: the unpicked holds on the expired lots are released, their stock moves
    /// to the scrap area of its warehouse and the lots are marked expired. "as_of_date" treats another day as today. Only an owner or admin
    /// may. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional body.</param>
    /// <returns>What the sweep did.</returns>
    [HttpPost("run-quarantine-check", Name = "inventory.shelf-life.run-quarantine-check")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuarantineSweepDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RunQuarantineCheck([FromServices] IValidator<RunQuarantineCheckCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(ShelfLifePayload.Quarantine(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var summary = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.shelf_life.quarantine_checked", "Expired lots set apart successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }
}
