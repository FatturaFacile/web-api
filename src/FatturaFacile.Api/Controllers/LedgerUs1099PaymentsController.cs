// <copyright file="LedgerUs1099PaymentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The 1099 payments of the general ledger (Laravel "Us1099Controller", module "ledger"): the payments, the supplier payments that
/// can still be reported and the summary of a year. Every call needs the owner, admin or accountant role of the tenant (403
/// otherwise); reads need the read level of the module, changes the write level. Send an "Idempotency-Key" header to make retries
/// of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/us-1099")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerUs1099PaymentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the payments, the latest first, optionally of one "year" or one "recipient_id".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments.</returns>
    [HttpGet("payments", Name = "general-ledger.us-1099.payments.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<Us1099PaymentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var year = reader.ReadInt("year");
        var recipient = reader.ReadGuid("recipient_id");
        reader.ThrowIfInvalid();
        var rows = await mediator.Send(new ListUs1099PaymentsQuery(year, recipient), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Records a payment.
    /// </summary>
    /// <param name="body">The payment fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment.</returns>
    [HttpPost("payments", Name = "general-ledger.us-1099.payments.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<Us1099PaymentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveUs1099PaymentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await Us1099PaymentPayload.Parse(body).ToCommandAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var payment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_1099_payment_created", "1099 payment created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(payment, message));
    }

    /// <summary>
    /// Updates the supplied fields of a payment; its recipient and supplier payment never change.
    /// </summary>
    /// <param name="id">The payment identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment.</returns>
    [HttpPut("payments/{id:guid}", Name = "general-ledger.us-1099.payments.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<Us1099PaymentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveUs1099PaymentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await Us1099PaymentPayload.Parse(body).ToCommandAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var payment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_1099_payment_updated", "1099 payment updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(payment, message));
    }

    /// <summary>
    /// Deletes a payment.
    /// </summary>
    /// <param name="id">The payment identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("payments/{id:guid}", Name = "general-ledger.us-1099.payments.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteUs1099PaymentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.us_1099_payment_deleted", "1099 payment deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Summarizes the payments of a calendar "year" (required).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpGet("summary", Name = "general-ledger.us-1099.summary")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<Us1099SummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var year = reader.ReadInt("year");
        reader.ThrowIfInvalid();
        var summary = await mediator.Send(new GetUs1099SummaryQuery(year), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary));
    }

    /// <summary>
    /// Lists the supplier payments that are not reported on a 1099 yet, optionally of one "year" (at most 500).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier payments.</returns>
    [HttpGet("supplier-payments", Name = "general-ledger.us-1099.supplier-payments")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<Us1099SupplierPaymentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SupplierPayments(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var year = reader.ReadInt("year");
        reader.ThrowIfInvalid();
        var rows = await mediator.Send(new ListUs1099SupplierPaymentsQuery(year), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }
}
