// <copyright file="ProcurementInvoiceMatchResolutionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The resolution of the matching runs that are on hold: credit note request, rematch, partial resolution and override
/// (Laravel "InvoiceMatchResolutionController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/invoice-matching/runs/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementInvoiceMatchResolutionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module whose approval right the override needs on top of the procurement one.
    /// </summary>
    public const string ApprovalModule = "accounts_payable_approval";

    /// <summary>
    /// Asks the supplier for a credit note and keeps the invoice on hold. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    [HttpPost("request-credit-note", Name = "procurement.invoice-matching.request-credit-note")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceMatchRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RequestCreditNote(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RequestInvoiceMatchCreditNoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await InvoiceMatchResolutionPayload.Parse(body).EnsureCreditNoteAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_credit_note_requested", "Credit note requested successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Matches the invoice again after the data was corrected. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new current run.</returns>
    [HttpPost("rematch", Name = "procurement.invoice-matching.rematch")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceMatchRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rematch(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RematchInvoiceMatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await InvoiceMatchResolutionPayload.Parse(body).EnsureRematchAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_rematched", "Invoice matched again successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Accepts the given lines of a run and keeps the rest on hold. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    [HttpPost("partial-resolution", Name = "procurement.invoice-matching.partial-resolution")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceMatchRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PartialResolution(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ResolveInvoiceMatchPartiallyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await InvoiceMatchResolutionPayload.Parse(body).EnsurePartialAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_partially_resolved", "Invoice matching partially resolved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Releases the invoice despite the discrepancies. It needs the write right of the payables approval too. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    [HttpPost("override", Name = "procurement.invoice-matching.override")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ModuleAccess(ApprovalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceMatchRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Override(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<OverrideInvoiceMatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await InvoiceMatchResolutionPayload.Parse(body).EnsureOverrideAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_overridden", "Invoice matching overridden successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }
}
