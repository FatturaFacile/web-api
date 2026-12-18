// <copyright file="AttGeofenceSite.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Attendance;

/// <summary>An office or client site with its virtual geofence: a centre, a radius and the Wi-Fi networks that count as presence.</summary>
public sealed class AttGeofenceSite : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the address.</summary>
    public string? Address { get; set; }

    /// <summary>Gets or sets the country, CH or IT.</summary>
    public string CountryCode { get; set; } = AttJurisdictions.Switzerland;

    /// <summary>Gets or sets the latitude of the centre.</summary>
    public decimal Latitude { get; set; }

    /// <summary>Gets or sets the longitude of the centre.</summary>
    public decimal Longitude { get; set; }

    /// <summary>Gets or sets the radius in meters.</summary>
    public int RadiusMeters { get; set; } = 150;

    /// <summary>Gets or sets the allowed Wi-Fi network names, one per line.</summary>
    public string? AllowedWifiSsids { get; set; }

    /// <summary>Gets or sets the SHA-256 digest of the secret of the kiosk terminals.</summary>
    public string? KioskTokenHash { get; set; }

    /// <summary>Gets or sets when the terminal secret was issued.</summary>
    public DateTime? KioskTokenIssuedAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the site is used to verify punches.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
