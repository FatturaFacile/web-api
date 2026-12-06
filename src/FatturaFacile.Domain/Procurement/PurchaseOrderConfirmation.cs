// <copyright file="PurchaseOrderConfirmation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The order confirmation a supplier sent for a purchase order (table "purchase_order_confirmations"): its number, the
/// variances against the order and the review a buyer made when the variances exceeded the tolerance.
/// </summary>
/// <param name="purchaseOrderId">The confirmed order.</param>
/// <param name="confirmationNumber">The number the supplier gave to the confirmation.</param>
/// <param name="confirmedAt">The day of the confirmation.</param>
public sealed class PurchaseOrderConfirmation(Guid purchaseOrderId, string confirmationNumber, DateOnly confirmedAt)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the confirmation number.
    /// </summary>
    public const int NumberMaxLength = 80;

    /// <summary>
    /// The maximum length of the notes and of the rejection reason.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the confirmed order.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the number the supplier gave to the confirmation.
    /// </summary>
    public string ConfirmationNumber { get; } = CatalogText.Required(confirmationNumber, NumberMaxLength, nameof(confirmationNumber));

    /// <summary>
    /// Gets the day of the confirmation.
    /// </summary>
    public DateOnly ConfirmedAt { get; } = confirmedAt;

    /// <summary>
    /// Gets the user who recorded the confirmation.
    /// </summary>
    public Guid? ConfirmedBy { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a line differs from the order (quantity, price or a later delivery).
    /// </summary>
    public bool HasVariance { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the variances exceed the tolerance and a buyer must review the confirmation.
    /// </summary>
    public bool RequiresReview { get; private set; }

    /// <summary>
    /// Gets the sum of the line price variances times the quantities.
    /// </summary>
    public decimal PriceVarianceTotal { get; private set; }

    /// <summary>
    /// Gets the sum of the line quantity variances.
    /// </summary>
    public decimal QuantityVarianceTotal { get; private set; }

    /// <summary>
    /// Gets the notes of the supplier.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the review state (see <see cref="ConfirmationReviewStatuses"/>).
    /// </summary>
    public string ReviewStatus { get; private set; } = ConfirmationReviewStatuses.AutoAccepted;

    /// <summary>
    /// Gets the latest delivery day the supplier promised.
    /// </summary>
    public DateOnly? PromisedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the confirmed prices replaced the prices of the order lines.
    /// </summary>
    public bool PriceApplied { get; private set; }

    /// <summary>
    /// Gets the moment the confirmation reached the order.
    /// </summary>
    public DateTime? AppliedAt { get; private set; }

    /// <summary>
    /// Gets the user who reviewed the confirmation.
    /// </summary>
    public Guid? ReviewedBy { get; private set; }

    /// <summary>
    /// Gets the moment of the review.
    /// </summary>
    public DateTime? ReviewedAt { get; private set; }

    /// <summary>
    /// Gets the notes of the reviewer.
    /// </summary>
    public string? ReviewNotes { get; private set; }

    /// <summary>
    /// Gets the reason the confirmation was rejected.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the confirmation waits for a review.
    /// </summary>
    public bool IsPending => string.Equals(ReviewStatus, ConfirmationReviewStatuses.Pending, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records who sent the confirmation and the supplier notes.
    /// </summary>
    /// <param name="user">The user who recorded it, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void RecordedBy(Guid? user, string? notes)
    {
        ConfirmedBy = user;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Stores the outcome of the comparison with the order lines: a confirmation that needs a review waits, any other one is
    /// accepted automatically.
    /// </summary>
    /// <param name="hasVariance">Whether a line differs from the order.</param>
    /// <param name="requiresReview">Whether the variances exceed the tolerance.</param>
    /// <param name="priceVarianceTotal">The total price variance.</param>
    /// <param name="quantityVarianceTotal">The total quantity variance.</param>
    /// <param name="promised">The latest promised delivery day, or <see langword="null"/>.</param>
    public void Assess(bool hasVariance, bool requiresReview, decimal priceVarianceTotal, decimal quantityVarianceTotal, DateOnly? promised)
    {
        HasVariance = hasVariance;
        RequiresReview = requiresReview;
        PriceVarianceTotal = priceVarianceTotal;
        QuantityVarianceTotal = quantityVarianceTotal;
        PromisedDeliveryDate = promised;
        ReviewStatus = requiresReview ? ConfirmationReviewStatuses.Pending : ConfirmationReviewStatuses.AutoAccepted;
    }

    /// <summary>
    /// Marks the confirmation as applied to the order.
    /// </summary>
    /// <param name="at">The moment.</param>
    public void MarkApplied(DateTime at) => AppliedAt = at;

    /// <summary>
    /// Approves the confirmation: it is applied to the order from now on.
    /// </summary>
    /// <param name="reviewer">The reviewing user, or <see langword="null"/>.</param>
    /// <param name="at">The moment of the review.</param>
    /// <param name="notes">The notes of the reviewer, or <see langword="null"/>.</param>
    /// <param name="priceApplied">Whether the confirmed prices replace the prices of the order.</param>
    public void Approve(Guid? reviewer, DateTime at, string? notes, bool priceApplied)
    {
        ReviewStatus = ConfirmationReviewStatuses.Approved;
        ReviewedBy = reviewer;
        ReviewedAt = at;
        ReviewNotes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        PriceApplied = priceApplied;
        AppliedAt = at;
    }

    /// <summary>
    /// Rejects the confirmation: the order keeps its dates and prices.
    /// </summary>
    /// <param name="reviewer">The reviewing user, or <see langword="null"/>.</param>
    /// <param name="at">The moment of the review.</param>
    /// <param name="reason">The reason.</param>
    public void Reject(Guid? reviewer, DateTime at, string reason)
    {
        ReviewStatus = ConfirmationReviewStatuses.Rejected;
        ReviewedBy = reviewer;
        ReviewedAt = at;
        RejectionReason = CatalogText.Required(reason, NotesMaxLength, nameof(reason));
    }
}
