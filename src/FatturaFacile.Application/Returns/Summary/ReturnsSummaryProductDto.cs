// <copyright file="ReturnsSummaryProductDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Summary;

/// <summary>
/// The return rate of a product in the period.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="ReturnedQuantity">The quantity returned.</param>
/// <param name="SoldQuantity">The quantity invoiced in the period.</param>
/// <param name="ReturnRate">The returned share of the sold quantity, in percent; none when nothing was sold.</param>
public sealed record ReturnsSummaryProductDto(Guid ProductId, string? Sku, string? Name, decimal ReturnedQuantity, decimal SoldQuantity, decimal? ReturnRate);
