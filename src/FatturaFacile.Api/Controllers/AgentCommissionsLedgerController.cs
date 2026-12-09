// <copyright file="AgentCommissionsLedgerController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AgentCommissions;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Ledger;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The commission ledger: accrued commission per invoice line, invoiced or collected basis, with the lock status of the
/// cash-basis commissions that wait for a bank-reconciled collection.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/agent-commissions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AgentCommissionsLedgerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The message of a listing.</summary>
    public const string ListedMessage = "OK";

    /// <summary>Lists the ledger entries of a selection with the totals of the whole selection in "meta.totals".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of entries, the latest accrual first.</returns>
    /// <remarks>
    /// The filters are "agent_profile_id", "status", "accrual_basis" (invoiced or collected), "from", "to" (accrual days),
    /// "search" (invoice number), "per_page" (1 to 200, default 25) and "page".
    /// </remarks>
    [HttpGet("ledger", Name = "agent-commissions.ledger.index")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CommissionEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListLedgerQuery(
            Query("agent_profile_id"),
            Query("status"),
            Query("accrual_basis"),
            Query("from"),
            Query("to"),
            Query("search"),
            Query("per_page"),
            Query("page"));
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["current_page"] = page.CurrentPage,
            ["last_page"] = page.LastPage,
            ["per_page"] = page.PerPage,
            ["total"] = page.Total,
            ["totals"] = page.Totals,
        };
        return Ok(ApiResponse.Success(page.Items, ListedMessage, meta));
    }

    /// <summary>Shows a ledger entry with its movements.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry with its movements.</returns>
    [HttpGet("ledger/{id:guid}", Name = "agent-commissions.ledger.show")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<CommissionEntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var entry = await mediator.Send(new GetLedgerEntryQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entry));
    }

    /// <summary>
    /// Accrues the invoices issued in a period (when "from" and "to" are sent together) and re-reads the collections and the bank
    /// reconciliations of the commissions that are not fully released.
    /// </summary>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many invoices were looked at.</returns>
    [HttpPost("sync", Name = "agent-commissions.sync")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SyncCommissionsResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sync(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<SyncCommissionsCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.SyncAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.synced", "Commissions synchronised with invoices and collections.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Query(string name) => Request.Query.TryGetValue(name, out var values) ? values.ToString() : null;
}
