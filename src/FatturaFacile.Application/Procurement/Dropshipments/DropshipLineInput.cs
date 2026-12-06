// <copyright file="DropshipLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// A line of a dropshipment request: the sales order item to order from the supplier and the optional pricing of the line.
/// </summary>
public sealed record DropshipLineInput
{
    /// <summary>
    /// Gets the sales order item.
    /// </summary>
    public Guid? SalesOrderItemId { get; init; }

    /// <summary>
    /// Gets the catalogue entry of the supplier that prices the line.
    /// </summary>
    public Guid? SupplierCatalogId { get; init; }

    /// <summary>
    /// Gets the gross unit price.
    /// </summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string? Uom { get; init; }

    /// <summary>
    /// Gets the base unit of measure.
    /// </summary>
    public string? BaseUom { get; init; }

    /// <summary>
    /// Gets the conversion factor to the base unit.
    /// </summary>
    public decimal? UomConversionFactor { get; init; }

    /// <summary>
    /// Gets the discount cascade in percent.
    /// </summary>
    public IReadOnlyList<decimal>? DiscountCascade { get; init; }
}
