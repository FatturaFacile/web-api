// <copyright file="ItalianVatF24Controller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.F24;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The F24 payments of the withholdings. Send an "Idempotency-Key" header to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/f24")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatF24Controller(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the F24 due and paid of a year, by month and tax code.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments.</returns>
    [HttpGet("{year:int:range(1,9999)}", Name = "italian-vat.f24.index")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatF24Dto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(int year, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListItalianVatF24Query(year), cancellationToken).ConfigureAwait(false)));

    /// <summary>Aligns the F24 due with the withholding settlements.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments.</returns>
    [HttpPost("{year:int:range(1,9999)}/sync", Name = "italian-vat.f24.sync")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatF24Dto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Sync(int year, CancellationToken cancellationToken)
    {
        var payments = await mediator.Send(new SyncItalianVatF24Command(year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.f24_synchronised", "F24 synchronised", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(payments, message));
    }

    /// <summary>Reconciles the F24 payments with the withholdings certified in the CU.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    [HttpGet("{year:int:range(1,9999)}/reconciliation", Name = "italian-vat.f24.reconciliation")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatF24ReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Reconciliation(int year, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ReconcileItalianVatF24Query(year), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records a payment made with the F24; amounts add up.</summary>
    /// <param name="id">The F24 payment.</param>
    /// <param name="body">The amount, date and reference.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment.</returns>
    [HttpPost("payments/{id:guid}/payments", Name = "italian-vat.f24.pay")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatF24Dto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pay(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordItalianVatF24PaymentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatF24Payloads.ReadPaymentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var payment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.f24_payment_recorded", "Payment recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(payment, message));
    }
}
