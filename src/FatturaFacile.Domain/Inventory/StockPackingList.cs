// <copyright file="StockPackingList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The packing list of a pick list (table "stock_packing_lists", Laravel "StockPackingList"): what was picked, put into cartons, pallets
/// and boxes, with the weights and the volume of the whole.
/// </summary>
/// <param name="stockPickListId">The pick list.</param>
/// <param name="packingNumber">The packing list number.</param>
/// <param name="packedByUserId">The user that packed.</param>
/// <param name="packedAt">When it was packed (UTC).</param>
public sealed class StockPackingList(Guid stockPickListId, string packingNumber, Guid? packedByUserId, DateTime packedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the longest packing number.</summary>
    public const int NumberMaxLength = 100;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the pick list.</summary>
    public Guid StockPickListId { get; } = stockPickListId;

    /// <summary>Gets the packing list number.</summary>
    public string PackingNumber { get; } = packingNumber;

    /// <summary>Gets the user that packed.</summary>
    public Guid? PackedByUserId { get; } = packedByUserId;

    /// <summary>Gets when it was packed (UTC).</summary>
    public DateTime PackedAt { get; } = packedAt;

    /// <summary>Gets the delivery note the packing list belongs to, if any.</summary>
    public Guid? DeliveryNoteId { get; private set; }

    /// <summary>Gets the number of top-level packages.</summary>
    public int TotalPackages { get; private set; }

    /// <summary>Gets the gross weight in kilograms.</summary>
    public decimal TotalWeightKg { get; private set; }

    /// <summary>Gets the net weight in kilograms.</summary>
    public decimal NetWeightKg { get; private set; }

    /// <summary>Gets the volume in cubic metres.</summary>
    public decimal TotalVolumeM3 { get; private set; }

    /// <summary>Gets the number of cartons.</summary>
    public int CartonsCount { get; private set; }

    /// <summary>Gets the number of pallets.</summary>
    public int PalletsCount { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the packing list to a delivery note.
    /// </summary>
    /// <param name="deliveryNoteId">The delivery note.</param>
    public void LinkDeliveryNote(Guid? deliveryNoteId) => DeliveryNoteId = deliveryNoteId;

    /// <summary>
    /// Records the totals of the packages.
    /// </summary>
    /// <param name="totalPackages">The top-level packages.</param>
    /// <param name="grossWeightKg">The gross weight.</param>
    /// <param name="netWeightKg">The net weight.</param>
    /// <param name="volumeM3">The volume.</param>
    /// <param name="cartons">The cartons.</param>
    /// <param name="pallets">The pallets.</param>
    public void SetTotals(int totalPackages, decimal grossWeightKg, decimal netWeightKg, decimal volumeM3, int cartons, int pallets)
    {
        TotalPackages = totalPackages;
        TotalWeightKg = grossWeightKg;
        NetWeightKg = netWeightKg;
        TotalVolumeM3 = volumeM3;
        CartonsCount = cartons;
        PalletsCount = pallets;
    }
}
