// <copyright file="InventoryPeriodClosingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Book;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// An inventory period closing (the legacy "InventoryPeriodClosingResource").
/// </summary>
/// <param name="Id">The closing.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Warehouse">The warehouse summary, if loaded.</param>
/// <param name="Period">The period ("YYYY-MM").</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Status">The status: "closed" or "reopened".</param>
/// <param name="AccountingStandard">The accounting standard.</param>
/// <param name="Version">The version of the closing.</param>
/// <param name="ItemsCount">The number of valued items.</param>
/// <param name="TotalQuantity">The total quantity, with four decimals.</param>
/// <param name="TotalValuation">The total valuation, with two decimals.</param>
/// <param name="Ledger">The reconciliation with the general ledger.</param>
/// <param name="ClosedBy">The user that closed the period.</param>
/// <param name="ClosedAt">When the period was closed.</param>
/// <param name="ReopenedBy">The user that reopened the period.</param>
/// <param name="ReopenedAt">When the period was reopened.</param>
/// <param name="ReopenReason">The reason of the reopening.</param>
/// <param name="Lines">The valuation lines, when loaded.</param>
public sealed record InventoryPeriodClosingDto(
    Guid Id,
    Guid WarehouseId,
    InventoryPeriodWarehouseDto? Warehouse,
    string Period,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Status,
    string AccountingStandard,
    int Version,
    int ItemsCount,
    string TotalQuantity,
    string TotalValuation,
    InventoryPeriodLedgerDto Ledger,
    Guid? ClosedBy,
    DateTime? ClosedAt,
    Guid? ReopenedBy,
    DateTime? ReopenedAt,
    string? ReopenReason,
    IReadOnlyList<InventoryPeriodLineDto>? Lines)
{
    /// <summary>
    /// Builds the DTO of a closing.
    /// </summary>
    /// <param name="closing">The closing.</param>
    /// <param name="warehouse">The warehouse, if loaded.</param>
    /// <param name="lines">The lines with their items, or <see langword="null"/> when not loaded.</param>
    /// <returns>The DTO.</returns>
    public static InventoryPeriodClosingDto From(InventoryPeriodClosing closing, Warehouse? warehouse, IReadOnlyList<InventoryPeriodLineDto>? lines)
    {
        ArgumentNullException.ThrowIfNull(closing);
        return new InventoryPeriodClosingDto(
            closing.Id,
            closing.WarehouseId,
            warehouse is null ? null : new InventoryPeriodWarehouseDto(warehouse.Id, warehouse.Code, warehouse.Name),
            closing.Period,
            closing.PeriodStart,
            closing.PeriodEnd,
            closing.Status,
            closing.AccountingStandard,
            closing.Version,
            closing.ItemsCount,
            InventoryBookSerializer.Four(closing.TotalQuantity),
            InventoryBookSerializer.Two(closing.TotalValuation),
            new InventoryPeriodLedgerDto(
                closing.GlInventoryBalance is { } balance ? InventoryBookSerializer.Two(balance) : null,
                InventoryBookSerializer.Two(closing.GlAdjustment),
                closing.JournalEntryId),
            closing.ClosedBy,
            closing.ClosedAt,
            closing.ReopenedBy,
            closing.ReopenedAt,
            closing.ReopenReason,
            lines);
    }
}
