// <copyright file="PriceVarianceRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// The gap between the ordered price and the list price of a catalogue entry in a period (Laravel
/// "ProcurementAnalyticsService::priceVariance").
/// </summary>
/// <param name="SupplierCatalogId">The catalogue entry.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Description">The name of the entry.</param>
/// <param name="Quantity">The ordered quantity, with four decimals.</param>
/// <param name="OrderedValue">The value at the ordered prices, with two decimals.</param>
/// <param name="ListValue">The value at the list prices, with two decimals.</param>
/// <param name="VarianceAmount">The ordered value less the list value.</param>
/// <param name="VariancePercent">The variance as a percentage of the list value.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record PriceVarianceRowDto(
    Guid SupplierCatalogId,
    Guid SupplierId,
    string? Description,
    string Quantity,
    string OrderedValue,
    string ListValue,
    string VarianceAmount,
    string VariancePercent);
