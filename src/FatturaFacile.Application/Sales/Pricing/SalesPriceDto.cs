// <copyright file="SalesPriceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// The price a sales document line gets ("GET /api/v1/sales/pricing/price").
/// </summary>
/// <param name="ListPrice">The list price of the product before any discount (four decimals).</param>
/// <param name="PriceSource">Where the list price comes from: "price_list", or "none" when no list prices the product.</param>
/// <param name="PriceListId">The price list the price comes from.</param>
/// <param name="UnitPrice">The unit price after the fixed discounts (four decimals, never negative).</param>
/// <param name="DiscountPercentage">The cascaded percentage the line takes as discount (two decimals).</param>
/// <param name="FixedDiscountPerUnit">The fixed discount taken from every unit (four decimals).</param>
/// <param name="NetUnitPrice">The unit price after the percentage (four decimals).</param>
/// <param name="AppliedDiscounts">The policies that contributed, in the order they applied.</param>
public sealed record SalesPriceDto(
    decimal ListPrice,
    string PriceSource,
    Guid? PriceListId,
    decimal UnitPrice,
    decimal DiscountPercentage,
    decimal FixedDiscountPerUnit,
    decimal NetUnitPrice,
    IReadOnlyList<AppliedDiscountDto> AppliedDiscounts);
