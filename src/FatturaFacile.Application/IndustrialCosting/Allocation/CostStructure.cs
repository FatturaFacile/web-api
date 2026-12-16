// <copyright file="CostStructure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>The cost tiers of a product or inventory item.</summary>
/// <param name="InventoryCost">The value the inventory may carry.</param>
/// <param name="CapitalizedOverhead">The overhead inside the inventory value.</param>
/// <param name="ExcludedSubActivity">The idle capacity cost left out.</param>
/// <param name="ExcludedAdminCommercial">The administrative and commercial cost left out of the inventory.</param>
/// <param name="FullCost">The full cost.</param>
public sealed record CostStructure(decimal InventoryCost, decimal CapitalizedOverhead, decimal ExcludedSubActivity, decimal ExcludedAdminCommercial, decimal FullCost);
