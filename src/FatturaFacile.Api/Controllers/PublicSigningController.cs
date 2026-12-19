// <copyright file="PublicSigningController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.ElectronicSignature;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public signing portal (Laravel "PublicSigningController"): there is no session, the unguessable token of the link is the
/// credential and identifies the recipient, the envelope and the company. A link that is unknown answers 404 and never says why.
/// Rate limited per client address; the identity check and the signature have the stricter policy of the one-time code.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/sign")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ElectronicSignaturePortalPolicy)]
public sealed class PublicSigningController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Shows the signing page of a recipient: what is asked, who is asked and the consents; the first visit is audited.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{token}", Name = "signatures.public.show")]
    [ProducesResponseType<ApiResponse<PublicSigningDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Show(string token, CancellationToken cancellationToken)
    {
        var page = await mediator.Send(new GetPublicSigningQuery(token, Ip(), UserAgent()), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page));
    }

    /// <summary>Starts the identity check of the recipient: sends the one-time code for the SMS method.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{token}/challenge", Name = "signatures.public.challenge")]
    [EnableRateLimiting(RateLimitingSettings.ElectronicSignatureChallengePolicy)]
    [ProducesResponseType<ApiResponse<SignatureChallengeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The secret token of the link is the credential; there is no session to forge.")]
    public async Task<IActionResult> Challenge(string token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ChallengePublicSigningCommand(token, Ip(), UserAgent()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.challengeSent", "The verification has been started.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Declines to sign, with a reason; the envelope ends declined.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The "reason" (required, 3 to 1000 characters).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{token}/decline", Name = "signatures.public.decline")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The secret token of the link is the credential; there is no session to forge.")]
    public async Task<IActionResult> Decline(string token, [FromBody] JsonElement body, [FromServices] IValidator<DeclinePublicSigningCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SignaturePayload.DeclineAsync(token, body, Ip(), UserAgent(), validator, cancellationToken).ConfigureAwait(false);
        _ = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.declined", "You have declined to sign.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Downloads the document the recipient is asked to sign, or the signed document once the envelope is complete.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{token}/document", Name = "signatures.public.document")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Document(string token, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetPublicSigningDocumentQuery(token, Ip(), UserAgent()), cancellationToken).ConfigureAwait(false);
        return SignatureDownload.Inline(this, file);
    }

    /// <summary>Signs the document (typed, drawn or a click), after the identity check; the last signature completes the envelope.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The consents, the signature, the one-time code and the identity data.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{token}/sign", Name = "signatures.public.sign")]
    [EnableRateLimiting(RateLimitingSettings.ElectronicSignatureChallengePolicy)]
    [ProducesResponseType<ApiResponse<SignatureSignResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The secret token of the link is the credential; there is no session to forge.")]
    public async Task<IActionResult> Sign(string token, [FromBody] JsonElement body, [FromServices] IValidator<SignPublicSigningCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SignaturePayload.SignAsync(token, body, Ip(), UserAgent(), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = string.Equals(result.Status, "signed", StringComparison.Ordinal)
            ? await messages.TranslateAsync("signatures.message.signed", "The document has been signed.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("signatures.message.signingPending", "The signature is pending.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Ip() => HttpContext.Connection.RemoteIpAddress?.ToString();

    private string? UserAgent() => Request.Headers.UserAgent.ToString() is { Length: > 0 } agent ? agent : null;
}
