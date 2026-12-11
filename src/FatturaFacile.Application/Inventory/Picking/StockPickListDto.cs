// <copyright file="StockPickListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// A pick list (the legacy "StockPickListResource").
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="PickListNumber">The number.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="AssignedPickerUserId">The picker, if any.</param>
/// <param name="Status">The status.</param>
/// <param name="OriginDocumentType">The type of the document the list is for.</param>
/// <param name="OriginDocumentId">The document the list is for.</param>
/// <param name="Warehouse">The summary of the warehouse.</param>
/// <param name="Shortages">What the warehouse could not cover, if anything.</param>
/// <param name="CompletedAt">When the list was completed.</param>
/// <param name="PickWaveId">The pick wave, if any.</param>
/// <param name="DeliveryNoteId">The delivery note of the shipment, if any.</param>
/// <param name="ShippedAt">When the list was shipped.</param>
/// <param name="Lines">The stops, in walking order.</param>
/// <param name="CreatedAt">When the list was created.</param>
public sealed record StockPickListDto(
    Guid Id,
    string PickListNumber,
    Guid WarehouseId,
    Guid? AssignedPickerUserId,
    string Status,
    string? OriginDocumentType,
    Guid? OriginDocumentId,
    InventoryWarehouseDto? Warehouse,
    JsonElement? Shortages,
    DateTime? CompletedAt,
    Guid? PickWaveId,
    Guid? DeliveryNoteId,
    DateTime? ShippedAt,
    IReadOnlyList<StockPickLineDto>? Lines,
    DateTime? CreatedAt)
{
    /// <summary>
    /// Builds the DTO of a list.
    /// </summary>
    /// <param name="list">The list.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="lines">The stops, or <see langword="null"/> when not loaded.</param>
    /// <returns>The DTO.</returns>
    public static StockPickListDto From(StockPickList list, Warehouse? warehouse, IReadOnlyList<StockPickLineDto>? lines)
    {
        ArgumentNullException.ThrowIfNull(list);
        return new StockPickListDto(
            list.Id,
            list.PickListNumber,
            list.WarehouseId,
            list.AssignedPickerUserId,
            list.Status,
            list.OriginDocumentType,
            list.OriginDocumentId,
            warehouse is null ? null : InventoryWarehouseDto.From(warehouse),
            list.Shortages is null ? null : JsonSerializer.Deserialize<JsonElement>(list.Shortages),
            list.CompletedAt,
            list.PickWaveId,
            list.DeliveryNoteId,
            list.ShippedAt,
            lines,
            list.CreatedAt);
    }
}
