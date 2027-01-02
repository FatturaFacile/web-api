// <copyright file="SupplierSelfServiceAsnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Portal;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The shipping notices of a supplier on its portal, scoped to the supplier and company of the session.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-self-service/asns")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class SupplierSelfServiceAsnsController(ISender mediator) : ControllerBase
{
    /// <summary>Lists the supplier's notices.</summary>
    /// <param name="status">The status filter.</param>
    /// <param name="purchaseOrderId">The order filter.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of notices.</returns>
    [HttpGet(Name = "supplier-self-service.asns.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery(Name = "purchase_order_id")] Guid? purchaseOrderId, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListOwnAsnsQuery(PortalHttpRequest.BearerToken(Request), status, purchaseOrderId, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates a draft notice.</summary>
    /// <param name="input">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft.</returns>
    [HttpPost(Name = "supplier-self-service.asns.store")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] AsnInput input, CancellationToken cancellationToken)
    {
        var command = new CreateOwnAsnCommand(PortalHttpRequest.BearerToken(Request), input, SupplierPortalHttp.Client(HttpContext));
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(await mediator.Send(command, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Reads one notice.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice as it now is.</returns>
    [HttpGet("{id:guid}", Name = "supplier-self-service.asns.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnAsnQuery(PortalHttpRequest.BearerToken(Request), id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Replaces the content of a draft.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="input">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft.</returns>
    [HttpPut("{id:guid}", Name = "supplier-self-service.asns.update")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] AsnInput input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new UpdateOwnAsnCommand(PortalHttpRequest.BearerToken(Request), id, input, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Sends a draft to the buyer.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice as it now is.</returns>
    [HttpPost("{id:guid}/submit", Name = "supplier-self-service.asns.submit")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new SubmitOwnAsnCommand(PortalHttpRequest.BearerToken(Request), id, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Cancels a notice that is not being received.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="input">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice as it now is.</returns>
    [HttpPost("{id:guid}/cancel", Name = "supplier-self-service.asns.cancel")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] AsnCancelInput? input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new CancelOwnAsnCommand(PortalHttpRequest.BearerToken(Request), id, input?.Reason, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Downloads the packing list.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/packing-list", Name = "supplier-self-service.asns.packing-list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> PackingList(Guid id, CancellationToken cancellationToken) =>
        DownloadAsync(new DownloadOwnAsnDocumentQuery(PortalHttpRequest.BearerToken(Request), id, Labels: false, Sscc: null), cancellationToken);

    /// <summary>Downloads the SSCC labels.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="sscc">The only unit to print.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/sscc-labels", Name = "supplier-self-service.asns.sscc-labels")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Labels(Guid id, [FromQuery] string? sscc, CancellationToken cancellationToken) =>
        DownloadAsync(new DownloadOwnAsnDocumentQuery(PortalHttpRequest.BearerToken(Request), id, Labels: true, sscc), cancellationToken);

    private async Task<IActionResult> DownloadAsync(DownloadOwnAsnDocumentQuery query, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
