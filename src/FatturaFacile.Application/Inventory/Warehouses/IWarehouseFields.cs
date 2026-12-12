// <copyright file="IWarehouseFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// The fields that the creation and the change of a warehouse have in common (the legacy "StoreWarehouseRequest" and "UpdateWarehouseRequest").
/// </summary>
public interface IWarehouseFields
{
    /// <summary>
    /// Gets the code.
    /// </summary>
    public Optional<string?> Code { get; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public Optional<string?> Name { get; }

    /// <summary>
    /// Gets the type ("standard", "van", "transit", "quarantine", "consignment" or "virtual"); it wins over <see cref="WarehouseType"/>.
    /// </summary>
    public Optional<string?> Type { get; }

    /// <summary>
    /// Gets the warehouse type ("standard", "transit", "mobile_van", "customer_consignment", "vendor_consignment" or "subcontractor").
    /// </summary>
    public Optional<string?> WarehouseType { get; }

    /// <summary>
    /// Gets the picking strategy.
    /// </summary>
    public Optional<string?> PickingStrategy { get; }

    /// <summary>
    /// Gets whether the warehouse is virtual.
    /// </summary>
    public Optional<bool?> IsVirtual { get; }

    /// <summary>
    /// Gets the contact that owns the stock.
    /// </summary>
    public Optional<Guid?> OwnerContactId { get; }

    /// <summary>
    /// Gets the street address.
    /// </summary>
    public Optional<string?> Address { get; }

    /// <summary>
    /// Gets the city.
    /// </summary>
    public Optional<string?> City { get; }

    /// <summary>
    /// Gets the postal code.
    /// </summary>
    public Optional<string?> PostalCode { get; }

    /// <summary>
    /// Gets the country.
    /// </summary>
    public Optional<string?> Country { get; }

    /// <summary>
    /// Gets whether the warehouse is in use.
    /// </summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>
    /// Gets the manager of the warehouse.
    /// </summary>
    public Optional<Guid?> ManagerUserId { get; }

    /// <summary>
    /// Gets who owns the stock legally ("company", "vendor" or "customer").
    /// </summary>
    public Optional<string?> LegalOwnerType { get; }
}
