// <copyright file="DepositStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The lifecycle of a deposit.
/// </summary>
public static class DepositStatuses
{
    /// <summary>Receipt issued, money not in.</summary>
    public const string IssuedUnpaid = "issued_unpaid";

    /// <summary>Money held.</summary>
    public const string HeldActive = "held_active";

    /// <summary>Imputed to the price.</summary>
    public const string ConvertedToAdvance = "converted_to_advance";

    /// <summary>Deducted by the final invoice.</summary>
    public const string DeductedInFinalInvoice = "deducted_in_final_invoice";

    /// <summary>Forfeited on breach.</summary>
    public const string ForfeitedOnBreach = "forfeited_on_breach";

    /// <summary>Refunded once.</summary>
    public const string RefundedSingle = "refunded_single";

    /// <summary>Refunded double.</summary>
    public const string RefundedDoubleArt1385 = "refunded_double_art1385";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [IssuedUnpaid, HeldActive, ConvertedToAdvance, DeductedInFinalInvoice, ForfeitedOnBreach, RefundedSingle, RefundedDoubleArt1385];
}
