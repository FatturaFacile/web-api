// <copyright file="FiscalPreviewFund.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The fund option of the preview request.
/// </summary>
public sealed record FiscalPreviewFund
{
    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the percentage.</summary>
    public decimal? Percent { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? VatRate { get; init; }

    /// <summary>Gets the natura.</summary>
    public string? Nature { get; init; }

    /// <summary>Gets whether the fund is subject to withholding.</summary>
    public bool? WithholdingApplies { get; init; }
}
