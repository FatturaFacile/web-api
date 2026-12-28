// <copyright file="MarginResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.PriceMargin;

/// <summary>The result of a margin calculation.</summary>
/// <param name="Currency">The currency of the country.</param>
/// <param name="List">The figures of the list price.</param>
/// <param name="Discounted">The figures after the discount; <see langword="null"/> without a discount.</param>
/// <param name="MaximumDiscountPercent">The largest discount that does not sell below cost; <see langword="null"/> without a profit.</param>
public sealed record MarginResultDto(string Currency, MarginBlockDto List, MarginBlockDto? Discounted, decimal? MaximumDiscountPercent);
