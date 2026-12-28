// <copyright file="ReceiptLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A receipt line; amounts are net, VAT is added on top.</summary>
/// <param name="Description">The text.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The net unit price.</param>
/// <param name="TaxRate">The VAT rate in percent.</param>
/// <param name="VatNature">The exemption nature of a zero-rated line.</param>
public sealed record ReceiptLine(string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate, string? VatNature = null)
{
    /// <summary>Gets the net amount.</summary>
    /// <returns>Two decimals.</returns>
    public decimal Net() => Round(Quantity * UnitPrice);

    /// <summary>Gets the VAT amount.</summary>
    /// <returns>Two decimals.</returns>
    public decimal Tax() => Round(Net() * TaxRate / 100m);

    /// <summary>Gets the gross amount.</summary>
    /// <returns>Two decimals.</returns>
    public decimal Gross() => Net() + Tax();

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
