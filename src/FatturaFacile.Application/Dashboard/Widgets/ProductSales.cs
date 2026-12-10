// <copyright file="ProductSales.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// The quantity and the revenue sold of one product in a period.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Name">The description of the first line sold.</param>
/// <param name="Quantity">The quantity sold, credit notes subtracted.</param>
/// <param name="Revenue">The revenue, credit notes subtracted.</param>
public sealed record ProductSales(Guid ProductId, string? Name, decimal Quantity, decimal Revenue);
