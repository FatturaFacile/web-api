// <copyright file="Warehouse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A warehouse or operational location of a tenant (table "warehouses"). Only the master data is part of this API; the stock
/// levels and movements of the inventory module are not migrated yet.
/// </summary>
public sealed class Warehouse : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of a name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The default warehouse type.
    /// </summary>
    public const string StandardType = "standard";

    /// <summary>
    /// The default legal owner type.
    /// </summary>
    public const string CompanyOwner = "company";

    /// <summary>
    /// Initializes a new instance of the <see cref="Warehouse"/> class.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="name">The display name.</param>
    /// <param name="isPrimary">Whether this is the primary warehouse.</param>
    public Warehouse(string code, string name, bool isPrimary = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Code = code.Trim();
        Name = name.Trim();
        IsPrimary = isPrimary;
        IsActive = true;
        WarehouseType = StandardType;
        LegalOwnerType = CompanyOwner;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the warehouse belongs to, or <see langword="null"/> when it serves every company.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the free-form address (a JSON object in Laravel).
    /// </summary>
    public JsonElement? Address { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this is the primary warehouse.
    /// </summary>
    public bool IsPrimary { get; }

    /// <summary>
    /// Gets the warehouse type ("standard" by default).
    /// </summary>
    public string WarehouseType { get; private set; }

    /// <summary>
    /// Gets the user in charge of the warehouse.
    /// </summary>
    public Guid? AssignedUserId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the warehouse is in use.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets the picking strategy.
    /// </summary>
    public string? PickingStrategy { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the warehouse is virtual (no physical location).
    /// </summary>
    public bool IsVirtual { get; private set; }

    /// <summary>
    /// Gets the contact that owns the stock of the warehouse (consignment).
    /// </summary>
    public Guid? OwnerContactId { get; private set; }

    /// <summary>
    /// Gets the city.
    /// </summary>
    public string? City { get; private set; }

    /// <summary>
    /// Gets the postal code.
    /// </summary>
    public string? PostalCode { get; private set; }

    /// <summary>
    /// Gets the country.
    /// </summary>
    public string? Country { get; private set; }

    /// <summary>
    /// Gets the legal owner type ("company" by default).
    /// </summary>
    public string LegalOwnerType { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the company the warehouse belongs to.
    /// </summary>
    /// <param name="companyId">The company, or <see langword="null"/> for every company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the location data.
    /// </summary>
    /// <param name="city">The city.</param>
    /// <param name="postalCode">The postal code.</param>
    /// <param name="country">The country.</param>
    /// <param name="address">The free-form address.</param>
    public void SetLocation(string? city, string? postalCode, string? country, JsonElement? address)
    {
        City = city;
        PostalCode = postalCode;
        Country = country;
        Address = address;
    }

    /// <summary>
    /// Sets the operational data.
    /// </summary>
    /// <param name="warehouseType">The warehouse type.</param>
    /// <param name="legalOwnerType">The legal owner type.</param>
    /// <param name="pickingStrategy">The picking strategy.</param>
    /// <param name="isVirtual">Whether the warehouse is virtual.</param>
    /// <param name="assignedUserId">The user in charge.</param>
    /// <param name="ownerContactId">The contact that owns the stock.</param>
    public void SetOperations(string warehouseType, string legalOwnerType, string? pickingStrategy, bool isVirtual, Guid? assignedUserId, Guid? ownerContactId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(warehouseType);
        ArgumentException.ThrowIfNullOrWhiteSpace(legalOwnerType);
        WarehouseType = warehouseType;
        LegalOwnerType = legalOwnerType;
        PickingStrategy = pickingStrategy;
        IsVirtual = isVirtual;
        AssignedUserId = assignedUserId;
        OwnerContactId = ownerContactId;
    }

    /// <summary>
    /// Changes the code and the display name.
    /// </summary>
    /// <param name="code">The new code.</param>
    /// <param name="name">The new display name.</param>
    public void Rename(string code, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Code = code.Trim();
        Name = name.Trim();
    }

    /// <summary>
    /// Activates or deactivates the warehouse.
    /// </summary>
    /// <param name="isActive">Whether the warehouse is in use.</param>
    public void SetActive(bool isActive) => IsActive = isActive;
}
