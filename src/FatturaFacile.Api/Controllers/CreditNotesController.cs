// <copyright file="CreditNotesController.cs" company="Fattura Facile">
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
/// Credit notes on posted invoices and their application to open invoices (Laravel "CreditNoteController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/credit-notes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CreditNotesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Issues a credit note on a posted invoice. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The credit note fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued credit note.</returns>
    [HttpPost("", Name = "invoicing.credit-notes.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<IssueCreditNoteCommand> validator, CancellationToken cancellationToken)
    {
        var payload = CreditNotePayload.Parse(body);
        var note = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.credit_note_issued", "Credit note issued", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("sales.invoices.show", new { id = note.Id, version = "1" }, ApiResponse.Success(note, message));
    }

    /// <summary>
    /// Applies (part of) a credit note to an open invoice of the same customer. Send an "Idempotency-Key" header to make retries
    /// safe.
    /// </summary>
    /// <param name="creditNoteId">The credit note identifier.</param>
    /// <param name="body">The target invoice and the amount.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The application and the status of the invoice.</returns>
    [HttpPost("{creditNoteId:guid}/apply", Name = "invoicing.credit-notes.apply")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CreditNoteApplicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Apply(Guid creditNoteId, [FromBody] JsonElement body, [FromServices] IValidator<ApplyCreditNoteCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ApplyCreditNotePayload.Parse(body);
        var application = await mediator.Send(await payload.EnsureTypesAsync(creditNoteId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.credit_note_applied", "Credit note applied successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(application, message));
    }
}
