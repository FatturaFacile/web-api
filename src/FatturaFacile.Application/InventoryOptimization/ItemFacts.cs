// <copyright file="ItemFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The item facts.</summary>
/// <param name="Id">The id.</param>
/// <param name="Sku">The sku.</param>
/// <param name="Name">The name.</param>
/// <param name="CategoryId">The category id.</param>
/// <param name="ProductId">The product id.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="SalePrice">The sale price.</param>
/// <param name="PackMultiple">The pack multiple.</param>
public sealed record ItemFacts(Guid Id, string Sku, string Name, Guid CategoryId, Guid? ProductId, double UnitCost, double SalePrice, double PackMultiple);
