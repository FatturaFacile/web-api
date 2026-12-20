// <copyright file="PagoPaPaymentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>Whether a debt position was paid.</summary>
public static class PagoPaPaymentStatuses
{
    /// <summary>Nothing was paid.</summary>
    public const string Unpaid = "unpaid";

    /// <summary>Part of it was paid.</summary>
    public const string PartiallyPaid = "partially_paid";

    /// <summary>Paid, as the receipt (RT) says.</summary>
    public const string PaidRt = "paid_rt";

    /// <summary>Paid and matched with the flow of the settlement (FdR).</summary>
    public const string ReconciledFdr = "reconciled_fdr";

    /// <summary>Paid and given back.</summary>
    public const string Refunded = "refunded";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Unpaid, PartiallyPaid, PaidRt, ReconciledFdr, Refunded];
}
