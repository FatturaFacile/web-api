// <copyright file="EbillWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Webhooks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The status notifications of the eBill gateway (Laravel "EbillWebhookController"). The signature (HMAC-SHA256, JWS or
/// mutual TLS) is the credential: no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
/// <param name="options">The names of the mutual TLS headers set by the reverse proxy.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/swiss-ebill")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.EbillWebhookPolicy)]
public sealed class EbillWebhookController(ISender mediator, ResourceMessages messages, IOptions<SwissEbillOptions> options) : ControllerBase
{
    private const int MaximumBodyBytes = 1024 * 1024;
    private const string BearerPrefix = "Bearer ";
    private const string SignatureHeader = "X-Ebill-Signature";
    private const string TimestampHeader = "X-Ebill-Timestamp";
    private const string JwsHeader = "X-Ebill-Jws";

    /// <summary>
    /// Applies the notifications of a gateway call to the transmissions of the issuer owning the address.
    /// </summary>
    /// <param name="slug">The unguessable webhook slug of the issuer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the outcome of every notification.</returns>
    [HttpPost("{slug:minlength(16):maxlength(80)}", Name = "webhooks.swiss-ebill")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<EbillWebhookResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(string slug, CancellationToken cancellationToken)
    {
        var call = new EbillWebhookCall(await ReadBodyAsync(cancellationToken).ConfigureAwait(false))
        {
            Signature = Header(SignatureHeader),
            Timestamp = Header(TimestampHeader),
            Jws = Header(JwsHeader) ?? BearerToken(),
            ClientVerify = Header(options.Value.MtlsVerifyHeader),
            ClientFingerprint = Header(options.Value.MtlsFingerprintHeader),
        };
        var result = await mediator.Send(new ProcessEbillWebhookCommand(slug, call), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.webhook_processed", "The notifications were processed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Header(string name)
    {
        var value = Request.Headers[name].ToString();
        return value.Length == 0 ? null : value;
    }

    private string? BearerToken() =>
        Header("Authorization") is { } value && value.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase)
            ? value[BearerPrefix.Length..].Trim()
            : null;

    private async Task<byte[]> ReadBodyAsync(CancellationToken cancellationToken)
    {
        var buffer = new MemoryStream();
        await using (buffer.ConfigureAwait(false))
        {
            await Request.Body.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
            return buffer.ToArray();
        }
    }
}
