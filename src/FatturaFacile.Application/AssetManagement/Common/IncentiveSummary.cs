// <copyright file="IncentiveSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>The Italian incentive of an asset: the tax credit or the extra deduction base, with the tax credit split per year.</summary>
public sealed record IncentiveSummary
{
    /// <summary>Gets the regime.</summary>
    public string Regime { get; init; } = "none";

    /// <summary>Gets the mode: tax_credit, extra_deduction or none.</summary>
    public string Mode { get; init; } = "none";

    /// <summary>Gets a value indicating whether the asset is eligible.</summary>
    public bool Eligible { get; init; }

    /// <summary>Gets the date the asset was interconnected.</summary>
    public DateOnly? InterconnectionDate { get; init; }

    /// <summary>Gets the rate in percent (four decimals).</summary>
    public string RatePercent { get; init; } = "0.0000";

    /// <summary>Gets the years the benefit is spread over.</summary>
    public int InstallmentYears { get; init; }

    /// <summary>Gets the total tax credit.</summary>
    public string TaxCreditTotal { get; init; } = "0.00";

    /// <summary>Gets the base of the extra deduction.</summary>
    public string ExtraDeductionBase { get; init; } = "0.00";

    /// <summary>Gets the tax credit of each year, keyed by the year.</summary>
    public IReadOnlyDictionary<string, string> AnnualInstallments { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
