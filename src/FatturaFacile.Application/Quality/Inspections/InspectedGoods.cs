// <copyright file="InspectedGoods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>A quantity of one product a source moved.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="LotCode">The lot number.</param>
public sealed record InspectedGoods(Guid ProductId, decimal Quantity, string? LotCode = null);
