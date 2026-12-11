// <copyright file="GoodsReceivingReceiptsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.GoodsReceiving;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.GoodsReceiving.Posting;
using FatturaFacile.Application.GoodsReceiving.Quality;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.GoodsReceiving.Voucher;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.GoodsReceiving;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The goods receipts (entrata merci) against a purchase order, module "procurement" (Laravel "GoodsReceiptController"). A receipt
/// is a draft until it is posted; the buyer decides on an out-of-tolerance delivery, the incoming inspection and the supplier
/// defect reports follow the posting, and the internal voucher is available once the receipt is posted.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/goods-receipts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GoodsReceivingReceiptsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the goods receipts as a grid page, latest arrival first.</summary>
    /// <param name="filters">The optional filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of receipts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "goods-receiving.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GoodsReceiptDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Index([FromQuery] GoodsReceiptFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>
    /// Creates a goods receipt draft against a purchase order. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created draft.</returns>
    [HttpPost("", Name = "goods-receiving.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateGoodsReceiptCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceivingPayload.ReceiptAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.saved", "The goods receipt was saved as a draft.", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("goods-receiving.show", new { id = receipt.Id, version = "1" }, ApiResponse.Success(receipt, message));
    }

    /// <summary>Gets a goods receipt with its lines and tracking.</summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    [HttpGet("{id:guid}", Name = "goods-receiving.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var receipt = await mediator.Send(new GetGoodsReceiptQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Replaces the header and the lines of a draft goods receipt; a receipt that is no longer a draft answers 403. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated draft.</returns>
    [HttpPut("{id:guid}", Name = "goods-receiving.update")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateGoodsReceiptCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceivingPayload.ReceiptAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(new UpdateGoodsReceiptCommand(id, command), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.saved", "The goods receipt was saved as a draft.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Deletes a draft goods receipt with its lines; a receipt that is no longer a draft answers 403. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer with a message.</returns>
    [HttpDelete("{id:guid}", Name = "goods-receiving.destroy")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteGoodsReceiptCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.deleted", "The goods receipt was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Checks the delivery tolerances and posts the goods to stock (to quarantine when they need an incoming inspection); a delivery
    /// out of tolerance is held for a buyer ("pending_tolerance_approval") instead. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt, posted, in quality inspection or held.</returns>
    [HttpPost("{id:guid}/post", Name = "goods-receiving.post")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, CancellationToken cancellationToken)
    {
        var receipt = await mediator.Send(new PostGoodsReceiptCommand(id), cancellationToken).ConfigureAwait(false);
        var held = string.Equals(receipt.Status, ReceiptStatuses.PendingToleranceApproval, StringComparison.Ordinal);
        var message = held
            ? await messages.TranslateAsync("goods_receiving.messages.held_for_tolerance", "The delivery is out of tolerance and waits for a buyer.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("goods_receiving.messages.posted", "The goods receipt was posted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Authorises an out-of-tolerance delivery (a buyer other than the receiver); the blocked lines read "approved_override" and the
    /// receiver can post. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="body">The required "notes" of the decision, 3 to 2000 characters.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt, back to the draft.</returns>
    [HttpPost("{id:guid}/approve-tolerance", Name = "goods-receiving.approve-tolerance")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApproveTolerance(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<DecideGoodsReceiptToleranceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceivingPayload.DecisionAsync(id, approve: true, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.tolerance_approved", "The out-of-tolerance delivery was authorised.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Refuses an out-of-tolerance delivery (a buyer other than the receiver); the receipt goes back to the receiver to correct the
    /// quantities. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="body">The required "notes" of the decision, 3 to 2000 characters.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt, back to the draft.</returns>
    [HttpPost("{id:guid}/reject-tolerance", Name = "goods-receiving.reject-tolerance")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RejectTolerance(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<DecideGoodsReceiptToleranceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceivingPayload.DecisionAsync(id, approve: false, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.tolerance_rejected", "The out-of-tolerance delivery was refused.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Cancels a draft or held goods receipt; a posted receipt answers 403. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled receipt.</returns>
    [HttpPost("{id:guid}/cancel", Name = "goods-receiving.cancel")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var receipt = await mediator.Send(new CancelGoodsReceiptCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.cancelled", "The goods receipt was cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Records the outcome of the incoming inspection of a quarantined line: "approve", "downgrade" (to the chosen location) or
    /// "reject_return" (the goods stay in quarantine for the supplier return). A line that is not waiting for the inspection answers 409.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="lineId">The line identifier.</param>
    /// <param name="body">The "outcome", the optional "quantity", "destination_location_id" and "notes".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    [HttpPost("{id:guid}/lines/{lineId:guid}/quality-resolution", Name = "goods-receiving.quality-resolution")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ResolveQuality(Guid id, Guid lineId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ResolveQualityCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceivingPayload.QualityAsync(id, lineId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.quality_resolved", "The inspection outcome was recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Raises a supplier-defect Non-Conformity Report from a receipt line, one per line; a line that has one answers 409. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="lineId">The line identifier.</param>
    /// <param name="body">The "severity" and the optional "title", "description" and "quantity".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt with the report on the line.</returns>
    [HttpPost("{id:guid}/lines/{lineId:guid}/ncr", Name = "goods-receiving.raise-ncr")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OpenNcr(Guid id, Guid lineId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RaiseNcrCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceivingPayload.NcrAsync(id, lineId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.ncr_raised", "The Non-Conformity Report was raised.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(receipt, message));
    }

    /// <summary>Gets the internal goods receipt voucher of a posted receipt as structured data; any other receipt answers 403.</summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The voucher.</returns>
    [HttpGet("{id:guid}/voucher", Name = "goods-receiving.voucher")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<GoodsReceiptVoucherDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Voucher(Guid id, CancellationToken cancellationToken)
    {
        var voucher = await mediator.Send(new GetGoodsReceiptVoucherQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(voucher, message));
    }

    /// <summary>Downloads the internal goods receipt voucher of a posted receipt as a PDF; any other receipt answers 403.</summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/voucher-pdf", Name = "goods-receiving.voucher-pdf")]
    [ModuleAccess(ProcurementModule.Code)]
    [Produces("application/pdf", "application/json")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VoucherPdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetGoodsReceiptVoucherPdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), "application/pdf", file.FileName);
    }

    private async Task<IActionResult> ListAsync(GoodsReceiptFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListGoodsReceiptsQuery(GridRequestReader.Read(Request.Query), filters.ReceiptNumber, filters.SupplierDdtNumber, filters.PoNumber, filters.SupplierId, filters.WarehouseId, filters.Status, filters.PackageCondition, filters.ArrivalFrom, filters.ArrivalTo);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("goods_receiving.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
