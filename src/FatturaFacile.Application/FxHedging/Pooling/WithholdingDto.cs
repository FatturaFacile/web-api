// <copyright file="WithholdingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The withholding tax on the interest of a note.</summary>
public sealed record WithholdingDto
{
    /// <summary>Gets the rate, in percent.</summary>
    public decimal RatePercent { get; init; }

    /// <summary>Gets the tax.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the code of the rule that applied.</summary>
    public string BasisCode { get; init; } = string.Empty;
}
