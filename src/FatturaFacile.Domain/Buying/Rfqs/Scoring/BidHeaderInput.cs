// <copyright file="BidHeaderInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs.Scoring;

/// <summary>
/// A bid as the scoring sees it (Laravel "BidHeaderInput").
/// </summary>
public sealed record BidHeaderInput
{
    /// <summary>
    /// Gets the bid.
    /// </summary>
    public required Guid BidId { get; init; }

    /// <summary>
    /// Gets the bidding supplier.
    /// </summary>
    public required Guid SupplierId { get; init; }

    /// <summary>
    /// Gets the rate converting the bid currency into the RFQ currency.
    /// </summary>
    public decimal ExchangeRateToRfq { get; init; } = 1m;

    /// <summary>
    /// Gets the shipping cost.
    /// </summary>
    public decimal ShippingCost { get; init; }

    /// <summary>
    /// Gets the supplier rating score (0 to 100).
    /// </summary>
    public decimal SupplierRatingScore { get; init; } = 75m;

    /// <summary>
    /// Gets the bid lines.
    /// </summary>
    public IReadOnlyList<BidLineInput> Lines { get; init; } = [];

    /// <summary>
    /// Gets the customs duty percentage.
    /// </summary>
    public decimal CustomsDutyPercent { get; init; }

    /// <summary>
    /// Gets the insurance cost.
    /// </summary>
    public decimal InsuranceCost { get; init; }

    /// <summary>
    /// Gets the other landed charges.
    /// </summary>
    public decimal OtherLandedCharges { get; init; }

    /// <summary>
    /// Gets the payment terms in days.
    /// </summary>
    public int PaymentTermsDays { get; init; }

    /// <summary>
    /// Gets the annual cost of capital percentage that prices the payment terms.
    /// </summary>
    public decimal CostOfCapitalAnnualPercent { get; init; }

    /// <summary>
    /// Gets the reference payment terms in days the bids are compared against.
    /// </summary>
    public int ReferencePaymentTermsDays { get; init; }
}
