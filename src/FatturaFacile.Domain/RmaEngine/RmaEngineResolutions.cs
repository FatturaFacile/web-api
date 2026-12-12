// <copyright file="RmaEngineResolutions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// How a returned line is settled financially (Laravel enum "FinancialResolution").
/// </summary>
public static class RmaEngineResolutions
{
    /// <summary>The customer gets a credit note and the money back.</summary>
    public const string CreditNoteRefund = "credit_note_refund";

    /// <summary>The customer gets a zero-charge replacement.</summary>
    public const string ReplacementShipment = "replacement_shipment";

    /// <summary>The customer gets store credit on a gift card.</summary>
    public const string StoreCreditGiftCard = "store_credit_gift_card";

    /// <summary>The line is rejected without refund.</summary>
    public const string RejectNoRefund = "reject_no_refund";

    /// <summary>The maximum length of a resolution.</summary>
    public const int MaxLength = 30;

    /// <summary>Gets every resolution.</summary>
    public static IReadOnlyList<string> All { get; } = [CreditNoteRefund, ReplacementShipment, StoreCreditGiftCard, RejectNoRefund];

    /// <summary>
    /// Whether a resolution gives money (or its equivalent) back, so it reverses commissions.
    /// </summary>
    /// <param name="resolution">The resolution.</param>
    /// <returns><see langword="true"/> for a credit note refund or a store credit.</returns>
    public static bool ReversesRevenue(string resolution) =>
        string.Equals(resolution, CreditNoteRefund, StringComparison.Ordinal) || string.Equals(resolution, StoreCreditGiftCard, StringComparison.Ordinal);
}
