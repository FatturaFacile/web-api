// <copyright file="BillingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Where a drafted document stands; the client keeps it in the draft.</summary>
public static class BillingStatuses
{
    /// <summary>Not sent yet.</summary>
    public const string Draft = "draft";

    /// <summary>The invoice was issued or the quote sent.</summary>
    public const string Issued = "issued";

    /// <summary>The invoice was paid.</summary>
    public const string Paid = "paid";

    /// <summary>The quote was accepted.</summary>
    public const string Accepted = "accepted";

    /// <summary>Gets the known statuses.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Issued, Paid, Accepted];
}
