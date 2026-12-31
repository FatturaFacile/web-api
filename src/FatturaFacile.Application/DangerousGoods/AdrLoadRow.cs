// <copyright file="AdrLoadRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>A product and quantity to classify.</summary>
/// <param name="Key">The line key.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Unit">The unit of measure.</param>
/// <param name="Description">The description.</param>
public sealed record AdrLoadRow(string? Key, Guid ProductId, decimal Quantity, string? Unit, string? Description);
