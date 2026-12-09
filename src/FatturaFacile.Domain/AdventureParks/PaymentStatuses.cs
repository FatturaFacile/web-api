// <copyright file="PaymentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Payment states of a ticket.
/// </summary>
public static class PaymentStatuses
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>Not paid yet.</summary>
    public const string Pending = "PENDING";

    /// <summary>Paid.</summary>
    public const string Paid = "PAID";

    /// <summary>Paid back.</summary>
    public const string Refunded = "REFUNDED";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Paid, Refunded];
}
