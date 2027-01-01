// <copyright file="RecalculatedProductDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The prices of a product before and after.</summary>
/// <param name="ProductId">The product id.</param>
/// <param name="OldCost">The old cost.</param>
/// <param name="NewCost">The new cost.</param>
/// <param name="OldSale">The old sale.</param>
/// <param name="NewSale">The new sale.</param>
public sealed record RecalculatedProductDto(Guid ProductId, decimal OldCost, decimal NewCost, decimal OldSale, decimal NewSale);
