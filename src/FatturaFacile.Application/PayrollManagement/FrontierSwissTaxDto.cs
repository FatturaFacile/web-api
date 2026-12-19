// <copyright file="FrontierSwissTaxDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The Swiss withholding tax of an Art. 165 statement.</summary>
public sealed record FrontierSwissTaxDto
{
    /// <summary>Gets the theoretical tax at 100 % in CHF.</summary>
    [JsonPropertyName("theoretical_100_chf")]
    public string Theoretical100Chf { get; init; } = "0.00";

    /// <summary>Gets the share of the tax Switzerland keeps, in percent.</summary>
    public string SharePercent { get; init; } = "0";

    /// <summary>Gets the tax paid in CHF.</summary>
    public string PaidChf { get; init; } = "0.00";

    /// <summary>Gets the tax paid in EUR.</summary>
    public string PaidEur { get; init; } = "0.00";
}
