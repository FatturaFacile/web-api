// <copyright file="VatCalculatorInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>The content of a VAT calculation.</summary>
public sealed class VatCalculatorInput
{
    /// <summary>Gets the country code.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the mode, see <see cref="VatCalculationModes"/>.</summary>
    public string? Mode { get; init; }

    /// <summary>Gets a value indicating whether the total is rounded to 0.05 (Switzerland only).</summary>
    public bool CashRounding { get; init; }

    /// <summary>Gets the amounts.</summary>
    public IReadOnlyList<VatRowInput>? Rows { get; init; }
}
