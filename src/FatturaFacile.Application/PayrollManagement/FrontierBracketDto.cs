// <copyright file="FrontierBracketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The IRPEF due on one bracket of the scale.</summary>
public sealed record FrontierBracketDto
{
    /// <summary>Gets the lower limit in euro.</summary>
    public string From { get; init; } = "0.00";

    /// <summary>Gets the upper limit in euro, or <see langword="null"/> for the last bracket.</summary>
    public string? To { get; init; }

    /// <summary>Gets the rate in percent.</summary>
    public string RatePercent { get; init; } = "0";

    /// <summary>Gets the tax of the bracket in euro.</summary>
    public string AmountEur { get; init; } = "0.00";
}
