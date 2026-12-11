// <copyright file="RmaResolutionTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// How a return authorisation is settled (Laravel "Rma::ResolutionTypes").
/// </summary>
public static class RmaResolutionTypes
{
    /// <summary>The customer is refunded.</summary>
    public const string Refund = "refund";

    /// <summary>The customer is credited with a credit note.</summary>
    public const string CreditNote = "credit_note";

    /// <summary>The customer gets a replacement.</summary>
    public const string Replacement = "replacement";

    /// <summary>The goods are repaired.</summary>
    public const string Repair = "repair";

    /// <summary>Gets every resolution type.</summary>
    public static IReadOnlyList<string> All { get; } = [Refund, CreditNote, Replacement, Repair];
}
