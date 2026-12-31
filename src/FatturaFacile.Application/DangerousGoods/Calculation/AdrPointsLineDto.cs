// <copyright file="AdrPointsLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods.Calculation;

/// <summary>The points of one line.</summary>
/// <param name="Key">The line key.</param>
/// <param name="Label">The label.</param>
/// <param name="Category">The transport category.</param>
/// <param name="NetQuantity">The net quantity.</param>
/// <param name="Points">The points; none for an exempted quantity.</param>
/// <param name="ExemptedQuantity">Whether the line is a limited or excepted quantity.</param>
public sealed record AdrPointsLineDto(string Key, string Label, int Category, decimal NetQuantity, decimal? Points, bool ExemptedQuantity);
