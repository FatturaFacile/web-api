// <copyright file="WmsVlmCallbacksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Application.Wms.VlmRequests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public callback of a lift gateway (Laravel "VlmCallbackController"). The signature of the raw body, made with the callback
/// secret of the lift, is the credential: no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/vlm/callbacks")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.WmsVlmCallbackPolicy)]
public sealed class WmsVlmCallbacksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 64 * 1024;

    /// <summary>
    /// Reports that a request is in progress, completed, failed or cancelled. The body is
    /// {correlation_id, status: in_progress|completed|failed|cancelled, quantity?, error?} and must carry
    /// "X-VLM-Signature: sha256=&lt;hex HMAC-SHA256 of the raw body with the callback secret of the lift&gt;". A request already closed
    /// is returned unchanged.
    /// </summary>
    /// <param name="deviceId">The lift.</param>
    /// <param name="signature">The value of the signature header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the request.</returns>
    [HttpPost("{deviceId:guid}", Name = "wms.vlm.callback")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<VlmRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(Guid deviceId, [FromHeader(Name = VlmSignature.Header)] string? signature, CancellationToken cancellationToken)
    {
        string body;
        using (var reader = new StreamReader(Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true))
        {
            body = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }

        var made = await mediator.Send(new ReceiveVlmCallbackCommand(deviceId, body, string.IsNullOrEmpty(signature) ? null : signature), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_callback_received", "Lift callback received", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(made, message));
    }
}
