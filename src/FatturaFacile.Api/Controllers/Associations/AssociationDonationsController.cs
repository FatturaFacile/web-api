// <copyright file="AssociationDonationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Donations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Donations and their receipts.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationDonationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists donations (grid protocol).</summary>
    /// <param name="year">The year filter.</param>
    /// <param name="campaignId">The campaign filter.</param>
    /// <param name="donorId">The donor filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("donations", Name = "associations.donations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DonationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] int? year, [FromQuery(Name = "campaign_id")] Guid? campaignId, [FromQuery(Name = "donor_id")] Guid? donorId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDonationsQuery(GridRequestReader.Read(Request.Query), year, campaignId, donorId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.donations_loaded", "Donations retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records a donation; money is posted to the ledger.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("donations", Name = "associations.donations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DonationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] RecordDonationPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Issues the numbered receipt of a donation.</summary>
    /// <param name="id">The donation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("donations/{id:guid}/receipt", Name = "associations.donations.receipt")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DonationReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IssueReceipt(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new IssueDonationReceiptCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.donation_receipt_issued", "Receipt issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Cancels a receipt; it keeps its number.</summary>
    /// <param name="id">The receipt.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("donation-receipts/{id:guid}/cancel", Name = "associations.donation-receipts.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DonationReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> CancelReceipt(Guid id, [FromBody] CancelDonationReceiptPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return CancelReceiptCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Prints a receipt.</summary>
    /// <param name="id">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("donation-receipts/{id:guid}/pdf", Name = "associations.donation-receipts.pdf")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReceiptPdf(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDonationReceiptPdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    private async Task<IActionResult> StoreCoreAsync(RecordDonationPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordDonationCommand(payload.DonorId, payload.CampaignId, payload.Kind, payload.Amount, payload.InKindDescription, payload.ReceivedOn, payload.PaymentMethod, payload.PaymentChannel, payload.Purpose, payload.RevenueAccountId, payload.CostCenterId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.donation_recorded", "Donation recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CancelReceiptCoreAsync(Guid id, CancelDonationReceiptPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelDonationReceiptCommand(id, payload.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.donation_receipt_cancelled", "Receipt cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
