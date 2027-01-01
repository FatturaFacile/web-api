// <copyright file="ComparisonLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A material and its offers.</summary>
/// <param name="Key">The key.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="MaxLeadTimeDays">The max lead time days.</param>
/// <param name="Source">The source.</param>
/// <param name="Offers">The offers.</param>
public sealed record ComparisonLineDto(string Key, string? Description, decimal Quantity, int? MaxLeadTimeDays, string Source, IReadOnlyList<ComparisonOffer> Offers);
