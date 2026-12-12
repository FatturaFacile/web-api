// <copyright file="WarehouseDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// A warehouse with its zones (the legacy "WarehouseResource").
/// </summary>
/// <param name="Id">The warehouse.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The display name.</param>
/// <param name="Type">The type (the same as <paramref name="WarehouseType"/>).</param>
/// <param name="PickingStrategy">The picking strategy.</param>
/// <param name="IsVirtual">Whether the warehouse is virtual.</param>
/// <param name="OwnerContactId">The contact that owns the stock.</param>
/// <param name="Address">The street address.</param>
/// <param name="City">The city.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="Country">The country.</param>
/// <param name="IsActive">Whether the warehouse is in use.</param>
/// <param name="ManagerUserId">The manager of the warehouse.</param>
/// <param name="IsPrimary">Whether this is the primary warehouse.</param>
/// <param name="WarehouseType">The warehouse type.</param>
/// <param name="LegalOwnerType">Who owns the stock legally.</param>
/// <param name="Zones">The zones.</param>
/// <param name="CreatedAt">When the warehouse was created.</param>
/// <param name="UpdatedAt">When the warehouse was last changed.</param>
public sealed record WarehouseDetailDto(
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
    bool IsPrimary,
    string WarehouseType,
    string LegalOwnerType,
    IReadOnlyList<WarehouseZoneDto> Zones,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
