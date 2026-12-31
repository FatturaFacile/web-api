// <copyright file="AdrCategoryRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods.Calculation;

/// <summary>The totals of one transport category.</summary>
/// <param name="Category">The category.</param>
/// <param name="Multiplier">The multiplier; none for category 0.</param>
/// <param name="NetQuantity">The net quantity.</param>
/// <param name="Points">The points.</param>
/// <param name="Lines">The number of lines.</param>
public sealed record AdrCategoryRowDto(int Category, int? Multiplier, decimal NetQuantity, decimal Points, int Lines);
