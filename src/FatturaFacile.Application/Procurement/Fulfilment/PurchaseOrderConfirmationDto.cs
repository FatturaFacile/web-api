// <copyright file="PurchaseOrderConfirmationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A supplier order confirmation as the confirmation resource of the procurement module shows it.
/// </summary>
/// <param name="Id">The confirmation.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="ConfirmationNumber">The number the supplier gave.</param>
/// <param name="HasVariance">Whether a line differs from the order.</param>
/// <param name="RequiresReview">Whether a buyer has to review the confirmation.</param>
/// <param name="Notes">The notes of the supplier.</param>
/// <param name="ReviewStatus">The review status.</param>
/// <param name="PromisedDeliveryDate">The latest delivery day promised.</param>
/// <param name="PriceApplied">Whether the confirmed prices replaced the order prices.</param>
/// <param name="AppliedAt">When the confirmation reached the order.</param>
/// <param name="ReviewedBy">The reviewer.</param>
/// <param name="ReviewedAt">When the confirmation was reviewed.</param>
/// <param name="ReviewNotes">The notes of the reviewer.</param>
/// <param name="RejectionReason">The reason of a rejection.</param>
/// <param name="ConfirmedAt">The day of the confirmation.</param>
/// <param name="PriceVarianceTotal">The total price variance (two decimals).</param>
/// <param name="QuantityVarianceTotal">The total quantity variance (four decimals).</param>
/// <param name="Lines">The lines.</param>
public sealed record PurchaseOrderConfirmationDto(
    Guid Id,
    Guid PurchaseOrderId,
    string ConfirmationNumber,
    bool HasVariance,
    bool RequiresReview,
    string? Notes,
    string ReviewStatus,
    DateOnly? PromisedDeliveryDate,
    bool PriceApplied,
    DateTime? AppliedAt,
    Guid? ReviewedBy,
    DateTime? ReviewedAt,
    string? ReviewNotes,
    string? RejectionReason,
    DateOnly ConfirmedAt,
    string PriceVarianceTotal,
    string QuantityVarianceTotal,
    IReadOnlyList<PurchaseOrderConfirmationLineDto> Lines);
