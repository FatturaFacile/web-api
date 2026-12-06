// <copyright file="PurchaseOrderLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// A line of a purchase order as the "lines" of the order resource show it. Quantities, prices and rates are decimal
/// strings.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="LineNumber">The position of the line, starting at one.</param>
/// <param name="Description">The description.</param>
/// <param name="SupplierCatalogId">The supplier catalogue entry.</param>
/// <param name="SupplierContractLineId">The agreement line the line releases.</param>
/// <param name="QuantityOrdered">The ordered quantity (four decimals).</param>
/// <param name="QuantityReceived">The received quantity (four decimals).</param>
/// <param name="QuantityReturned">The returned quantity (four decimals).</param>
/// <param name="QuantityInvoiced">The invoiced quantity (four decimals).</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="BaseUom">The base stock unit.</param>
/// <param name="UomConversionFactor">The conversion factor to base units (six decimals).</param>
/// <param name="QuantityBaseOrdered">The ordered quantity in base units (four decimals).</param>
/// <param name="QuantityBaseReceived">The received quantity in base units (four decimals).</param>
/// <param name="QuantityConfirmed">The quantity the supplier confirmed (four decimals).</param>
/// <param name="DiscountCascade">The cascading discounts in percent (four decimals each).</param>
/// <param name="DiscountPercentEffective">The single percentage equal to the cascade (four decimals).</param>
/// <param name="ConfirmedDeliveryDate">The delivery day the supplier confirmed.</param>
/// <param name="PromisedDeliveryDate">The delivery day the supplier promised.</param>
/// <param name="SalesOrderLineId">The sales order line of a dropshipment.</param>
/// <param name="UnitPrice">The unit price after the discounts (four decimals).</param>
/// <param name="ListUnitPrice">The unit price before the discounts (four decimals).</param>
/// <param name="TaxRate">The tax rate in percent (two decimals).</param>
/// <param name="LineNetAmount">The net amount (two decimals).</param>
/// <param name="LineTaxAmount">The tax amount (two decimals).</param>
/// <param name="LineTotalAmount">The total amount (two decimals).</param>
/// <param name="IsClosed">Whether nothing more is expected on the line.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response resource.")]
public sealed record PurchaseOrderLineDto(
    Guid Id,
    int LineNumber,
    string Description,
    Guid? SupplierCatalogId,
    Guid? SupplierContractLineId,
    string QuantityOrdered,
    string QuantityReceived,
    string QuantityReturned,
    string QuantityInvoiced,
    string Uom,
    string? BaseUom,
    string UomConversionFactor,
    string QuantityBaseOrdered,
    string QuantityBaseReceived,
    string? QuantityConfirmed,
    IReadOnlyList<string>? DiscountCascade,
    string DiscountPercentEffective,
    DateOnly? ConfirmedDeliveryDate,
    DateOnly? PromisedDeliveryDate,
    Guid? SalesOrderLineId,
    string UnitPrice,
    string? ListUnitPrice,
    string TaxRate,
    string LineNetAmount,
    string LineTaxAmount,
    string LineTotalAmount,
    bool IsClosed);
