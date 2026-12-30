// <copyright file="FiscalSyncController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Offline-first synchronisation of the tills and its conflicts.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-retail/pos/sync")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalRetailModule.Name)]
public sealed class FiscalSyncController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Takes in the sales made offline, oldest first; sending a sale again returns it as a duplicate.</summary>
    /// <param name="body">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome of every sale.</returns>
    [HttpPost("sales", Name = "api.v1.fiscal-retail.pos.sync.sales")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RetailSyncOutcomeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sales([FromBody] SyncRetailSalesCommand body, CancellationToken cancellationToken)
    {
        var results = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.sales_synced", "Offline sales synchronised.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["created"] = results.Count(r => string.Equals(r.Status, RetailSyncStatuses.Created, StringComparison.Ordinal)),
            ["duplicate"] = results.Count(r => string.Equals(r.Status, RetailSyncStatuses.Duplicate, StringComparison.Ordinal)),
            ["conflict"] = results.Count(r => string.Equals(r.Status, RetailSyncStatuses.Conflict, StringComparison.Ordinal)),
        };
        return Ok(ApiResponse.Success(results, message, meta));
    }

    /// <summary>Lists the offline sales the server could not accept, open ones first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conflicts.</returns>
    [HttpGet("conflicts", Name = "api.v1.fiscal-retail.pos.sync.conflicts")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RetailSyncConflictDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Conflicts(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRetailSyncConflictsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fiscal_retail.sync_conflicts_retrieved", "Sync conflicts retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Discards the offline sale or books it on an open session.</summary>
    /// <param name="id">The conflict.</param>
    /// <param name="body">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settled conflict.</returns>
    [HttpPost("conflicts/{id:guid}/resolve", Name = "api.v1.fiscal-retail.pos.sync.conflicts.resolve")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailSyncConflictDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Resolve(Guid id, [FromBody] ResolveRetailSyncConflictCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ResolveCoreAsync(body with { Id = id }, cancellationToken);
    }

    private async Task<IActionResult> ResolveCoreAsync(ResolveRetailSyncConflictCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.sync_conflict_settled", "Sync conflict settled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
