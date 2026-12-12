// <copyright file="RebateSettlementLineTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The kinds of row of the analytical breakdown of a settlement proposal.
/// </summary>
public static class RebateSettlementLineTypes
{
    /// <summary>A supplier invoice with its share of the volume rebate.</summary>
    public const string Invoice = "invoice";

    /// <summary>A supplier credit note with its (negative) share of the volume rebate.</summary>
    public const string CreditNote = "credit_note";

    /// <summary>A marketing, co-marketing or listing contribution.</summary>
    public const string Contribution = "contribution";

    /// <summary>The fixed bonus of the agreement.</summary>
    public const string Bonus = "bonus";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Invoice, CreditNote, Contribution, Bonus];
}
