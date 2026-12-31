// <copyright file="PublicContractSigningController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ContractAuthoring.PublicSigning;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The signing page of a signer who has no account (Laravel "PublicSigningController"): there is no session, the secret token of the
/// link is the credential and identifies the signer, the request and the company. A link that is unknown answers 404 and never says
/// why. Rate limited per client address.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/contract-signing")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.QuoteSignaturePolicy)]
public sealed class PublicContractSigningController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Shows the text to sign, the signers and whether it is the turn of the holder of the link.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signing page.</returns>
    [HttpGet("{token}", Name = "contract-signing.public.show")]
    [ProducesResponseType<ApiResponse<PublicContractSigningDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Show(string? token, CancellationToken cancellationToken)
    {
        // The token of these routes is nullable so that a blank one is not refused as an invalid request before the link is looked up
        var page = await mediator.Send(new GetPublicContractSigningQuery(token ?? string.Empty), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signing_page_retrieved", "Signing page", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page, message));
    }

    /// <summary>Signs the text; the last signature completes the request. A request that is not open, expired or not yet at the turn of the signer answers 422.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signing page after the signature.</returns>
    [HttpPost("{token}/sign", Name = "contract-signing.public.sign")]
    [ProducesResponseType<ApiResponse<PublicContractSigningDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Sign(string? token, CancellationToken cancellationToken)
    {
        var page = await mediator.Send(new SignPublicContractCommand(token ?? string.Empty, HttpContext.Connection.RemoteIpAddress?.ToString()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_request_signed", "Signature recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page, message));
    }

    /// <summary>Refuses to sign, with a reason; the request ends declined.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The "reason" (required, at most 500 characters).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signing page after the refusal.</returns>
    [HttpPost("{token}/decline", Name = "contract-signing.public.decline")]
    [ProducesResponseType<ApiResponse<PublicContractSigningDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Decline(string? token, [FromBody] JsonElement body, [FromServices] IValidator<DeclinePublicContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var read = new DeclinePublicContractCommand(token ?? string.Empty, reader.ReadString(body, "reason").Value);
        var command = await reader.EnsureTypesAsync(read, validator, cancellationToken).ConfigureAwait(false);
        var page = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_request_declined", "Refusal recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page, message));
    }
}
