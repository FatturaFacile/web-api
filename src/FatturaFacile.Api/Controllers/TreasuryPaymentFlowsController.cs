// <copyright file="TreasuryPaymentFlowsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Application.Treasury.PaymentFlows;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The outgoing payment file flows, module "treasury" (Laravel "PaymentFlowController"): Swiss and SEPA pain.001 and CBI.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/payment-flows")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryPaymentFlowsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the flows with their version, currencies and whether a CUC is needed.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The flows.</returns>
    [HttpGet("", Name = "treasury.payment-flows.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentFlowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListPaymentFlowsQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Checks the payments against the rules of the flow and returns the file. Nothing is stored.</summary>
    /// <param name="body">The payments.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpPost("preview", Name = "treasury.payment-flows.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentFlowFileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewPaymentFlowQuery> validator, CancellationToken cancellationToken)
    {
        var query = await TreasuryFlowsPayload.PreviewFlowAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Checks the payments and stores them as a draft payment batch. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The payments.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the batch.</returns>
    [HttpPost("batches", Name = "treasury.payment-flows.batches")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreBatch([FromBody] JsonElement body, [FromServices] IValidator<CreatePaymentFlowBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFlowsPayload.CreateFlowBatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var batch = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_batch_created", "Payment batch created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(batch, message));
    }

    /// <summary>Lists the open supplier invoices of one currency that can enter a credit transfer batch.</summary>
    /// <param name="currency">The currency, "EUR" when left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoices.</returns>
    [HttpGet("payables", Name = "treasury.payment-flows.payables")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentFlowPayableDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Payables([FromQuery] string? currency, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListPaymentFlowPayablesQuery(currency), cancellationToken).ConfigureAwait(false)));
}
