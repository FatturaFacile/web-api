// <copyright file="FrontierBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The cross-border breakdown of a payslip: Swiss gross, social deductions, theoretical 100 % withholding tax against the one withheld, net pay and the euro conversion.</summary>
public sealed record FrontierBreakdownDto
{
    /// <summary>Gets the payslip.</summary>
    public Guid PayslipId { get; init; }

    /// <summary>Gets the period as "yyyy-MM".</summary>
    public string Period { get; init; } = string.Empty;

    /// <summary>Gets the regime.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets the share of the tax Switzerland keeps, in percent.</summary>
    public string SwissSharePercent { get; init; } = "100";

    /// <summary>Gets the gross salary in CHF.</summary>
    public string GrossChf { get; init; } = "0.00";

    /// <summary>Gets the social contributions.</summary>
    public FrontierSocialDto Social { get; init; } = new();

    /// <summary>Gets the theoretical withholding tax at 100 % in CHF.</summary>
    [JsonPropertyName("theoretical_tax_100_chf")]
    public string TheoreticalTax100Chf { get; init; } = "0.00";

    /// <summary>Gets the withholding tax really withheld in CHF.</summary>
    public string WithheldTaxChf { get; init; } = "0.00";

    /// <summary>Gets the withholding tax the regime expects in CHF.</summary>
    public string ExpectedWithheldTaxChf { get; init; } = "0.00";

    /// <summary>Gets the net salary in CHF.</summary>
    public string NetChf { get; init; } = "0.00";

    /// <summary>Gets the CHF/EUR rate, when there is one.</summary>
    public string? ExchangeRate { get; init; }

    /// <summary>Gets the gross salary in EUR.</summary>
    public string? GrossEur { get; init; }

    /// <summary>Gets the social contributions in EUR.</summary>
    public string? SocialTotalEur { get; init; }

    /// <summary>Gets the withheld tax in EUR.</summary>
    public string? WithheldTaxEur { get; init; }

    /// <summary>Gets the net salary in EUR.</summary>
    public string? NetEur { get; init; }

    /// <summary>Gets the warnings as codes the UI translates.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];
}
