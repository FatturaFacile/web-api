// <copyright file="WarehouseApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Copies the fields that were sent onto a warehouse.
/// </summary>
public static class WarehouseApplier
{
    /// <summary>
    /// Applies the fields to the warehouse; a field that was not sent keeps its value.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="fields">The fields.</param>
    public static void Apply(Warehouse warehouse, IWarehouseFields fields)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.Code.HasValue || fields.Name.HasValue)
        {
            warehouse.Rename(Pick(fields.Code, warehouse.Code) ?? warehouse.Code, Pick(fields.Name, warehouse.Name) ?? warehouse.Name);
        }

        warehouse.SetLocation(Pick(fields.City, warehouse.City), Pick(fields.PostalCode, warehouse.PostalCode), Pick(fields.Country, warehouse.Country), AddressOf(fields.Address, warehouse.Address));

        var type = fields.Type.Value ?? fields.WarehouseType.Value ?? warehouse.WarehouseType;
        warehouse.SetOperations(
            type,
            Pick(fields.LegalOwnerType, warehouse.LegalOwnerType) ?? warehouse.LegalOwnerType,
            Pick(fields.PickingStrategy, warehouse.PickingStrategy),
            Pick(fields.IsVirtual, warehouse.IsVirtual) ?? warehouse.IsVirtual,
            Pick(fields.ManagerUserId, warehouse.AssignedUserId),
            Pick(fields.OwnerContactId, warehouse.OwnerContactId));
        warehouse.SetActive(Pick(fields.IsActive, warehouse.IsActive) ?? warehouse.IsActive);
    }

    private static T Pick<T>(Optional<T> sent, T current) => sent.HasValue ? sent.Value : current;

    private static JsonElement? AddressOf(Optional<string?> sent, JsonElement? current) => (sent.HasValue, sent.Value) switch
    {
        (false, _) => current,
        (true, { } street) => JsonSerializer.SerializeToElement(street),
        _ => null,
    };
}
