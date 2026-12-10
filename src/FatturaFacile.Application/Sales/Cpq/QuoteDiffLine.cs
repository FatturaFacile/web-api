// <copyright file="QuoteDiffLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A line added or removed between two quote revisions.
/// </summary>
/// <param name="Description">The description.</param>
/// <param name="ProductId">The product, when any.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="DiscountPercentage">The discount percentage.</param>
/// <param name="LineTotal">The line total.</param>
public sealed record QuoteDiffLine(string Description, Guid? ProductId, decimal Quantity, decimal UnitPrice, decimal DiscountPercentage, decimal LineTotal);
