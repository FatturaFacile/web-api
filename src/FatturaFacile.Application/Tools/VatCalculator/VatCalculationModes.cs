// <copyright file="VatCalculationModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>The amount the rows of a VAT calculation hold.</summary>
public static class VatCalculationModes
{
    /// <summary>The amounts are net: VAT is added.</summary>
    public const string Net = "net";

    /// <summary>The amounts include VAT: it is extracted.</summary>
    public const string Gross = "gross";
}
