// <copyright file="FxSafeHarbourDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The directions of an intercompany financing seen from the Swiss company.</summary>
public static class FxSafeHarbourDirections
{
    /// <summary>The Swiss company borrows from a related party: the maximum rate applies.</summary>
    public const string LoanFromRelated = "loan_from_related";

    /// <summary>The Swiss company lends to a related party: the minimum rate applies.</summary>
    public const string AdvanceToRelated = "advance_to_related";

    /// <summary>Gets every direction.</summary>
    public static IReadOnlyList<string> All { get; } = [LoanFromRelated, AdvanceToRelated];
}
