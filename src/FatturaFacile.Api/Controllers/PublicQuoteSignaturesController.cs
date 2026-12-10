// <copyright file="PublicQuoteSignaturesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Cpq;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public pages of the online quote signature (Laravel "Cpq\PublicQuoteSignatureController"): there is no session, the token
/// of the link is the credential and the company of the quote is derived from it. A link that is unknown, expired, revoked or
/// already used answers 422 on the "token" field, as the legacy API does. Rate limited per client address.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/quote-signatures/{token}")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.QuoteSignaturePolicy)]
public sealed partial class PublicQuoteSignaturesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    [GeneratedRegex("[^A-Za-z0-9._-]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UnsafeFileCharacters { get; }

    /// <summary>
    /// Opens the quote behind a valid link, in the language of the link and without cost or margin.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("", Name = "public.quote-signatures.show")]
    [ProducesResponseType<ApiResponse<PublicQuoteSignaturePageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Show(string token, CancellationToken cancellationToken)
    {
        var page = await mediator.Send(new GetPublicQuoteSignatureQuery(token), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_signature_page", "Quote retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page, message));
    }

    /// <summary>
    /// Downloads the quote as a PDF in the language of the link, or in the "locale" asked by the customer.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="locale">The optional two-letter language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("pdf", Name = "public.quote-signatures.pdf")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Pdf(string token, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetPublicQuoteSignaturePdfQuery(token, locale), cancellationToken).ConfigureAwait(false);
        Response.Headers.ContentDisposition = $"inline; filename=\"{UnsafeFileCharacters.Replace(file.FileName, "_")}\"";
        return File(file.Content.ToArray(), "application/pdf");
    }

    /// <summary>
    /// Signs and accepts the quote with a drawn or typed signature, optionally choosing the optional lines and giving a purchase
    /// order number: the quote becomes accepted and the audit metadata is stored with the SHA-256 of the accepted payload.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The signature.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signed link.</returns>
    [HttpPost("sign", Name = "public.quote-signatures.sign")]
    [ProducesResponseType<ApiResponse<QuoteSignatureRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Sign(string token, [FromBody] JsonElement body, [FromServices] IValidator<SignQuotePublicCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QuoteSignatureLinkPayload.SignAsync(token, body, ClientAddress(), Request.Headers.UserAgent.ToString(), validator, cancellationToken).ConfigureAwait(false);
        var signed = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_signed", "Quote signed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(signed, message));
    }

    /// <summary>
    /// The customer asks changes instead of signing: the link is closed and the request is recorded on the quote.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The "message".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed link.</returns>
    [HttpPost("request-changes", Name = "public.quote-signatures.request-changes")]
    [ProducesResponseType<ApiResponse<QuoteSignatureRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> RequestChanges(string token, [FromBody] JsonElement body, [FromServices] IValidator<RequestPublicQuoteChangesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QuoteSignatureLinkPayload.RequestChangesAsync(token, body, ClientAddress(), Request.Headers.UserAgent.ToString(), validator, cancellationToken).ConfigureAwait(false);
        var recorded = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_changes_requested", "Your change request has been sent", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(recorded, message));
    }

    private string? ClientAddress() => HttpContext.Connection.RemoteIpAddress?.ToString();
}
