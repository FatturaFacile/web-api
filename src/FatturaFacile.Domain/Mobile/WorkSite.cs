// <copyright file="WorkSite.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Mobile;

/// <summary>
/// A geofenced place employees clock in at (table "work_sites"): a position with a radius in metres.
/// </summary>
public sealed class WorkSite : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 150;

    /// <summary>The radius of a work site that does not say one, in metres (Laravel default).</summary>
    public const int DefaultRadiusMeters = 150;

    /// <summary>The smallest radius, in metres.</summary>
    public const int MinRadiusMeters = 10;

    /// <summary>The largest radius, in metres.</summary>
    public const int MaxRadiusMeters = 5000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the latitude in degrees, from -90 to 90.</summary>
    public decimal Latitude { get; set; }

    /// <summary>Gets or sets the longitude in degrees, from -180 to 180.</summary>
    public decimal Longitude { get; set; }

    /// <summary>Gets or sets the radius of the geofence, in metres.</summary>
    public int RadiusMeters { get; set; } = DefaultRadiusMeters;

    /// <summary>Gets or sets a value indicating whether the site is offered to the employees.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
