// <copyright file="PublicProposalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quoting;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Signing;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The customer portal of the quoting module (Laravel "PublicProposalController"): there is no session, the token of the public
/// link is the credential and the company of the quote comes from it. A link that is unknown, closed or expired answers 404 and a
/// proposal protected by a PIN answers 403 until the PIN is exchanged for a session, which the customer sends back in the
/// "X-Proposal-Session" header. Rate limited per client address.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.QuoteSignaturePolicy)]
public sealed class PublicProposalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The header that carries the session opened with the PIN.</summary>
    public const string SessionHeader = "X-Proposal-Session";

    private const string SignatureHeader = "X-Signature";

    /// <summary>Opens the proposal behind a link, without cost or margin; the first time it is opened a sent proposal becomes viewed.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN, sent in the "X-Proposal-Session" header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal.</returns>
    [HttpGet("proposals/{token}", Name = "cpq.public.show")]
    [ProducesResponseType<ApiResponse<PublicProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Show(string token, [FromHeader(Name = SessionHeader)] string? session, CancellationToken cancellationToken)
    {
        var proposal = await mediator.Send(new GetPublicQuoteProposalQuery(token, session, ClientAddress()), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, await Message("quoting.messages.proposal_retrieved", "Proposal retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Exchanges the PIN of a proposal for a short-lived session.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The "pin".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session.</returns>
    [HttpPost("proposals/{token}/verify-pin", Name = "cpq.public.pin")]
    [ProducesResponseType<ApiResponse<PublicProposalSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> VerifyPin(string token, [FromBody] JsonElement body, [FromServices] IValidator<VerifyPublicQuoteAccessCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PublicProposalPayload.VerifyPinAsync(token, body, ClientAddress(), validator, cancellationToken).ConfigureAwait(false);
        var session = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(session, await Message("quoting.messages.pin_verified", "PIN verified", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Toggles optional lines and picks alternatives; answers the recalculated proposal.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN, sent in the "X-Proposal-Session" header.</param>
    /// <param name="body">The "selections", a map of booleans by line.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recalculated proposal.</returns>
    [HttpPut("proposals/{token}/selections", Name = "cpq.public.selections")]
    [ProducesResponseType<ApiResponse<PublicProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Selections(string token, [FromHeader(Name = SessionHeader)] string? session, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCustomerQuoteSelectionsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PublicProposalPayload.SelectionsAsync(token, session, body, ClientAddress(), validator, cancellationToken).ConfigureAwait(false);
        var proposal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, await Message("quoting.messages.selections_updated", "Selections updated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Starts the signature: sends the one-time code of a simple signature or answers the ceremony of the trust service provider of an advanced or qualified one.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN, sent in the "X-Proposal-Session" header.</param>
    /// <param name="body">The signer and the "consent".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The envelope and the next step.</returns>
    [HttpPost("proposals/{token}/signature", Name = "cpq.public.signature")]
    [ProducesResponseType<ApiResponse<QuoteSignatureStepDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> InitiateSignature(string token, [FromHeader(Name = SessionHeader)] string? session, [FromBody] JsonElement body, [FromServices] IValidator<InitiateQuoteSignatureCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PublicProposalPayload.InitiateSignatureAsync(token, session, body, ClientAddress(), Request.Headers.UserAgent.ToString(), validator, cancellationToken).ConfigureAwait(false);
        var step = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(step, await Message("quoting.messages.signature_started", "Signature started", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Confirms the one-time code: accepts the quote and writes the signed proposal and the audit certificate.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN, sent in the "X-Proposal-Session" header.</param>
    /// <param name="body">The "envelope_id" and the "otp".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accepted quote with the SHA-256 of the signed documents.</returns>
    [HttpPost("proposals/{token}/signature/complete", Name = "cpq.public.signature.complete")]
    [ProducesResponseType<ApiResponse<QuoteSignatureSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CompleteSignature(string token, [FromHeader(Name = SessionHeader)] string? session, [FromBody] JsonElement body, [FromServices] IValidator<CompleteQuoteSignatureCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PublicProposalPayload.CompleteSignatureAsync(token, session, body, ClientAddress(), Request.Headers.UserAgent.ToString(), validator, cancellationToken).ConfigureAwait(false);
        var summary = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, await Message("quoting.messages.signature_completed", "Proposal signed and accepted", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Rejects the proposal with a mandatory reason.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN, sent in the "X-Proposal-Session" header.</param>
    /// <param name="body">The "reason".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("proposals/{token}/reject", Name = "cpq.public.reject")]
    [ProducesResponseType<ApiResponse<PublicProposalStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(string token, [FromHeader(Name = SessionHeader)] string? session, [FromBody] JsonElement body, [FromServices] IValidator<RejectPublicQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PublicProposalPayload.RejectAsync(token, session, body, ClientAddress(), validator, cancellationToken).ConfigureAwait(false);
        var outcome = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(outcome, await Message("quoting.messages.proposal_rejected", "Proposal rejected", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Asks the sales rep a question on the proposal or on one of its lines.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN, sent in the "X-Proposal-Session" header.</param>
    /// <param name="body">The "body", the optional "line_id" and "author_name".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The comment.</returns>
    [HttpPost("proposals/{token}/comments", Name = "cpq.public.comments")]
    [ProducesResponseType<ApiResponse<PublicCommentCreatedDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Comment(string token, [FromHeader(Name = SessionHeader)] string? session, [FromBody] JsonElement body, [FromServices] IValidator<PostPublicQuoteCommentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PublicProposalPayload.CommentAsync(token, session, body, ClientAddress(), validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(created, await Message("quoting.messages.comment_posted", "Comment posted", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Downloads the signed proposal ("proposal") or the audit certificate ("certificate") of an accepted proposal as a PDF.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="kind">The document kind.</param>
    /// <param name="session">The session opened with the PIN, sent in the "X-Proposal-Session" header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("proposals/{token}/documents/{kind}", Name = "cpq.public.document")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Document(string token, string kind, [FromHeader(Name = SessionHeader)] string? session, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetPublicQuoteDocumentQuery(token, session, kind), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>The callback of the trust service provider of an advanced or qualified signature, authenticated by the HMAC-SHA256 of the raw body in the "X-Signature" header; repeating it is safe.</summary>
    /// <param name="signature">The HMAC-SHA256 of the raw body, in hexadecimal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accepted quote with the SHA-256 of the signed documents.</returns>
    [HttpPost("signature-webhooks", Name = "cpq.public.webhook")]
    [ProducesResponseType<ApiResponse<QuoteSignatureSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Webhook([FromHeader(Name = SignatureHeader)] string? signature, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var payload = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        var command = new ReceiveQuoteSignatureWebhookCommand(ReferenceOf(payload), payload, signature ?? string.Empty, ClientAddress());
        var summary = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, await Message("quoting.messages.signature_completed", "Proposal signed and accepted", cancellationToken).ConfigureAwait(false)));
    }

    private static string ReferenceOf(string payload)
    {
        try
        {
            var data = JsonSerializer.Deserialize<JsonElement>(payload);
            return data.ValueKind == JsonValueKind.Object && data.TryGetProperty("reference", out var reference) && reference.ValueKind == JsonValueKind.String
                ? reference.GetString() ?? string.Empty
                : string.Empty;
        }
        catch (JsonException)
        {
            return string.Empty;
        }
    }

    private string? ClientAddress() => HttpContext.Connection.RemoteIpAddress?.ToString();

    private Task<string> Message(string key, string fallback, CancellationToken cancellationToken) => messages.TranslateAsync(key, fallback, cancellationToken);
}
