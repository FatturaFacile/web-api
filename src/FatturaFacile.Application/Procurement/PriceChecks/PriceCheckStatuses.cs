// <copyright file="PriceCheckStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// The outcomes of the comparison of an invoice line with the order.
/// </summary>
public static class PriceCheckStatuses
{
    /// <summary>
    /// The price agrees with the order and with the list price, within the tolerance.
    /// </summary>
    public const string Ok = "ok";

    /// <summary>
    /// The invoiced price is above the ordered price by more than the tolerance.
    /// </summary>
    public const string AboveOrder = "above_order";

    /// <summary>
    /// The invoiced price is below the ordered price by more than the tolerance.
    /// </summary>
    public const string BelowOrder = "below_order";

    /// <summary>
    /// The invoiced price agrees with the order but is above the list price by more than the tolerance.
    /// </summary>
    public const string AboveList = "above_list";

    /// <summary>
    /// No order line matches the invoice line.
    /// </summary>
    public const string Unmatched = "unmatched";
}
