// <copyright file="MatchDiscrepancyReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The reasons a line or a run is a discrepancy (Laravel "MatchDiscrepancyReason").
/// </summary>
public static class MatchDiscrepancyReasons
{
    /// <summary>
    /// The invoice cannot be tied to a purchase order.
    /// </summary>
    public const string NoPurchaseOrder = "no_purchase_order";

    /// <summary>
    /// The invoice line has no order line.
    /// </summary>
    public const string UnmatchedLine = "unmatched_line";

    /// <summary>
    /// The price is above the tolerance.
    /// </summary>
    public const string PriceAboveTolerance = "price_above_tolerance";

    /// <summary>
    /// The quantity is above what was received.
    /// </summary>
    public const string QuantityAboveReceived = "quantity_above_received";

    /// <summary>
    /// The quantity is above what was ordered.
    /// </summary>
    public const string QuantityAboveOrdered = "quantity_above_ordered";

    /// <summary>
    /// The goods were not received.
    /// </summary>
    public const string NotReceived = "not_received";

    /// <summary>
    /// The quantity was already billed.
    /// </summary>
    public const string DuplicateBilling = "duplicate_billing";

    /// <summary>
    /// The currencies of the order and the invoice cannot be compared.
    /// </summary>
    public const string CurrencyMismatch = "currency_mismatch";

    /// <summary>
    /// The invoice total is above the value still billable.
    /// </summary>
    public const string HeaderAboveTolerance = "header_above_tolerance";
}
