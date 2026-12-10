// <copyright file="InventoryWarehouseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// A warehouse as the inventory module shows it (the legacy "WarehouseResource" without the zones).
/// </summary>
/// <param name="Id">The warehouse.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Type">The type of the warehouse, as the legacy resource repeats it.</param>
/// <param name="PickingStrategy">The picking strategy.</param>
/// <param name="IsVirtual">Whether the warehouse is virtual.</param>
/// <param name="OwnerContactId">The contact that owns the stock, if any.</param>
/// <param name="Address">The address.</param>
/// <param name="City">The city.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="Country">The country.</param>
/// <param name="IsActive">Whether the warehouse is active.</param>
/// <param name="ManagerUserId">The user in charge of the warehouse.</param>
/// <param name="IsLocked">Whether the warehouse is locked by an approval workflow.</param>
/// <param name="WarehouseType">The warehouse type.</param>
/// <param name="LegalOwnerType">The type of the legal owner of the stock.</param>
/// <param name="LinkedPartnerId">The linked partner, if any.</param>
/// <param name="CompanyEntityId">The company entity, if any.</param>
/// <param name="CreatedAt">When the warehouse was created.</param>
/// <param name="UpdatedAt">When the warehouse was last changed.</param>
public sealed record InventoryWarehouseDto(
    Guid Id,
    string Code,
    string Name,
    string Type,
    string? PickingStrategy,
    bool IsVirtual,
    Guid? OwnerContactId,
    JsonElement? Address,
    string? City,
    string? PostalCode,
    string? Country,
    bool IsActive,
    Guid? ManagerUserId,
    bool IsLocked,
    string WarehouseType,
    string LegalOwnerType,
    Guid? LinkedPartnerId,
    Guid? CompanyEntityId,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Maps a warehouse.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <returns>The DTO.</returns>
    public static InventoryWarehouseDto From(Warehouse warehouse)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        return new InventoryWarehouseDto(
            warehouse.Id,
            warehouse.Code,
            warehouse.Name,
            warehouse.WarehouseType,
            warehouse.PickingStrategy,
            warehouse.IsVirtual,
            warehouse.OwnerContactId,
            warehouse.Address,
            warehouse.City,
            warehouse.PostalCode,
            warehouse.Country,
            warehouse.IsActive,
            warehouse.AssignedUserId,
            IsLocked: !warehouse.IsActive,
            warehouse.WarehouseType,
            warehouse.LegalOwnerType,
            LinkedPartnerId: null,
            CompanyEntityId: null,
            warehouse.CreatedAt,
            warehouse.UpdatedAt);
    }
}
