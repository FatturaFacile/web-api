// <copyright file="RfqBid.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// A supplier bid on an RFQ (Laravel "procurement_supplier_quotes").
/// </summary>
public sealed class RfqBid : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RfqBid"/> class.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="supplierId">The bidding supplier.</param>
    /// <param name="invitationId">The invitation the bid answers.</param>
    public RfqBid(Guid rfqId, Guid supplierId, Guid invitationId)
    {
        RfqId = rfqId;
        SupplierId = supplierId;
        InvitationId = invitationId;
    }

    private RfqBid()
    {
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the RFQ.
    /// </summary>
    public Guid RfqId { get; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; }

    /// <summary>
    /// Gets the invitation.
    /// </summary>
    public Guid InvitationId { get; }

    /// <summary>
    /// Gets the supplier quote reference.
    /// </summary>
    public string? QuoteReference { get; private set; }

    /// <summary>
    /// Gets the quote date.
    /// </summary>
    public DateOnly QuoteDate { get; private set; }

    /// <summary>
    /// Gets the validity limit.
    /// </summary>
    public DateOnly? ValidUntil { get; private set; }

    /// <summary>
    /// Gets the bid currency.
    /// </summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>
    /// Gets the rate converting the bid currency into the RFQ currency.
    /// </summary>
    public decimal ExchangeRateToRfq { get; private set; } = 1m;

    /// <summary>
    /// Gets the payment terms in days.
    /// </summary>
    public int PaymentTermsDays { get; private set; } = 30;

    /// <summary>
    /// Gets the incoterms.
    /// </summary>
    public string? Incoterms { get; private set; }

    /// <summary>
    /// Gets the shipping cost.
    /// </summary>
    public decimal ShippingCost { get; private set; }

    /// <summary>
    /// Gets the customs duty percentage.
    /// </summary>
    public decimal CustomsDutyPercent { get; private set; }

    /// <summary>
    /// Gets the insurance cost.
    /// </summary>
    public decimal InsuranceCost { get; private set; }

    /// <summary>
    /// Gets the other landed charges.
    /// </summary>
    public decimal OtherLandedCharges { get; private set; }

    /// <summary>
    /// Gets the financing cost.
    /// </summary>
    public decimal FinancingCost { get; private set; }

    /// <summary>
    /// Gets the total cost of ownership.
    /// </summary>
    public decimal TotalCostOfOwnership { get; private set; }

    /// <summary>
    /// Gets the longest lead time.
    /// </summary>
    public int? LeadTimeDays { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = InvitationStatuses.BidDraft;

    /// <summary>
    /// Gets the total amount (rounded net).
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets the net total.
    /// </summary>
    public decimal TotalNetAmount { get; private set; }

    /// <summary>
    /// Gets the landed cost.
    /// </summary>
    public decimal TotalLandedCost { get; private set; }

    /// <summary>
    /// Gets the weighted overall score.
    /// </summary>
    public decimal? WeightedOverallScore { get; private set; }

    /// <summary>
    /// Gets the general notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the submitting client address.
    /// </summary>
    public string? SubmittedIpAddress { get; private set; }

    /// <summary>
    /// Gets the submitting client user agent.
    /// </summary>
    public string? SubmittedUserAgent { get; private set; }

    /// <summary>
    /// Gets when the bid was submitted.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// Gets the name of the attached quote file.
    /// </summary>
    public string? QuoteAttachmentFileName { get; private set; }

    /// <summary>
    /// Gets the storage path of the attached quote file.
    /// </summary>
    public string? QuoteAttachmentPath { get; private set; }

    /// <summary>
    /// Gets the SHA-256 of the attached quote file.
    /// </summary>
    public string? QuoteAttachmentSha256 { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the header fields of the bid.
    /// </summary>
    /// <param name="input">The header values.</param>
    public void Revise(RfqBidHeader input)
    {
        ArgumentNullException.ThrowIfNull(input);
        QuoteReference = input.QuoteReference;
        QuoteDate = input.QuoteDate;
        ValidUntil = input.ValidUntil;
        Currency = input.Currency;
        ExchangeRateToRfq = input.ExchangeRateToRfq;
        PaymentTermsDays = Math.Max(0, input.PaymentTermsDays);
        Incoterms = input.Incoterms;
        ShippingCost = input.ShippingCost;
        CustomsDutyPercent = input.CustomsDutyPercent;
        InsuranceCost = input.InsuranceCost;
        OtherLandedCharges = input.OtherLandedCharges;
        LeadTimeDays = input.LeadTimeDays;
        Status = input.Status;
        Notes = input.Notes;
        SubmittedIpAddress = input.IpAddress;
        SubmittedUserAgent = input.UserAgent is { Length: > 500 } agent ? agent[..500] : input.UserAgent;
        SubmittedAt = input.SubmittedAt;
    }

    /// <summary>
    /// Stores the computed totals.
    /// </summary>
    /// <param name="net">The net total.</param>
    /// <param name="landed">The landed cost.</param>
    /// <param name="financing">The financing cost.</param>
    /// <param name="tco">The total cost of ownership.</param>
    public void SetTotals(decimal net, decimal landed, decimal financing, decimal tco)
    {
        TotalNetAmount = net;
        TotalAmount = Math.Round(net, 2, MidpointRounding.AwayFromZero);
        TotalLandedCost = landed;
        FinancingCost = financing;
        TotalCostOfOwnership = tco;
    }

    /// <summary>
    /// Stores the weighted score.
    /// </summary>
    /// <param name="score">The score.</param>
    public void SetScore(decimal score) => WeightedOverallScore = score;

    /// <summary>
    /// Sets the status.
    /// </summary>
    /// <param name="status">The status.</param>
    public void SetStatus(string status) => Status = status;

    /// <summary>
    /// Attaches the quote file.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="path">The storage path.</param>
    /// <param name="sha256">The SHA-256.</param>
    public void AttachQuote(string fileName, string path, string sha256)
    {
        QuoteAttachmentFileName = fileName;
        QuoteAttachmentPath = path;
        QuoteAttachmentSha256 = sha256;
    }
}
