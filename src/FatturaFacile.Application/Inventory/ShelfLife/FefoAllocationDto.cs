// <copyright file="FefoAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The result of a first-expired-first-out allocation.
/// </summary>
/// <param name="Mode">"simulate" or "execute".</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="SalesOrderId">The sales order that was allocated, if any.</param>
/// <param name="CustomerId">The customer whose agreement applied, if any.</param>
/// <param name="Items">The plan of every item.</param>
/// <param name="Warnings">The items the plan could not cover.</param>
/// <param name="PickListId">The pick list that was written, or the one that was planned again.</param>
public sealed record FefoAllocationDto(
    string Mode,
    Guid WarehouseId,
    Guid? SalesOrderId,
    Guid? CustomerId,
    IReadOnlyList<FefoItemPlanDto> Items,
    IReadOnlyList<FefoWarningDto> Warnings,
    Guid? PickListId);
