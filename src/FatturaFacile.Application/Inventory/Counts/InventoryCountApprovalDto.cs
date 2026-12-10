// <copyright file="InventoryCountApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// One approval level of the differences of a count (the legacy "InventoryCountApprovalResource").
/// </summary>
/// <param name="Id">The approval.</param>
/// <param name="Level">The level (1 or 2).</param>
/// <param name="RequiredRole">The role that decides the level.</param>
/// <param name="Status">The status: "pending", "approved", "rejected" or "cancelled".</param>
/// <param name="DecidedBy">Who decided the level.</param>
/// <param name="DecidedAt">When the level was decided.</param>
/// <param name="Notes">The notes, or the reason of a rejection.</param>
public sealed record InventoryCountApprovalDto(Guid Id, int Level, string RequiredRole, string Status, Guid? DecidedBy, DateTime? DecidedAt, string? Notes)
{
    /// <summary>
    /// Maps an approval.
    /// </summary>
    /// <param name="approval">The approval.</param>
    /// <returns>The DTO.</returns>
    public static InventoryCountApprovalDto From(InventoryCountApproval approval)
    {
        ArgumentNullException.ThrowIfNull(approval);
        return new InventoryCountApprovalDto(approval.Id, approval.Level, approval.RequiredRole, approval.Status, approval.DecidedBy, approval.DecidedAt, approval.Notes);
    }
}
