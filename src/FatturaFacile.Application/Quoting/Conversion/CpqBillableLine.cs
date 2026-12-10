// <copyright file="CpqBillableLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// A line of the accepted selection of a quote, ready to be billed.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The net unit price after every discount, with four decimals.</param>
/// <param name="TaxRate">The VAT rate in percent.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="Net">The net amount of the line.</param>
public sealed record CpqBillableLine(Guid? ProductId, string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate, string? Uom, decimal Net);
