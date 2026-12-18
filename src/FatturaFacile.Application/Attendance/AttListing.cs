// <copyright file="AttListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Attendance;

namespace FatturaFacile.Application.Attendance;

/// <summary>The columns of the listings.</summary>
public static class AttListing
{
    /// <summary>Gets the columns of the geofence sites.</summary>
    public static GridColumnMap<AttGeofenceSite> Sites { get; } = new GridColumnMap<AttGeofenceSite>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("code", x => x.Code)
        .Add("country_code", x => x.CountryCode)
        .Add("radius_meters", x => x.RadiusMeters)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);
}
