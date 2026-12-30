// <copyright file="FiscalPrinterCallbacksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The results a payment terminal gateway (or TWINT) pushes. There is no session: "X-Signature" is the hex HMAC-SHA256, under the webhook secret of
/// the device, of "{X-Timestamp}.{transaction id}." followed by the raw body.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-printer-callbacks")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.FiscalTerminalCallbackPolicy)]
public sealed class FiscalPrinterCallbacksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 64 * 1024;

    /// <summary>Applies the result of a payment.</summary>
    /// <param name="id">The payment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state of the payment.</returns>
    [HttpPost("payment-terminal-transactions/{id:guid}", Name = "fiscal-printers.terminal.callback")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<TerminalCallbackResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PaymentTerminalTransaction(Guid id, CancellationToken cancellationToken)
    {
        byte[] body;
        var buffer = new MemoryStream();
        await using (buffer.ConfigureAwait(false))
        {
            await Request.Body.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
            body = buffer.ToArray();
        }

        var command = new ReceiveTerminalCallbackCommand(id, body, Header("X-Signature"), Header("X-Timestamp"));
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.terminal_callback", "Terminal result received.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Header(string name)
    {
        var value = Request.Headers[name].ToString();
        return value.Length == 0 ? null : value;
    }
}
