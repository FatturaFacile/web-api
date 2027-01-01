// <copyright file="SupplierCatalogPricingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SupplierCatalogs;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The price change reports and the price comparison, module "supplier_catalog".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SupplierCatalogHttp.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierCatalogPricingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The reports.</summary>
    /// <param name="supplierId">The supplier id.</param>
    /// <param name="onlyAlerts">The only alerts.</param>
    /// <param name="page">The page number.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("price-diffs", Name = "supplier-catalog.diffs.index")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "supplier_id")] Guid? supplierId,
        [FromQuery(Name = "only_alerts")] string? onlyAlerts,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListPriceDiffsQuery(supplierId, SupplierCatalogHttp.Flag(onlyAlerts) == true, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>A report with its changes.</summary>
    /// <param name="reportId">The report identifier.</param>
    /// <param name="onlyAlerts">The only alerts.</param>
    /// <param name="promoted">The promoted.</param>
    /// <param name="minDelta">The min delta.</param>
    /// <param name="search">The search.</param>
    /// <param name="page">The page number.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The parameters are the query string of the route.")]
    [HttpGet("price-diffs/{reportId:guid}", Name = "supplier-catalog.diffs.show")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(
        Guid reportId,
        [FromQuery(Name = "only_alerts")] string? onlyAlerts,
        [FromQuery] string? promoted,
        [FromQuery(Name = "min_delta")] decimal? minDelta,
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPriceDiffQuery(reportId, SupplierCatalogHttp.Flag(onlyAlerts) == true, SupplierCatalogHttp.Flag(promoted), minDelta, search, page, perPage), cancellationToken).ConfigureAwait(false);
        var data = new { report = result.Report, items = result.Items.Items };
        var message = await messages.TranslateAsync("supplier_catalog.messages.loaded", "Data loaded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message, result.Items.ToMeta()));
    }

    /// <summary>Recalculates the sale prices of the promoted products.</summary>
    /// <param name="reportId">The report identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("price-diffs/{reportId:guid}/recalculate-margins", Name = "supplier-catalog.diffs.recalculate")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Recalculate(Guid reportId, [FromBody] RecalculateMarginsInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecalculateMarginsCommand(reportId, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.margins_recalculated", "Margins recalculated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Compares the supplier offers.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("price-comparison/evaluate", Name = "supplier-catalog.comparison.evaluate")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Evaluate([FromBody] EvaluateComparisonInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new EvaluateComparisonQuery(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.comparison_ready", "Comparison ready", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates the draft purchase orders of the chosen offers.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("price-comparison/create-purchase-orders", Name = "supplier-catalog.comparison.purchase-orders")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateOrders([FromBody] CreateComparisonOrdersInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateComparisonOrdersCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.purchase_orders_created", "Purchase orders created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
