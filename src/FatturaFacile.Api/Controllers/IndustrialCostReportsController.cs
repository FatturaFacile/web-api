// <copyright file="IndustrialCostReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.IndustrialCosting.Reports;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The cost flows and variances of the allocation runs, module "industrial_costing".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/industrial-accounting")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IndustrialCostReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "industrial_costing";

    /// <summary>Gets the cost flow (Sankey) graph of "run_id" or of the period.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("cost-flows", Name = "industrial.cost-flows")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CostFlowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CostFlows(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCostFlowsQuery(RunFilter(), Number("period_year"), Number("period_month")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.loaded", "Record retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the standard versus actual variances of "run_id" or of the period.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("variances", Name = "industrial.variances")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<VarianceReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Variances(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVariancesQuery(RunFilter(), Number("period_year"), Number("period_month")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.loaded", "Record retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private int? Number(string name) => int.TryParse(Request.Query[name], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;

    /// <summary>Reads "run_id"; a malformed identifier names no run.</summary>
    private Guid? RunFilter()
    {
        var filters = Request.Query;
        var value = filters["run_id"].ToString();
        Guid? named = Guid.TryParse(value, out var id) ? id : Guid.Empty;
        return value.Length == 0 ? null : named;
    }
}
