// <copyright file="DebtCollectionDashboardController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DebtCollection;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DebtCollection.Dashboard;
using FatturaFacile.Application.DebtCollection.History;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The dunning dashboard and the dunning history of a customer, module "debt_collection".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/debt-collection")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DebtCollectionDashboardController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = DebtCollectionPoliciesController.Module;

    /// <summary>
    /// Gets the figures of the dunning dashboard: the overdue positions per currency and jurisdiction, what the proposal would send now,
    /// the notices of the last 30 days, the open enforcement dossiers and the PEC notices waiting for a receipt. Query filter: as_of.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpGet("dashboard", Name = "debt-collection.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(DebtLegalPayload.Dashboard(Request.Query), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the dunning and recovery history of a customer: balance, notices, dossiers, exclusions, payment plans and the timeline.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The history.</returns>
    [HttpGet("customers/{customerId:guid}/history", Name = "debt-collection.customers.history")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomerHistoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> History(Guid customerId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomerHistoryQuery(customerId), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> LoadedAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("debt_collection.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
