// <copyright file="CommercialDocumentLineDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A line still to be stored.</summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price without VAT.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="VatNature">The VAT nature.</param>
/// <param name="NetAmount">The net amount.</param>
/// <param name="TaxAmount">The VAT amount.</param>
public sealed record CommercialDocumentLineDraft(string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate, string? VatNature, decimal NetAmount, decimal TaxAmount)
{
    /// <summary>Gets the sale line a void or return line corrects.</summary>
    public Guid? SourceLineId { get; init; }

    /// <summary>Prices a line, rounding each amount to the cent away from zero.</summary>
    /// <param name="description">The description.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="unitPrice">The unit price without VAT.</param>
    /// <param name="taxRate">The VAT rate.</param>
    /// <param name="vatNature">The VAT nature.</param>
    /// <returns>The line.</returns>
    public static CommercialDocumentLineDraft Price(string description, decimal quantity, decimal unitPrice, decimal taxRate, string? vatNature)
    {
        var net = Math.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);
        var tax = Math.Round(net * taxRate / 100m, 2, MidpointRounding.AwayFromZero);
        return new CommercialDocumentLineDraft(description, quantity, unitPrice, taxRate, vatNature, net, tax);
    }

    /// <summary>The line of a till sale, keeping the amounts the customer paid.</summary>
    /// <param name="line">The sale line.</param>
    /// <returns>The line.</returns>
    public static CommercialDocumentLineDraft From(PosOrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var unit = line.Quantity == 0m ? line.UnitPriceNet : Math.Round(line.NetAmount / line.Quantity, 4, MidpointRounding.AwayFromZero);
        return new CommercialDocumentLineDraft(line.Description, line.Quantity, unit, line.VatRate, VatNature: null, line.NetAmount, line.VatAmount);
    }
}
