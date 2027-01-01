// <copyright file="SupplierMasterAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierMaster;

/// <summary>An address of a supplier ("supplier_master_addresses").</summary>
public sealed class SupplierMasterAddress : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the address type.</summary>
    public string AddressType { get; set; } = string.Empty;

    /// <summary>Gets or sets the street.</summary>
    public string Street { get; set; } = string.Empty;

    /// <summary>Gets or sets the postal code.</summary>
    public string PostalCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the city.</summary>
    public string City { get; set; } = string.Empty;

    /// <summary>Gets or sets the province.</summary>
    public string? Province { get; set; }

    /// <summary>Gets or sets the country.</summary>
    public string CountryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether this is the main address.</summary>
    public bool IsPrimary { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
