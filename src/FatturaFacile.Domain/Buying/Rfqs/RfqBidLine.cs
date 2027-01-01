// <copyright file="RfqBidLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// A line of a supplier bid, answering one RFQ line (or declining it with "no bid").
/// </summary>
public sealed class RfqBidLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RfqBidLine"/> class.
    /// </summary>
    /// <param name="bidId">The bid.</param>
    /// <param name="rfqLineId">The RFQ line.</param>
    /// <param name="isNoBid">Whether the supplier declines the line.</param>
    /// <param name="quantity">The quoted quantity.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <param name="discountPercent">The discount percentage.</param>
    public RfqBidLine(Guid bidId, Guid rfqLineId, bool isNoBid, decimal quantity, decimal unitPrice, decimal discountPercent)
    {
        SupplierQuoteId = bidId;
        RfqLineId = rfqLineId;
        IsNoBid = isNoBid;
        Quantity = quantity;
        UnitPrice = isNoBid ? 0m : unitPrice;
        DiscountPercent = isNoBid ? 0m : discountPercent;
    }

    private RfqBidLine()
    {
    }

    /// <summary>
    /// Gets the smallest quantity the supplier accepts.
    /// </summary>
    public decimal? MinimumOrderQuantity { get; private set; }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the bid.
    /// </summary>
    public Guid SupplierQuoteId { get; }

    /// <summary>
    /// Gets the RFQ line.
    /// </summary>
    public Guid RfqLineId { get; }

    /// <summary>
    /// Gets a value indicating whether the line is a no-bid.
    /// </summary>
    public bool IsNoBid { get; }

    /// <summary>
    /// Gets the quoted quantity.
    /// </summary>
    public decimal Quantity { get; }

    /// <summary>
    /// Gets the unit price.
    /// </summary>
    public decimal UnitPrice { get; }

    /// <summary>
    /// Gets the discount percentage.
    /// </summary>
    public decimal DiscountPercent { get; }

    /// <summary>
    /// Gets the unit price after the discount.
    /// </summary>
    public decimal NetUnitPrice { get; private set; }

    /// <summary>
    /// Gets the tax rate.
    /// </summary>
    public decimal TaxRate { get; private set; } = 22m;

    /// <summary>
    /// Gets the rounded net line total.
    /// </summary>
    public decimal LineTotal { get; private set; }

    /// <summary>
    /// Gets the net line total.
    /// </summary>
    public decimal LineTotalNet { get; private set; }

    /// <summary>
    /// Gets the lead time in days.
    /// </summary>
    public int? LeadTimeDays { get; private set; }

    /// <summary>
    /// Gets the promised delivery date.
    /// </summary>
    public DateOnly? PromisedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets the supplier notes.
    /// </summary>
    public string? SupplierNotes { get; private set; }

    /// <summary>
    /// Gets the weighted line score.
    /// </summary>
    public decimal? LineWeightedScore { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the line won the award.
    /// </summary>
    public bool IsAwarded { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the computed prices and the delivery details.
    /// </summary>
    /// <param name="netUnitPrice">The net unit price.</param>
    /// <param name="lineTotalNet">The net line total.</param>
    /// <param name="taxRate">The tax rate.</param>
    /// <param name="leadTimeDays">The lead time.</param>
    /// <param name="promised">The promised delivery date.</param>
    /// <param name="notes">The supplier notes.</param>
    public void SetPricing(decimal netUnitPrice, decimal lineTotalNet, decimal taxRate, int? leadTimeDays, DateOnly? promised, string? notes)
    {
        NetUnitPrice = netUnitPrice;
        LineTotalNet = lineTotalNet;
        LineTotal = Math.Round(lineTotalNet, 2, MidpointRounding.AwayFromZero);
        TaxRate = taxRate;
        LeadTimeDays = leadTimeDays;
        PromisedDeliveryDate = promised;
        SupplierNotes = notes;
    }

    /// <summary>
    /// Stores the smallest quantity the supplier accepts for the line.
    /// </summary>
    /// <param name="quantity">The quantity, or empty.</param>
    public void SetMinimumOrder(decimal? quantity) => MinimumOrderQuantity = quantity;

    /// <summary>
    /// Stores the weighted score.
    /// </summary>
    /// <param name="score">The score.</param>
    public void SetScore(decimal score) => LineWeightedScore = score;

    /// <summary>
    /// Marks the line as awarded or not.
    /// </summary>
    /// <param name="awarded">The flag.</param>
    public void SetAwarded(bool awarded) => IsAwarded = awarded;
}
