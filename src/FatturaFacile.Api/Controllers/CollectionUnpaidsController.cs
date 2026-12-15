// <copyright file="CollectionUnpaidsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CollectionRemittances;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CollectionRemittances.Unpaids;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The unpaid returns and the expense recovery debit notes, module "collection_remittances".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/collection-remittances")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollectionUnpaidsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CollectionRemittancesController.Module;

    /// <summary>Gets the unpaid figures and returns. Query filters: from, to, customer_id, reason_code, return_type, page and per_page.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("unpaids/dashboard", Name = "collections.unpaids.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<UnpaidDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var request = new GetUnpaidDashboardQuery
        {
            From = query["from"],
            To = query["to"],
            CustomerId = query["customer_id"],
            ReasonCode = query["reason_code"],
            ReturnType = query["return_type"],
            Page = query["page"],
            PerPage = query["per_page"],
        };
        return SendAsync(request, "loaded", "Data retrieved successfully.", cancellationToken);
    }

    /// <summary>
    /// Processes a bank return file (multipart "file" and "format") or unpaids typed by hand (JSON "entries"); "preview" only lists the
    /// matches. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matches and the processed returns.</returns>
    [HttpPost("unpaids/process", Name = "collections.unpaids.process")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [ProducesResponseType<ApiResponse<UnpaidProcessResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Process(CancellationToken cancellationToken)
    {
        var command = await CollectionRemittanceBatchesPayload.UnpaidsAsync(Request, cancellationToken).ConfigureAwait(false);
        return command.Preview
            ? await SendAsync(command, "returns_previewed", "The returns were previewed.", cancellationToken).ConfigureAwait(false)
            : await SendAsync(command, "returns_processed", "The returns were processed.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Issues a draft debit note. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting note.</returns>
    [HttpPost("penalty-notes/{id:guid}/issue", Name = "collections.penalty-notes.issue")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PenaltyNoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Issue(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new IssuePenaltyNoteCommand(id), "penalty_note_issued", "The debit note was issued.", cancellationToken);

    /// <summary>Marks a debit note as recovered. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting note.</returns>
    [HttpPost("penalty-notes/{id:guid}/mark-paid", Name = "collections.penalty-notes.paid")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PenaltyNoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> MarkPaid(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new MarkPenaltyNotePaidCommand(id), "penalty_note_paid", "The debit note was marked as paid.", cancellationToken);

    private async Task<IActionResult> SendAsync<T>(IRequest<T> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
