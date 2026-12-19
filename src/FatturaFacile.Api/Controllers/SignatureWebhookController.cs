// <copyright file="SignatureWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The callbacks of the signature providers (Laravel "SignatureWebhookController"). The HMAC-SHA256 of the body, sent in the
/// "X-Webhook-Signature" (or "X-Signature") header and made with the "webhook_secret" of the provider configuration, is the credential:
/// no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/signatures")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ElectronicSignatureWebhookPolicy)]
public sealed class SignatureWebhookController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 1024 * 1024;
    private const string SignatureHeader = "X-Webhook-Signature";
    private const string FallbackSignatureHeader = "X-Signature";

    /// <summary>Applies the callback of a provider to the envelope it names.</summary>
    /// <param name="provider">The provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 when the callback was accepted, also for an envelope the platform does not know.</returns>
    [HttpPost("{provider}", Name = "signatures.webhooks.handle")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<SignatureWebhookResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The route is public and the HMAC of the body is the credential.")]
    public async Task<IActionResult> Handle(string provider, CancellationToken cancellationToken)
    {
        var body = new MemoryStream();
        await using (body.ConfigureAwait(false))
        {
            await Request.Body.CopyToAsync(body, cancellationToken).ConfigureAwait(false);
            var signature = Header(SignatureHeader) ?? Header(FallbackSignatureHeader);
            var command = new ReceiveSignatureWebhookCommand(provider, body.ToArray(), signature, HttpContext.Connection.RemoteIpAddress?.ToString(), Header("User-Agent"));
            var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
            var message = await messages.TranslateAsync("signatures.message.callbackAccepted", "The callback was accepted.", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(result, message));
        }
    }

    private string? Header(string name)
    {
        var value = Request.Headers[name].ToString();
        return value.Length == 0 ? null : value;
    }
}
