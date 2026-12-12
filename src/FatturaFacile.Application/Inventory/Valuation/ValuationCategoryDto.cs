// <copyright file="ValuationCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The valuation settings of an item category.
/// </summary>
/// <param name="Id">The category.</param>
/// <param name="Code">The code of the category.</param>
/// <param name="Name">The name of the category.</param>
/// <param name="ValuationMethod">The valuation method.</param>
/// <param name="InventoryAccountId">The inventory ledger account.</param>
/// <param name="CogsAccountId">The cost of goods sold ledger account.</param>
/// <param name="PpvAccountId">The purchase price variance ledger account.</param>
/// <param name="LandedCostClearingAccountId">The landed cost clearing ledger account.</param>
/// <param name="UpdatedAt">When the category was last changed.</param>
public sealed record ValuationCategoryDto(
    Guid Id,
    string Code,
    string Name,
    string ValuationMethod,
    Guid? InventoryAccountId,
    Guid? CogsAccountId,
    Guid? PpvAccountId,
    Guid? LandedCostClearingAccountId,
    DateTime? UpdatedAt);
