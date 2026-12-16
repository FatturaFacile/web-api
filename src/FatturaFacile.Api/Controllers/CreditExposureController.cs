// <copyright file="CreditExposureController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CreditManagement.Dashboard;
using FatturaFacile.Application.CreditManagement.Exposure;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The credit dashboard, the worklist of the collectors, the exposure of the customers and the ageing, module "credit-management".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/credit-management")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CreditExposureController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CreditScorecardController.Module;

    /// <summary>
    /// Gets the credit dashboard: the DSO, the receivables and the overdue by ageing bucket, the customers over their limit,
    /// the cases, promises and disputes, the pending limit requests, the rating distribution, the insurance and the top overdue
    /// customers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("dashboard", Name = "credit-management.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CreditDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCreditDashboardQuery(), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the cases still being worked, the ones with an action due first, then by priority and amount; not paged. Query
    /// filters: mine (the cases of the current user), collector_id, due_only (an action due today or earlier).
    /// </summary>
    /// <param name="mine">Keeps the cases of the current user.</param>
    /// <param name="collectorId">Keeps the cases of a collector.</param>
    /// <param name="dueOnly">Keeps the cases with an action due.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The worklist.</returns>
    [HttpGet("worklist", Name = "credit-management.worklist")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorklistItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Worklist([FromQuery(Name = "mine")] string? mine, [FromQuery(Name = "collector_id")] string? collectorId, [FromQuery(Name = "due_only")] string? dueOnly, CancellationToken cancellationToken)
    {
        var query = new GetWorklistQuery(QueryFlags.Parse(mine) ?? false, collectorId, QueryFlags.Parse(dueOnly) ?? false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the exposure of every customer with open receivables, the highest first; not paged. Query filter: over_limit_only.</summary>
    /// <param name="overLimitOnly">Keeps the customers above their credit limit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exposures.</returns>
    [HttpGet("exposures", Name = "credit-management.exposures.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExposureDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Exposures([FromQuery(Name = "over_limit_only")] string? overLimitOnly, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExposuresQuery(QueryFlags.Parse(overLimitOnly) ?? false), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the exposure of a customer today.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exposure.</returns>
    [HttpGet("customers/{customerId:guid}/exposure", Name = "credit-management.customers.exposure")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ExposureDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Exposure(Guid customerId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomerExposureQuery(customerId), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the ageing of the open receivables today, in total and by customer. Query filter: customer_id.</summary>
    /// <param name="customerId">Keeps one customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ageing.</returns>
    [HttpGet("aging", Name = "credit-management.aging")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CreditAgingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Aging([FromQuery(Name = "customer_id")] string? customerId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAgingQuery(customerId), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> LoadedAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("credit_management.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
