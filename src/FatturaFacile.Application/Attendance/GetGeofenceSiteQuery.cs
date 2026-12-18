// <copyright file="GetGeofenceSiteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads a geofence site.</summary>
/// <param name="Id">The site.</param>
public sealed record GetGeofenceSiteQuery(Guid Id) : IQuery<AttSiteDto>;
