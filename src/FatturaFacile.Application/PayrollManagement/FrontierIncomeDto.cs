// <copyright file="FrontierIncomeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The income of an Art. 165 statement in Swiss francs and in euro.</summary>
public sealed record FrontierIncomeDto
{
    /// <summary>Gets the gross income in CHF.</summary>
    public string GrossChf { get; init; } = "0.00";

    /// <summary>Gets the gross income in EUR.</summary>
    public string GrossEur { get; init; } = "0.00";

    /// <summary>Gets the deductible social contributions in CHF.</summary>
    public string SocialChf { get; init; } = "0.00";

    /// <summary>Gets the deductible social contributions in EUR.</summary>
    public string SocialEur { get; init; } = "0.00";
}
