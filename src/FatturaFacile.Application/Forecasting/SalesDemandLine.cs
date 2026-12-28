// <copyright file="SalesDemandLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>A quantity ordered of a product from a warehouse.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Date">The order date.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record SalesDemandLine(Guid ProductId, Guid WarehouseId, DateOnly Date, decimal Quantity);
