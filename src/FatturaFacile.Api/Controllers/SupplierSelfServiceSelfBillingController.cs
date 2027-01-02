// <copyright file="SupplierSelfServiceSelfBillingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Portal;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals.SelfBilling;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The self-billing of the signed-in supplier: its agreements and the documents issued on its behalf.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-self-service/self-billing")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class SupplierSelfServiceSelfBillingController(ISender mediator) : ControllerBase
{
    /// <summary>The agreements of the supplier.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("agreements", Name = "supplier-self-service.self-billing.agreements.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Agreements(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnSelfBillingAgreementsQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>One agreement of the supplier.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("agreements/{id:guid}", Name = "supplier-self-service.self-billing.agreements.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Agreement(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnSelfBillingAgreementQuery(PortalHttpRequest.BearerToken(Request), id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Accepts the self-billing procedure electronically.</summary>
    /// <param name="id">The record.</param>
    /// <param name="input">The confirmation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("agreements/{id:guid}/accept", Name = "supplier-self-service.self-billing.agreements.accept")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accept(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SelfBillingConsentInput? input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new AcceptOwnSelfBillingAgreementCommand(PortalHttpRequest.BearerToken(Request), id, input?.Accepted, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>The issued documents.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("documents", Name = "supplier-self-service.self-billing.documents.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Documents(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnSelfBillingDocumentsQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>One issued document with its lines.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("documents/{id:guid}", Name = "supplier-self-service.self-billing.documents.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Document(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnSelfBillingDocumentQuery(PortalHttpRequest.BearerToken(Request), id), cancellationToken).ConfigureAwait(false)));

    /// <summary>The XML or PDF of an issued document.</summary>
    /// <param name="id">The document.</param>
    /// <param name="format">xml or pdf.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("documents/{id:guid}/download/{format:regex(^(xml|pdf)$)}", Name = "supplier-self-service.self-billing.documents.download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, string format, CancellationToken cancellationToken) =>
        SelfBillingHttp.Attachment(this, await mediator.Send(new DownloadOwnSelfBillingDocumentQuery(PortalHttpRequest.BearerToken(Request), id, format), cancellationToken).ConfigureAwait(false));
}
