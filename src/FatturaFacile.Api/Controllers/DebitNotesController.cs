// <copyright file="DebitNotesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Debit notes on posted invoices (Laravel "DebitNoteController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/debit-notes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DebitNotesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Issues a debit note on a posted invoice. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The debit note fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued debit note.</returns>
    [HttpPost("", Name = "invoicing.debit-notes.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<IssueDebitNoteCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DebitNotePayload.Parse(body);
        var note = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.debit_note_issued", "Debit note issued", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("sales.invoices.show", new { id = note.Id, version = "1" }, ApiResponse.Success(note, message));
    }
}
