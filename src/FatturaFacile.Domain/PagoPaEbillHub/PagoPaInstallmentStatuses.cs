// <copyright file="PagoPaInstallmentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>Whether an installment of a debt position was paid.</summary>
public static class PagoPaInstallmentStatuses
{
    /// <summary>Not paid.</summary>
    public const string Unpaid = "unpaid";

    /// <summary>Paid.</summary>
    public const string Paid = "paid";

    /// <summary>Withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Not payable any more.</summary>
    public const string Expired = "expired";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Unpaid, Paid, Cancelled, Expired];
}
