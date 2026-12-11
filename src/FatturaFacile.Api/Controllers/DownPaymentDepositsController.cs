// <copyright file="DownPaymentDepositsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DownPayments;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.DownPayments.Deposits;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The earnest money and security deposits of a chain, module "down_payments" (Laravel "DepositController"): collection and resolution
/// by imputation, forfeiture or refund.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/down-payment-chains/{id:guid}/deposits")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DownPaymentDepositsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Confirms that the money of a deposit came in. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="depositId">The deposit.</param>
    /// <param name="body">The day, the reference, the payment method and the account.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting deposit.</returns>
    [HttpPost("{depositId:guid}/confirm-payment", Name = "down-payment-chains.deposits.confirm-payment")]
    [ModuleAccess(DownPaymentChainsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DepositDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConfirmPayment(Guid id, Guid depositId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ConfirmDepositPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DownPaymentsPayload.ConfirmDepositAsync(id, depositId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var deposit = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.deposit_collected", "Deposit collected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(deposit, message));
    }

    /// <summary>Previews the journal entry and the effect of resolving a deposit, without saving anything.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="depositId">The deposit.</param>
    /// <param name="body">The resolution and its data.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview of the resolution.</returns>
    [HttpPost("{depositId:guid}/preview-resolution", Name = "down-payment-chains.deposits.preview-resolution")]
    [ModuleAccess(DownPaymentChainsController.Module)]
    [ProducesResponseType<ApiResponse<DepositResolutionPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewResolution(Guid id, Guid depositId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<PreviewDepositResolutionQuery> validator, CancellationToken cancellationToken)
    {
        var query = await DownPaymentsPayload.PreviewResolutionAsync(id, depositId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.previewed", "Resolution previewed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Resolves a held deposit by imputation, forfeiture or refund. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="depositId">The deposit.</param>
    /// <param name="body">The resolution and its data.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chain with its graph.</returns>
    [HttpPost("{depositId:guid}/resolve", Name = "down-payment-chains.deposits.resolve")]
    [ModuleAccess(DownPaymentChainsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChainDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve(Guid id, Guid depositId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ResolveDepositCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DownPaymentsPayload.ResolveDepositAsync(id, depositId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var chain = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.deposit_resolved", "Deposit resolved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(chain, message));
    }
}
