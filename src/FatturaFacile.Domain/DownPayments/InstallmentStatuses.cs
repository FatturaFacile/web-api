// <copyright file="InstallmentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The lifecycle of an installment of the payment plan.
/// </summary>
public static class InstallmentStatuses
{
    /// <summary>Not emitted yet.</summary>
    public const string Planned = "planned";

    /// <summary>Asked for, not collected.</summary>
    public const string Requested = "requested";

    /// <summary>Invoiced.</summary>
    public const string Invoiced = "invoiced";

    /// <summary>Collected.</summary>
    public const string Paid = "paid";

    /// <summary>Converted into an advance invoice.</summary>
    public const string Converted = "converted";

    /// <summary>Forfeited on breach.</summary>
    public const string Forfeited = "forfeited";

    /// <summary>Refunded.</summary>
    public const string Refunded = "refunded";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Planned, Requested, Invoiced, Paid, Converted, Forfeited, Refunded, Cancelled];
}
