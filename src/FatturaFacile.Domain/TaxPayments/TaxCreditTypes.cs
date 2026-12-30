// <copyright file="TaxCreditTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The kinds of tax credit.</summary>
public static class TaxCreditTypes
{
    /// <summary>Annual VAT.</summary>
    public const string VatAnnual = "vat_annual";

    /// <summary>Quarterly VAT.</summary>
    public const string VatQuarterly = "vat_quarterly";

    /// <summary>Income tax advance.</summary>
    public const string IncomeAdvance = "income_advance";

    /// <summary>Research and development.</summary>
    public const string ResearchDevelopment = "research_development";

    /// <summary>Tax bonus.</summary>
    public const string TaxBonus = "tax_bonus";

    /// <summary>Other.</summary>
    public const string Other = "other";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [VatAnnual, VatQuarterly, IncomeAdvance, ResearchDevelopment, TaxBonus, Other];
}
