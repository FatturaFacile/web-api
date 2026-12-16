// <copyright file="AssetLocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>A physical location of assets: a site, building, room or yard. The Laravel table "eam_asset_locations".</summary>
public sealed class AssetLocation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the parent location.</summary>
    public Guid? ParentId { get; set; }

    /// <summary>Gets or sets the linked warehouse.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the code, unique per tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the type (see <see cref="AssetLookups.LocationTypes"/>).</summary>
    public string LocationType { get; set; } = "facility";

    /// <summary>Gets or sets the street address.</summary>
    public string? Address { get; set; }

    /// <summary>Gets or sets the city.</summary>
    public string? City { get; set; }

    /// <summary>Gets or sets the ISO 3166 country.</summary>
    public string Country { get; set; } = "IT";

    /// <summary>Gets or sets the latitude.</summary>
    public decimal? Latitude { get; set; }

    /// <summary>Gets or sets the longitude.</summary>
    public decimal? Longitude { get; set; }

    /// <summary>Gets or sets a value indicating whether the location can be chosen.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
