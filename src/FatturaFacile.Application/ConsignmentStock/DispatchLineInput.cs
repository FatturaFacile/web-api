// <copyright file="DispatchLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// A line of a dispatch or a restock.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record DispatchLineInput(Guid? ProductId, decimal? Quantity)
{
    /// <summary>Gets the batch or serial number.</summary>
    public string? BatchOrSerialNumber { get; init; }

    /// <summary>Gets the agreed price; the product price when omitted.</summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>Gets the tax rate; the product rate when omitted.</summary>
    public decimal? TaxRate { get; init; }
}
