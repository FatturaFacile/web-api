// <copyright file="WarehousePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Warehouses;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the commands of the warehouse endpoints.
/// </summary>
public static class WarehousePayload
{
    /// <summary>
    /// Reads the command that creates a warehouse.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static CreateWarehouseCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateWarehouseCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Type = reader.ReadString(body, "type"),
            WarehouseType = reader.ReadString(body, "warehouse_type"),
            PickingStrategy = reader.ReadString(body, "picking_strategy"),
            IsVirtual = reader.ReadBoolean(body, "is_virtual"),
            OwnerContactId = reader.ReadGuid(body, "owner_contact_id"),
            Address = reader.ReadString(body, "address"),
            City = reader.ReadString(body, "city"),
            PostalCode = reader.ReadString(body, "postal_code"),
            Country = reader.ReadString(body, "country"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ManagerUserId = reader.ReadGuid(body, "manager_user_id"),
            LegalOwnerType = reader.ReadString(body, "legal_owner_type"),
        };
    }

    /// <summary>
    /// Reads the command that changes a warehouse.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The warehouse.</param>
    /// <returns>The command.</returns>
    public static UpdateWarehouseCommand Update(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateWarehouseCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Type = reader.ReadString(body, "type"),
            WarehouseType = reader.ReadString(body, "warehouse_type"),
            PickingStrategy = reader.ReadString(body, "picking_strategy"),
            IsVirtual = reader.ReadBoolean(body, "is_virtual"),
            OwnerContactId = reader.ReadGuid(body, "owner_contact_id"),
            Address = reader.ReadString(body, "address"),
            City = reader.ReadString(body, "city"),
            PostalCode = reader.ReadString(body, "postal_code"),
            Country = reader.ReadString(body, "country"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ManagerUserId = reader.ReadGuid(body, "manager_user_id"),
            LegalOwnerType = reader.ReadString(body, "legal_owner_type"),
        };
    }
}
