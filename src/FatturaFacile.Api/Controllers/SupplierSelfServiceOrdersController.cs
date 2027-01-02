// <copyright file="SupplierSelfServiceOrdersController.cs" company="Fattura Facile">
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

/// <summary>The purchase orders of the signed-in supplier: confirmation, change proposals and shared files.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-self-service")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class SupplierSelfServiceOrdersController(ISender mediator) : ControllerBase
{
    /// <summary>Lists the purchase orders of the supplier.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("purchase-orders", Name = "supplier-self-service.purchase-orders.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Orders(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnOrdersQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Shows a purchase order.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("purchase-orders/{id:guid}", Name = "supplier-self-service.purchase-orders.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Order(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnOrderQuery(PortalHttpRequest.BearerToken(Request), id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Shows the workspace of a purchase order.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("purchase-orders/{id:guid}/workspace", Name = "supplier-self-service.purchase-orders.workspace")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Workspace(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnOrderWorkspaceQuery(PortalHttpRequest.BearerToken(Request), id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Confirms an order as it is.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The confirmation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("purchase-orders/{id:guid}/confirm", Name = "supplier-self-service.purchase-orders.confirm")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ConfirmOrderInput? input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ConfirmOwnOrderCommand(PortalHttpRequest.BearerToken(Request), id, input ?? new ConfirmOrderInput(ConfirmationNumber: null, Notes: null), SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists the files shared on an order.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("purchase-orders/{id:guid}/attachments", Name = "supplier-self-service.purchase-orders.attachments.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Attachments(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnOrderAttachmentsQuery(PortalHttpRequest.BearerToken(Request), id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Downloads a file shared on an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="shareId">The shared file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the file.</returns>
    [HttpGet("purchase-orders/{id:guid}/attachments/{shareId:guid}/download", Name = "supplier-self-service.purchase-orders.attachments.download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, Guid shareId, CancellationToken cancellationToken)
    {
        var query = new DownloadOwnOrderAttachmentQuery(PortalHttpRequest.BearerToken(Request), id, shareId, SupplierPortalHttp.Client(HttpContext));
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Proposes changes to an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="input">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("purchase-orders/{id:guid}/change-proposals", Name = "supplier-self-service.purchase-orders.change-proposals.store")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Propose(Guid id, [FromBody] ChangeProposalInput input, CancellationToken cancellationToken)
    {
        var command = new SubmitChangeProposalCommand(PortalHttpRequest.BearerToken(Request), id, input, SupplierPortalHttp.Client(HttpContext));
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(await mediator.Send(command, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Lists the change proposals of the supplier.</summary>
    /// <param name="status">The status.</param>
    /// <param name="purchaseOrderId">The order.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("change-proposals", Name = "supplier-self-service.change-proposals.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Proposals([FromQuery] string? status, [FromQuery(Name = "purchase_order_id")] Guid? purchaseOrderId, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListOwnChangeProposalsQuery(PortalHttpRequest.BearerToken(Request), status, purchaseOrderId, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Shows a change proposal.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("change-proposals/{id:guid}", Name = "supplier-self-service.change-proposals.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Proposal(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnChangeProposalQuery(PortalHttpRequest.BearerToken(Request), id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Withdraws a change proposal.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("change-proposals/{id:guid}/withdraw", Name = "supplier-self-service.change-proposals.withdraw")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Withdraw(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new WithdrawChangeProposalCommand(PortalHttpRequest.BearerToken(Request), id, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));
}
