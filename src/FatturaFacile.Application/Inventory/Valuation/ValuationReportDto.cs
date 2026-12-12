// <copyright file="ValuationReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The stock valuation at a moment (the legacy "StockValuationReportService::report").
/// </summary>
/// <param name="AsOf">The moment the stock is valued at (UTC).</param>
/// <param name="WarehouseId">The warehouse the report is limited to, or <see langword="null"/> for all of them.</param>
/// <param name="TotalValue">The value of all the rows.</param>
/// <param name="Warehouses">The value of each warehouse of the report.</param>
/// <param name="Items">One row per item and warehouse that held stock.</param>
public sealed record ValuationReportDto(
    DateTime AsOf,
    Guid? WarehouseId,
    decimal TotalValue,
    IReadOnlyList<ValuationWarehouseDto> Warehouses,
    IReadOnlyList<ValuationRowDto> Items);
