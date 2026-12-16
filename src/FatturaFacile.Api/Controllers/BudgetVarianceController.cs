// <copyright file="BudgetVarianceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Budgeting.Variance;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Budget versus actual of a version, module "budgeting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/budgeting/versions/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BudgetVarianceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "budgeting";

    /// <summary>Budget against the general ledger: through_period, group_by, account_id, cost_center_id, project_id.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("variance", Name = "budgeting.versions.variance")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BudgetVarianceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Variance(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBudgetVarianceQuery(id, Filter()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.variance", "Budget variance", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The variance split into volume and price.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("variance/decomposition", Name = "budgeting.versions.variance.decomposition")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BudgetVolumeVarianceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Decomposition(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBudgetDecompositionQuery(id, Filter()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.decomposition", "Volume and price variance", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Compares this version with the version of the "with" parameter.</summary>
    /// <param name="id">The base version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("compare", Name = "budgeting.versions.compare")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BudgetCompareDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compare(Guid id, CancellationToken cancellationToken)
    {
        var parameters = Request.Query;
        var result = await mediator.Send(new CompareBudgetVersionsQuery(id, parameters["with"], Filter()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.compare", "Version comparison", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private BudgetVarianceFilter Filter()
    {
        var query = Request.Query;
        return new BudgetVarianceFilter(query["through_period"], query["group_by"], query["account_id"], query["cost_center_id"], query["project_id"]);
    }
}
