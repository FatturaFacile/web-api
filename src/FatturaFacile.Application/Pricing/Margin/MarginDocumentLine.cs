// <copyright file="MarginDocumentLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Margin;

/// <summary>
/// A line of a <see cref="MarginDocument"/>.
/// </summary>
/// <param name="ProductId">The product, or <see langword="null"/> for a free-text line.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="DiscountPercentage">The line discount in percent.</param>
/// <param name="CostPrice">The cost recorded on the line, zero when none.</param>
public sealed record MarginDocumentLine(Guid? ProductId, decimal UnitPrice, decimal DiscountPercentage, decimal CostPrice);
