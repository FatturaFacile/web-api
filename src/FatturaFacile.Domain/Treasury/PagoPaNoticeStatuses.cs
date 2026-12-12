// <copyright file="PagoPaNoticeStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The statuses of a pagoPA payment notice (Laravel "PagoPaPaymentNotice" constants).
/// </summary>
public static class PagoPaNoticeStatuses
{
    /// <summary>The notice was issued and awaits the payment.</summary>
    public const string Pending = "pending";

    /// <summary>The debtor paid the notice.</summary>
    public const string Paid = "paid";

    /// <summary>The notice passed its due date unpaid.</summary>
    public const string Expired = "expired";

    /// <summary>The notice was cancelled before the payment.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status, as the list filter accepts them.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Paid, Expired, Cancelled];
}
