// <copyright file="FiscalPreviewWithholding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The withholding option of the preview request.
/// </summary>
public sealed record FiscalPreviewWithholding
{
    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the rate.</summary>
    public decimal? Rate { get; init; }

    /// <summary>Gets the taxable percentage.</summary>
    public decimal? TaxablePercent { get; init; }

    /// <summary>Gets whether the base includes the fund.</summary>
    public bool? IncludesFund { get; init; }
}
