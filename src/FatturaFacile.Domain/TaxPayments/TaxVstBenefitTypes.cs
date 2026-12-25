// <copyright file="TaxVstBenefitTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The kinds of benefit subject to the Verrechnungssteuer.</summary>
public static class TaxVstBenefitTypes
{
    /// <summary>A dividend.</summary>
    public const string Dividend = "dividend";

    /// <summary>Gets the accepted kinds.</summary>
    public static IReadOnlyList<string> All { get; } = [Dividend, "liquidation_surplus", "hidden_distribution", "interest", "other"];
}
