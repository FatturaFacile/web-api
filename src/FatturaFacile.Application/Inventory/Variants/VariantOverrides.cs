// <copyright file="VariantOverrides.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Values of a manually created variant that replace the ones derived from the parent.
/// </summary>
/// <param name="Sku">The SKU, derived from the attributes when <see langword="null"/>.</param>
/// <param name="Price">The sale price, the price of the parent when <see langword="null"/>.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="IsActive">Whether the variant is active; active when <see langword="null"/>.</param>
/// <param name="MinStock">The minimum stock, the minimum of the parent when <see langword="null"/>.</param>
public sealed record VariantOverrides(string? Sku = null, decimal? Price = null, string? Barcode = null, bool? IsActive = null, decimal? MinStock = null);
