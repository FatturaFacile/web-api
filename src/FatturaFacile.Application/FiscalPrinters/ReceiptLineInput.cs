// <copyright file="ReceiptLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A line sent by the till.</summary>
public sealed record ReceiptLineInput
{
    /// <summary>Gets the text.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the net unit price.</summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? TaxRate { get; init; }

    /// <summary>Gets the exemption nature.</summary>
    public string? VatNature { get; init; }

    /// <summary>The validated line.</summary>
    /// <returns>The line.</returns>
    public ReceiptLine ToLine() => new(Description ?? string.Empty, Quantity ?? 0m, UnitPrice ?? 0m, TaxRate ?? 0m, string.IsNullOrEmpty(VatNature) ? null : VatNature.ToUpperInvariant());
}
