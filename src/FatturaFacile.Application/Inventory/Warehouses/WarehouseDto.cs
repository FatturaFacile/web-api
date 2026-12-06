// <copyright file="WarehouseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// A warehouse or operational location of the tenant ("GET /api/v1/settings/branches").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="CompanyId">The company the warehouse belongs to, or <see langword="null"/> for every company.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The display name.</param>
/// <param name="Address">The free-form address.</param>
/// <param name="IsPrimary">Whether this is the primary warehouse.</param>
/// <param name="WarehouseType">The warehouse type.</param>
/// <param name="AssignedUserId">The user in charge of the warehouse.</param>
/// <param name="IsActive">Whether the warehouse is in use.</param>
/// <param name="PickingStrategy">The picking strategy.</param>
/// <param name="IsVirtual">Whether the warehouse is virtual.</param>
/// <param name="OwnerContactId">The contact that owns the stock.</param>
/// <param name="City">The city.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="Country">The country.</param>
/// <param name="LegalOwnerType">The legal owner type.</param>
public sealed record WarehouseDto(
    Guid Id,
    Guid? CompanyId,
    string Code,
    string Name,
    JsonElement? Address,
    bool IsPrimary,
    string WarehouseType,
    Guid? AssignedUserId,
    bool IsActive,
    string? PickingStrategy,
    bool IsVirtual,
    Guid? OwnerContactId,
    string? City,
    string? PostalCode,
    string? Country,
    string LegalOwnerType);
