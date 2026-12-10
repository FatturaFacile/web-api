// <copyright file="QuoteSignatureLinksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The online signature links of a quote (Laravel "Cpq\QuoteCpqController": "signature-links", "signature-requests"), module
/// "invoicing": the company creates a time-limited link for the customer, follows its audit trail, revokes it and verifies that
/// the quote did not change after the signature.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
/// <param name="configuration">The configuration, for the address of the front end.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/quotes/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QuoteSignatureLinksController(ISender mediator, ResourceMessages messages, IConfiguration configuration) : ControllerBase
{
    /// <summary>
    /// The configuration key of the address of the front end the signature page is served from.
    /// </summary>
    public const string FrontendUrlKey = "App:FrontendUrl";

    /// <summary>
    /// Creates a secure link for the customer to review the quote in a chosen language and sign it online; refused while the
    /// quote needs an approval it has not got. The token is returned once. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="body">The "locale" and the optional "validity_hours".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link, its token and its address.</returns>
    [HttpPost("signature-links", Name = "sales.quotes.signature-links.store")]
    [ModuleAccess(QuotesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteSignatureLinkDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateQuoteSignatureLinkCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QuoteSignatureLinkPayload.CreateLinkAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var link = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var baseUrl = (configuration[FrontendUrlKey] ?? string.Empty).TrimEnd('/');
        var message = await messages.TranslateAsync("sales.messages.quote_signature_link_created", "Signature link created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(link with { Url = baseUrl + link.Path }, message));
    }

    /// <summary>
    /// Lists the signature links of the quote with their status and, once signed, the audit metadata.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The links, newest first.</returns>
    [HttpGet("signature-requests", Name = "sales.quotes.signature-requests.index")]
    [ModuleAccess(QuotesController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<QuoteSignatureRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var requests = await mediator.Send(new ListQuoteSignatureRequestsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_signature_requests_list", "Signature requests retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requests, message));
    }

    /// <summary>
    /// Revokes a signature link that is still pending. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="requestId">The signature link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link.</returns>
    [HttpPost("signature-requests/{requestId:guid}/revoke", Name = "sales.quotes.signature-requests.revoke")]
    [ModuleAccess(QuotesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteSignatureRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Revoke(Guid id, Guid requestId, CancellationToken cancellationToken)
    {
        var link = await mediator.Send(new RevokeQuoteSignatureLinkCommand(id, requestId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_signature_link_revoked", "Signature link revoked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(link, message));
    }

    /// <summary>
    /// Recomputes the SHA-256 of the quote payload and compares it with the hash stored at signature: false when the quote
    /// changed after it was signed.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="requestId">The signature link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verification.</returns>
    [HttpGet("signature-requests/{requestId:guid}/verify", Name = "sales.quotes.signature-requests.verify")]
    [ModuleAccess(QuotesController.Module)]
    [ProducesResponseType<ApiResponse<QuoteSignatureVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Verify(Guid id, Guid requestId, CancellationToken cancellationToken)
    {
        var verification = await mediator.Send(new VerifyQuoteSignatureQuery(id, requestId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_signature_verified", "Signature verified", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(verification, message));
    }
}
