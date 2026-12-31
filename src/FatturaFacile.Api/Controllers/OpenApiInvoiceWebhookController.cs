// <copyright file="OpenApiInvoiceWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The callbacks of OpenAPI.com. The secret bound in the callback headers, checked against the company owning the slug,
/// is the credential: no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/openapi-invoice")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.OpenApiInvoiceWebhookPolicy)]
public sealed class OpenApiInvoiceWebhookController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 5 * 1024 * 1024;

    /// <summary>Stores a callback; a replayed delivery is acknowledged as a duplicate.</summary>
    /// <param name="slug">The unguessable slug of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the stored callback.</returns>
    [HttpPost("{slug:maxlength(80)}", Name = "webhooks.openapi-invoice")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<OaiWebhookReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(string slug, CancellationToken cancellationToken)
    {
        var command = new ReceiveOaiWebhookCommand(slug, Secret(), Header("X-Event") ?? Header("X-OpenApi-Event"), await ReadBodyAsync(cancellationToken).ConfigureAwait(false));
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.webhook_received", "Callback received.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    private string? Header(string name) => Request.Headers[name].ToString() is { Length: > 0 } value ? value : null;

    private string? Secret()
    {
        const string Bearer = "Bearer ";
        return Header(OaiCallbackBindings.SecretHeader)
            ?? (Header("Authorization") is { } authorization && authorization.StartsWith(Bearer, StringComparison.Ordinal) ? authorization[Bearer.Length..] : null);
    }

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
