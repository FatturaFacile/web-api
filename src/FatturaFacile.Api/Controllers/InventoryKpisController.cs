// <copyright file="InventoryKpisController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The inventory KPIs of the active tenant (Laravel "StockValuationController::kpis", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/kpis")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryKpisController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Computes the inventory KPIs of a period: stock value at both ends, consumption, turnover, coverage in days, dead stock (on
    /// hand without consumption for "dead_stock_days") and count accuracy. "from" and "to" are required days and "to" is not after today.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The KPIs.</returns>
    [HttpGet("", Name = "inventory.kpis")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<ApiResponse<InventoryKpisDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromServices] IValidator<GetInventoryKpisQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(ValuationPayload.Kpis(InventoryQuery.AsObject(Request.Query), reader), validator, cancellationToken).ConfigureAwait(false);
        var kpis = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.valuation.kpis", "Inventory KPIs retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(kpis, message));
    }
}
