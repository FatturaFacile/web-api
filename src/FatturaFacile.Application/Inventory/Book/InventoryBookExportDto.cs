// <copyright file="InventoryBookExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// A stored export of the inventory book (the legacy "InventoryBookExportResource"); the payload is not part of it.
/// </summary>
/// <param name="Id">The export.</param>
/// <param name="Year">The fiscal year.</param>
/// <param name="AsOf">The valuation date ("yyyy-MM-dd").</param>
/// <param name="CompanyId">The company.</param>
/// <param name="WarehouseId">The warehouse the book is limited to.</param>
/// <param name="Status">The status.</param>
/// <param name="RowsCount">The number of rows.</param>
/// <param name="Totals">The total quantity and value.</param>
/// <param name="Reconciliation">The ledger balance and the difference.</param>
/// <param name="MethodBreakdown">The rows, quantity and value per valuation method.</param>
/// <param name="Checksum">The SHA-256 of the payload.</param>
/// <param name="GeneratedBy">The user that generated the export.</param>
/// <param name="GeneratedAt">When the export was generated.</param>
public sealed record InventoryBookExportDto(
    Guid Id,
    int Year,
    string AsOf,
    Guid? CompanyId,
    Guid? WarehouseId,
    string Status,
    int RowsCount,
    InventoryBookTotalsDto Totals,
    InventoryBookReconciliationDto Reconciliation,
    IReadOnlyDictionary<string, InventoryBookMethodDto> MethodBreakdown,
    string Checksum,
    Guid? GeneratedBy,
    DateTime GeneratedAt)
{
    /// <summary>
    /// Maps an export.
    /// </summary>
    /// <param name="export">The export.</param>
    /// <returns>The DTO.</returns>
    public static InventoryBookExportDto From(InventoryBookExport export)
    {
        ArgumentNullException.ThrowIfNull(export);
        return new InventoryBookExportDto(
            export.Id,
            export.Year,
            export.AsOf.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            export.CompanyId,
            export.WarehouseId,
            export.Status,
            export.RowsCount,
            new InventoryBookTotalsDto(InventoryBookSerializer.Four(export.TotalQuantity), InventoryBookSerializer.Two(export.TotalValue)),
            new InventoryBookReconciliationDto(InventoryBookSerializer.Two(export.GlInventoryBalance), InventoryBookSerializer.Two(export.Difference)),
            InventoryBookSerializer.ReadBreakdown(export.MethodBreakdown),
            export.Checksum,
            export.GeneratedBy,
            export.GeneratedAt);
    }
}
