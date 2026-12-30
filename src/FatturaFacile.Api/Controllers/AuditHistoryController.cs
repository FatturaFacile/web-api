// <copyright file="AuditHistoryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.AuditLedger.History;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The history of one record (an invoice, a contact, a payment, a user): every change the audit ledger recorded for it. Visible to
/// the members who may read the module of the record type; the history is append only, so any write is answered with 405.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AuditLedgerModule.HistoryRoute + "/{resourceType}/{resourceId}")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class AuditHistoryController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the history of a record, newest change first.
    /// </summary>
    /// <param name="resourceType">The record type ("Invoice", "Contact", "Payment", "User").</param>
    /// <param name="resourceId">The record id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changes of the record.</returns>
    [HttpGet("", Name = "audit.history")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ResourceHistoryItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> History(string resourceType, string resourceId, CancellationToken cancellationToken)
    {
        var history = await mediator.Send(new GetResourceHistoryQuery(resourceType, resourceId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("audit_ledger.messages.history_loaded", "Record history retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(history, message));
    }
}
