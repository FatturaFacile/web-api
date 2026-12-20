// <copyright file="OcrInboundEmailController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.OcrExtraction;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The inbound e-mail webhook of the mail gateway. The signature of the call is the credential: no session, cookie or CSRF token is involved.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
/// <param name="verifier">The signature verifier.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/inbound-email")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.OcrInboundEmailPolicy)]
public sealed class OcrInboundEmailController(ISender mediator, ResourceMessages messages, OcrInboundSignatureVerifier verifier) : ControllerBase
{
    private const int MaximumBodyBytes = 40 * 1024 * 1024;
    private const string SignatureHeader = "X-Signature";
    private const string TimestampHeader = "X-Timestamp";

    /// <summary>Turns the attachments of an e-mail sent to the inbound address of a company into extraction jobs; the answer lists the jobs and the attachments that were skipped.</summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the jobs.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.UnauthenticatedException">The signature of the call is not valid.</exception>
    [HttpPost("", Name = "ocr-inbox.inbound-email")]
#pragma warning disable S5693 // The mail gateway sends up to 20 attachments of 15 MiB at most as base 64; each one is checked by the command.
    [RequestSizeLimit(MaximumBodyBytes)]
#pragma warning restore S5693
    [ProducesResponseType<ApiResponse<OcrInboundEmailResultDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive([FromServices] IValidator<ReceiveInboundEmailCommand> validator, CancellationToken cancellationToken)
    {
        var raw = await ReadBodyAsync(cancellationToken).ConfigureAwait(false);
        if (!verifier.IsGenuine(raw, Header(SignatureHeader), Header(TimestampHeader)))
        {
            throw OcrErrors.InvalidInboundSignature();
        }

        var body = ParseBody(raw);
        var command = await OcrExtractionPayload.InboundEmailAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.attachments_queued", "Attachments queued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }

    private static JsonElement ParseBody(byte[] raw)
    {
        try
        {
            return JsonSerializer.Deserialize<JsonElement>(raw.Length == 0 ? "{}"u8 : raw);
        }
        catch (JsonException)
        {
            throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
            {
                ["body"] = ["The body must be valid JSON."],
            });
        }
    }

    private string? Header(string name)
    {
        var value = Request.Headers[name].ToString();
        return value.Length == 0 ? null : value;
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
