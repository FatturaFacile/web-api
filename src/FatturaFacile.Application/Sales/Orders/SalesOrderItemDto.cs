// <copyright file="SalesOrderItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// A sales order line as exposed by the API: the stored attributes with decimals as fixed-scale strings.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="SalesOrderId">The owning order.</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The ordered quantity, serialized with four decimals.</param>
/// <param name="UnitPrice">The unit price, serialized with four decimals.</param>
/// <param name="TaxRate">The VAT rate percentage, serialized with two decimals.</param>
/// <param name="DiscountPercentage">The discount percentage, serialized with two decimals.</param>
/// <param name="LineTotal">The taxable total of the line, serialized with two decimals.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="QuantityDelivered">The delivered quantity, serialized with four decimals.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="QuantityReserved">The reserved quantity, serialized with four decimals.</param>
/// <param name="QuantityInvoiced">The invoiced quantity, serialized with four decimals.</param>
/// <param name="TaxCodeId">The tax code.</param>
/// <param name="CostPrice">The cost price of the unit, serialized with four decimals.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="Notes">The notes.</param>
/// <param name="DeletedAt">The deletion time, always empty for a visible row.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
public sealed record SalesOrderItemDto(
    Guid Id,
    Guid SalesOrderId,
    Guid? ProductId,
    string Description,
    [property: FixedScaleDecimal(4)] decimal Quantity,
    [property: FixedScaleDecimal(4)] decimal UnitPrice,
    [property: FixedScaleDecimal(2)] decimal TaxRate,
    [property: FixedScaleDecimal(2)] decimal DiscountPercentage,
    [property: FixedScaleDecimal(2)] decimal LineTotal,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    [property: FixedScaleDecimal(4)] decimal QuantityDelivered,
    Guid? TenantId,
    [property: FixedScaleDecimal(4)] decimal QuantityReserved,
    [property: FixedScaleDecimal(4)] decimal QuantityInvoiced,
    Guid? TaxCodeId,
    [property: FixedScaleDecimal(4)] decimal CostPrice,
    string Uom,
    string? Notes,
    DateTime? DeletedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy)
{
    /// <summary>
    /// Gets the line of the blanket agreement a call-off line consumes.
    /// </summary>
    public Guid? BlanketAgreementLineId { get; init; }
}
