// <copyright file="RfqBidLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// One line of a bid a supplier submits in the portal.
/// </summary>
public sealed record RfqBidLineInput
{
    /// <summary>
    /// Gets the RFQ line the bid answers.
    /// </summary>
    public Guid RfqLineId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the supplier declines to quote the line.
    /// </summary>
    public bool IsNoBid { get; init; }

    /// <summary>
    /// Gets the quoted quantity (the RFQ quantity when omitted).
    /// </summary>
    public decimal? QuotedQuantity { get; init; }

    /// <summary>
    /// Gets the unit price.
    /// </summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>
    /// Gets the discount in percent.
    /// </summary>
    public decimal? DiscountPercent { get; init; }

    /// <summary>
    /// Gets the lead time in days.
    /// </summary>
    public int? LeadTimeDays { get; init; }

    /// <summary>
    /// Gets the day the supplier promises delivery.
    /// </summary>
    public DateOnly? PromisedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the smallest quantity the supplier accepts.
    /// </summary>
    public decimal? MinimumOrderQuantity { get; init; }

    /// <summary>
    /// Gets the notes of the supplier.
    /// </summary>
    public string? SupplierNotes { get; init; }

    /// <summary>
    /// Gets the tax rate in percent (22 when omitted).
    /// </summary>
    public decimal? TaxRate { get; init; }
}
