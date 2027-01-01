// <copyright file="VendorRatingKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>One KPI of a rating.</summary>
/// <param name="Key">delivery, quality, price or compliance.</param>
/// <param name="Value">0 to 100; empty without data.</param>
/// <param name="Weight">The weight of the profile.</param>
/// <param name="EffectiveWeight">The weight after leaving out the KPIs without data.</param>
/// <param name="DataAvailable">Whether there was data.</param>
/// <param name="Sample">The observations behind the value.</param>
public sealed record VendorRatingKpiDto(string Key, string? Value, string Weight, string? EffectiveWeight, bool DataAvailable, IReadOnlyDictionary<string, string?> Sample);
