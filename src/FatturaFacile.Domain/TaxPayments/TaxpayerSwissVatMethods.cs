// <copyright file="TaxpayerSwissVatMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The Swiss VAT methods of a taxpayer.</summary>
public static class TaxpayerSwissVatMethods
{
    /// <summary>Effective method, quarterly.</summary>
    public const string EffectiveQuarterly = "effective_quarterly";

    /// <summary>Net tax rate method, semi-annual.</summary>
    public const string SaldoNetTaxRateSemiAnnual = "saldo_net_tax_rate_semi_annual";

    /// <summary>Not subject to Swiss VAT.</summary>
    public const string NotApplicable = "not_applicable";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [EffectiveQuarterly, SaldoNetTaxRateSemiAnnual, NotApplicable];
}
