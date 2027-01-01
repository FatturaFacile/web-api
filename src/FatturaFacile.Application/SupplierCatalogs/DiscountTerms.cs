// <copyright file="DiscountTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The discounts that apply to an article.</summary>
/// <param name="Discount1">The discount1.</param>
/// <param name="Discount2">The discount2.</param>
/// <param name="Discount3">The discount3.</param>
/// <param name="NetOverridePrice">The net override price.</param>
/// <param name="MultiplierOverride">The multiplier override.</param>
public sealed record DiscountTerms(decimal Discount1, decimal Discount2, decimal Discount3, decimal? NetOverridePrice, int? MultiplierOverride);
