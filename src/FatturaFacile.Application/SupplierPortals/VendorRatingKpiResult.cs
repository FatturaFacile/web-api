// <copyright file="VendorRatingKpiResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The value of one KPI before weighting.</summary>
/// <param name="Key">The KPI.</param>
/// <param name="Value">0 to 100; empty without data.</param>
/// <param name="Sample">The observations.</param>
public sealed record VendorRatingKpiResult(string Key, decimal? Value, IReadOnlyDictionary<string, string?> Sample);
