// <copyright file="PaymentTerminalTransactionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Payments on EFT/POS terminals and TWINT. An "Idempotency-Key" header protects a retried start from charging twice.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-printers/payment-terminal-transactions")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalPrintersModule.Name)]
public sealed class PaymentTerminalTransactionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Sends the amount to the terminal of a device.</summary>
    /// <param name="body">The payment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost(Name = "fiscal-printers.terminal.store")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentTerminalTransactionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] InitiateTerminalPaymentCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.terminal_started", "Terminal payment started.", CancellationToken.None).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Shows a payment; while it is open the terminal is asked where it stands.</summary>
    /// <param name="id">The payment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "fiscal-printers.terminal.show")]
    [ProducesResponseType<ApiResponse<PaymentTerminalTransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RefreshTerminalPaymentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.terminal_shown", "Terminal payment retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cancels an open payment.</summary>
    /// <param name="id">The payment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/cancel", Name = "fiscal-printers.terminal.cancel")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentTerminalTransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelTerminalPaymentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.terminal_cancelled", "Terminal payment cancelled.", CancellationToken.None).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
