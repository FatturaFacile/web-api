// <copyright file="StockLotListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// The columns of the stock lot grid.
/// </summary>
public static class StockLotListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<StockLot> Columns { get; } = new GridColumnMap<StockLot>()
        .Add("id", l => l.Id)
        .Add("stock_item_id", l => l.StockItemId)
        .Add("supplier_id", l => l.SupplierId)
        .Add("lot_number", l => l.LotNumber)
        .Add("lot_level", l => l.LotLevel)
        .Add("supplier_lot_number", l => l.SupplierLotNumber)
        .Add("expiration_date", l => l.ExpirationDate)
        .Add("best_before_date", l => l.BestBeforeDate)
        .Add("is_quarantined", l => l.IsQuarantined)
        .Add("compliance_status", l => l.ComplianceStatus)
        .Add("certification_scheme", l => l.CertificationScheme)
        .Add("created_at", l => l.CreatedAt);
}
