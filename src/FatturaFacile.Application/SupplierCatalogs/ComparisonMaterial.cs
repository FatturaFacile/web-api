// <copyright file="ComparisonMaterial.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A material with its identity and source.</summary>
/// <param name="Key">The key.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="MaxLeadTimeDays">The max lead time days.</param>
/// <param name="Description">The description.</param>
/// <param name="ItemId">The item id.</param>
/// <param name="EanGtin">The ean gtin.</param>
/// <param name="ManufacturerCode">The manufacturer code.</param>
/// <param name="ManufacturerName">The manufacturer name.</param>
/// <param name="Source">The source.</param>
public sealed record ComparisonMaterial(string Key, decimal Quantity, int? MaxLeadTimeDays, string? Description, Guid? ItemId, string? EanGtin, string? ManufacturerCode, string? ManufacturerName, string Source);
