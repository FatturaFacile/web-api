// <copyright file="ConsortiumRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The consortium run dto.</summary>
/// <param name="Id">The id.</param>
/// <param name="ConsortiumId">The consortium id.</param>
/// <param name="RunDate">The run date.</param>
/// <param name="Status">The status.</param>
/// <param name="AllocationMethod">The allocation method.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ItemsCount">The items count.</param>
/// <param name="MembersCount">The members count.</param>
/// <param name="TotalQuantity">The total quantity.</param>
/// <param name="BaseAmount">The base amount.</param>
/// <param name="TotalAmount">The total amount.</param>
/// <param name="SavingsAmount">The savings amount.</param>
/// <param name="PurchaseRequisitionId">The purchase requisition id.</param>
/// <param name="PurchaseRequisitionNumber">The purchase requisition number.</param>
/// <param name="ApprovedAt">The approved at.</param>
/// <param name="OrderedAt">The ordered at.</param>
/// <param name="CreatedAt">The created at.</param>
/// <param name="Lines">The lines.</param>
public sealed record ConsortiumRunDto(
    Guid Id,
    Guid ConsortiumId,
    DateOnly RunDate,
    string Status,
    string AllocationMethod,
    string Currency,
    int ItemsCount,
    int MembersCount,
    decimal TotalQuantity,
    decimal BaseAmount,
    decimal TotalAmount,
    decimal SavingsAmount,
    Guid? PurchaseRequisitionId,
    string? PurchaseRequisitionNumber,
    DateTime? ApprovedAt,
    DateTime? OrderedAt,
    DateTime CreatedAt,
    IReadOnlyList<RunLineDto>? Lines);
