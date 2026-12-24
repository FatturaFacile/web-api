// <copyright file="TaxSwissAuthorityLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The Swiss tax authority levels.</summary>
public static class TaxSwissAuthorityLevels
{
    /// <summary>Federal Direct Tax.</summary>
    public const string FederalDirectTax = "federal_direct_tax_ifd";

    /// <summary>Cantonal and municipal tax.</summary>
    public const string CantonalAndMunicipalTax = "cantonal_and_municipal_tax";

    /// <summary>ESTV VAT.</summary>
    public const string EstvMwSt = "estv_mwst";

    /// <summary>Verrechnungssteuer 35%.</summary>
    public const string WithholdingTax = "withholding_tax_verrechnungssteuer_35";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [FederalDirectTax, CantonalAndMunicipalTax, EstvMwSt, WithholdingTax];

    /// <summary>Determines whether the tax is estimated from the profit.</summary>
    /// <param name="level">The level.</param>
    /// <returns><see langword="true"/> for the profit taxes.</returns>
    public static bool IsProfitBased(string level) =>
        string.Equals(level, FederalDirectTax, StringComparison.Ordinal) || string.Equals(level, CantonalAndMunicipalTax, StringComparison.Ordinal);
}
