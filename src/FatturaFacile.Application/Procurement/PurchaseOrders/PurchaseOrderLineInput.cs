// <copyright file="PurchaseOrderLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// A line of a purchase order request. A line without a price takes the agreed price of its agreement line or the valid
/// price of its supplier catalogue entry.
/// </summary>
public sealed record PurchaseOrderLineInput
{
    /// <summary>
    /// Gets the line description (the agreement or catalogue description when empty).
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the ordered quantity.
    /// </summary>
    public decimal? QuantityOrdered { get; init; }

    /// <summary>
    /// Gets the unit price before the discounts.
    /// </summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string? Uom { get; init; }

    /// <summary>
    /// Gets the tax rate in percent.
    /// </summary>
    public decimal? TaxRate { get; init; }

    /// <summary>
    /// Gets the supplier catalogue entry.
    /// </summary>
    public Guid? SupplierCatalogId { get; init; }

    /// <summary>
    /// Gets the agreement line the line releases.
    /// </summary>
    public Guid? SupplierContractLineId { get; init; }

    /// <summary>
    /// Gets the base stock unit.
    /// </summary>
    public string? BaseUom { get; init; }

    /// <summary>
    /// Gets the factor that turns one order unit into base units.
    /// </summary>
    public decimal? UomConversionFactor { get; init; }

    /// <summary>
    /// Gets the cascading discounts in percent, or <see langword="null"/> to take the default of the supplier.
    /// </summary>
    public IReadOnlyList<decimal>? DiscountCascade { get; init; }

    /// <summary>
    /// Gets the weight of one unit.
    /// </summary>
    public decimal? UnitWeight { get; init; }

    /// <summary>
    /// Gets the day the line is expected to be delivered.
    /// </summary>
    public DateOnly? ExpectedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the cost center of the line (set when an order is created from requisition lines).
    /// </summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>
    /// Gets the project of the line (set when an order is created from requisition lines).
    /// </summary>
    public Guid? ProjectId { get; init; }

    /// <summary>
    /// Gets the item of the dropship sales order the line orders from the supplier, or <see langword="null"/>.
    /// </summary>
    public Guid? SalesOrderLineId { get; init; }
}
