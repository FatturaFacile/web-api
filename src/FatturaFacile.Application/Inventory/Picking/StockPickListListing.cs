// <copyright file="StockPickListListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// The columns of the pick lists that the grid protocol can sort and filter by.
/// </summary>
public static class StockPickListListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<StockPickList> Columns { get; } = new GridColumnMap<StockPickList>()
        .Add("id", l => l.Id)
        .Add("pick_list_number", l => l.PickListNumber)
        .Add("warehouse_id", l => l.WarehouseId)
        .Add("assigned_picker_user_id", l => l.AssignedPickerUserId)
        .Add("status", l => l.Status)
        .Add("origin_document_type", l => l.OriginDocumentType)
        .Add("origin_document_id", l => l.OriginDocumentId)
        .Add("completed_at", l => l.CompletedAt)
        .Add("shipped_at", l => l.ShippedAt)
        .Add("created_at", l => l.CreatedAt);
}
