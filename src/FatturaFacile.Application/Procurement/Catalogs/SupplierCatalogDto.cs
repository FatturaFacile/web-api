// <copyright file="SupplierCatalogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// A catalogue entry with its prices as the API returns it (Laravel "SupplierCatalogResource").
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierPartNumber">The part number of the supplier.</param>
/// <param name="InternalSku">The internal SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="LeadTimeDays">The lead time in days.</param>
/// <param name="MinimumOrderQuantity">The minimum order quantity, with four decimals.</param>
/// <param name="IsActive">Whether the entry can be ordered.</param>
/// <param name="Prices">The prices of the entry.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record SupplierCatalogDto(
    Guid Id,
    Guid SupplierId,
    string SupplierPartNumber,
    string? InternalSku,
    string Name,
    string? Description,
    string Uom,
    int LeadTimeDays,
    string MinimumOrderQuantity,
    bool IsActive,
    IReadOnlyList<SupplierPriceDto> Prices);
