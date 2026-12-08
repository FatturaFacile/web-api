// <copyright file="Rfq.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// A request for quotation sent to several suppliers (Laravel "procurement_rfqs").
/// </summary>
public sealed class Rfq : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Rfq"/> class.
    /// </summary>
    /// <param name="number">The gapless RFQ number.</param>
    /// <param name="title">The title.</param>
    public Rfq(string number, string title)
    {
        RfqNumber = CatalogText.Required(number, 100, nameof(number));
        Title = CatalogText.Required(title, 255, nameof(title));
    }

    private Rfq()
    {
        RfqNumber = string.Empty;
        Title = string.Empty;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the number.
    /// </summary>
    public string RfqNumber { get; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the source requisition.
    /// </summary>
    public Guid? PurchaseRequisitionId { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = RfqStatuses.Draft;

    /// <summary>
    /// Gets the issue date.
    /// </summary>
    public DateOnly? IssueDate { get; private set; }

    /// <summary>
    /// Gets the response deadline day.
    /// </summary>
    public DateOnly ResponseDeadline { get; private set; }

    /// <summary>
    /// Gets the submission deadline instant.
    /// </summary>
    public DateTime? SubmissionDeadline { get; private set; }

    /// <summary>
    /// Gets the expected delivery date.
    /// </summary>
    public DateOnly? ExpectedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>
    /// Gets the incoterms.
    /// </summary>
    public string? Incoterms { get; private set; }

    /// <summary>
    /// Gets the JSON evaluation weights.
    /// </summary>
    public string? EvaluationWeightsJson { get; private set; }

    /// <summary>
    /// Gets a value indicating whether bids stay sealed until the deadline.
    /// </summary>
    public bool SealedBidding { get; private set; }

    /// <summary>
    /// Gets the buyer.
    /// </summary>
    public Guid? BuyerUserId { get; private set; }

    /// <summary>
    /// Gets the cost center.
    /// </summary>
    public Guid? CostCenterId { get; private set; }

    /// <summary>
    /// Gets the award mode ("full" or "split").
    /// </summary>
    public string? AwardMode { get; private set; }

    /// <summary>
    /// Gets the single winning supplier.
    /// </summary>
    public Guid? AwardedSupplierId { get; private set; }

    /// <summary>
    /// Gets the single winning bid.
    /// </summary>
    public Guid? AwardedQuoteId { get; private set; }

    /// <summary>
    /// Gets the single generated purchase order.
    /// </summary>
    public Guid? PurchaseOrderId { get; private set; }

    /// <summary>
    /// Gets when it was awarded.
    /// </summary>
    public DateTime? AwardedAt { get; private set; }

    /// <summary>
    /// Gets who awarded it.
    /// </summary>
    public Guid? AwardedByUserId { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Gets the evaluation weights.
    /// </summary>
    /// <returns>The weights.</returns>
    public EvaluationWeights Weights() => EvaluationWeights.FromJson(EvaluationWeightsJson);

    /// <summary>
    /// Gets the effective deadline: the submission deadline, else the end of the response day.
    /// </summary>
    /// <returns>The instant (UTC).</returns>
    public DateTime EffectiveDeadline() => SubmissionDeadline ?? ResponseDeadline.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);

    /// <summary>
    /// Determines whether the bids are hidden at <paramref name="now"/>.
    /// </summary>
    /// <param name="now">The instant.</param>
    /// <returns><see langword="true"/> when sealed.</returns>
    public bool IsSealedAt(DateTime now) =>
        SealedBidding && !StatusMatch.In(Status, RfqStatuses.Draft, RfqStatuses.Awarded, RfqStatuses.Cancelled) && now < EffectiveDeadline();

    /// <summary>
    /// Replaces the header fields.
    /// </summary>
    /// <param name="header">The header fields.</param>
    public void Revise(RfqHeader header)
    {
        ArgumentNullException.ThrowIfNull(header);
        Title = CatalogText.Required(header.Title, 255, nameof(header));
        Description = CatalogText.Optional(header.Description, 5000, nameof(header));
        Currency = CatalogText.Required(header.Currency, 3, nameof(header)).ToUpperInvariant();
        Incoterms = CatalogText.Optional(header.Incoterms, 16, nameof(header));
        SubmissionDeadline = header.Deadline;
        ResponseDeadline = DateOnly.FromDateTime(header.Deadline);
        ExpectedDeliveryDate = header.ExpectedDelivery;
        EvaluationWeightsJson = header.Weights.ToJson();
        SealedBidding = header.SealedBidding;
        CostCenterId = header.CostCenterId;
        Notes = CatalogText.Optional(header.Notes, 2000, nameof(header));
    }

    /// <summary>
    /// Links the RFQ to a requisition and its buyer.
    /// </summary>
    /// <param name="requisitionId">The requisition.</param>
    /// <param name="buyerUserId">The buyer.</param>
    public void SetOrigin(Guid? requisitionId, Guid? buyerUserId)
    {
        PurchaseRequisitionId = requisitionId;
        BuyerUserId = buyerUserId;
    }

    /// <summary>
    /// Opens the RFQ for bidding.
    /// </summary>
    /// <param name="today">The issue date.</param>
    public void Publish(DateOnly today)
    {
        Status = RfqStatuses.BiddingOpen;
        IssueDate = today;
    }

    /// <summary>
    /// Opens the RFQ for bidding and pins its submission deadline.
    /// </summary>
    /// <param name="today">The issue date.</param>
    /// <param name="deadline">The submission deadline the invitations expire at.</param>
    public void Publish(DateOnly today, DateTime deadline)
    {
        Publish(today);
        SubmissionDeadline = deadline;
        ResponseDeadline = DateOnly.FromDateTime(deadline);
    }

    /// <summary>
    /// Issues the RFQ the legacy way (without portal invitations).
    /// </summary>
    /// <param name="today">The issue date.</param>
    public void Issue(DateOnly today)
    {
        Status = RfqStatuses.Issued;
        IssueDate = today;
    }

    /// <summary>
    /// Moves the deadline (an evaluating or expired RFQ reopens).
    /// </summary>
    /// <param name="deadline">The new deadline.</param>
    public void ExtendDeadline(DateTime deadline)
    {
        if (StatusMatch.In(Status, RfqStatuses.UnderEvaluation, RfqStatuses.Expired))
        {
            Status = RfqStatuses.BiddingOpen;
        }

        SubmissionDeadline = deadline;
        ResponseDeadline = DateOnly.FromDateTime(deadline);
    }

    /// <summary>
    /// Cancels the RFQ.
    /// </summary>
    public void Cancel() => Status = RfqStatuses.Cancelled;

    /// <summary>
    /// Records the award.
    /// </summary>
    /// <param name="mode">The award mode.</param>
    /// <param name="at">The instant.</param>
    /// <param name="userId">The user.</param>
    /// <param name="singleSupplierId">The only winning supplier, if any.</param>
    /// <param name="singleBidId">The only winning bid, if any.</param>
    /// <param name="singleOrderId">The only generated order, if any.</param>
    public void Award(string mode, DateTime at, Guid? userId, Guid? singleSupplierId, Guid? singleBidId, Guid? singleOrderId)
    {
        Status = RfqStatuses.Awarded;
        AwardMode = mode;
        AwardedAt = at;
        AwardedByUserId = userId;
        AwardedSupplierId = singleSupplierId;
        AwardedQuoteId = singleBidId;
        PurchaseOrderId = singleOrderId;
    }
}
