// <copyright file="VatPeriodicities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The VAT settlement periodicities, the VAT regimes and the Swiss VAT bases a tenant can choose.
/// </summary>
public static class VatPeriodicities
{
    /// <summary>
    /// A settlement every month.
    /// </summary>
    public const string Monthly = "monthly";

    /// <summary>
    /// A settlement every quarter.
    /// </summary>
    public const string Quarterly = "quarterly";

    /// <summary>
    /// A settlement every half year.
    /// </summary>
    public const string Semiannual = "semiannual";

    /// <summary>
    /// The effective (standard) regime.
    /// </summary>
    public const string RegimeEffective = "effective";

    /// <summary>
    /// The net tax rate regime (Swiss "Saldosteuersatz").
    /// </summary>
    public const string RegimeNetTaxRate = "net_tax_rate";

    /// <summary>
    /// The flat tax rate regime (Swiss "Pauschalsteuersatz").
    /// </summary>
    public const string RegimeFlatTaxRate = "flat_tax_rate";

    /// <summary>
    /// The Swiss VAT on agreed fees.
    /// </summary>
    public const string BasisAgreed = "agreed";

    /// <summary>
    /// The Swiss VAT on received fees.
    /// </summary>
    public const string BasisReceived = "received";

    /// <summary>
    /// Gets the periodicities.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Quarterly, Semiannual];

    /// <summary>
    /// Gets the regimes.
    /// </summary>
    public static IReadOnlyList<string> Regimes { get; } = [RegimeEffective, RegimeNetTaxRate, RegimeFlatTaxRate];

    /// <summary>
    /// Gets the Swiss VAT bases.
    /// </summary>
    public static IReadOnlyList<string> Bases { get; } = [BasisAgreed, BasisReceived];
}
