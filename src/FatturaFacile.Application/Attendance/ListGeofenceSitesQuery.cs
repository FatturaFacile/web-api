// <copyright file="ListGeofenceSitesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Lists the geofence sites.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="IsActive">The active filter.</param>
/// <param name="CountryCode">The country filter.</param>
/// <param name="Search">The text searched in name and code.</param>
public sealed record ListGeofenceSitesQuery(GridRequest Grid, bool? IsActive, string? CountryCode, string? Search) : IQuery<GridResult<AttSiteDto>>;
