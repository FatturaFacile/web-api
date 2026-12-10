// <copyright file="WorkSiteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// A geofenced work site.
/// </summary>
/// <param name="Id">The work site.</param>
/// <param name="TenantId">The company.</param>
/// <param name="Name">The name.</param>
/// <param name="Latitude">The latitude in degrees.</param>
/// <param name="Longitude">The longitude in degrees.</param>
/// <param name="RadiusMeters">The radius of the geofence, in metres.</param>
/// <param name="IsActive">Whether the site is offered to the employees.</param>
/// <param name="CreatedAt">When the site was created.</param>
/// <param name="UpdatedAt">When the site was last changed.</param>
public sealed record WorkSiteDto(
    Guid Id,
    Guid? TenantId,
    string Name,
    decimal Latitude,
    decimal Longitude,
    int RadiusMeters,
    bool IsActive,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>Builds the answer from a work site.</summary>
    /// <param name="site">The work site.</param>
    /// <returns>The answer.</returns>
    public static WorkSiteDto From(WorkSite site)
    {
        ArgumentNullException.ThrowIfNull(site);
        return new WorkSiteDto(site.Id, site.TenantId, site.Name, site.Latitude, site.Longitude, site.RadiusMeters, site.IsActive, site.CreatedAt, site.UpdatedAt);
    }
}
