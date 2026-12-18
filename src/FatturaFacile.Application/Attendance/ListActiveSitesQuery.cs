// <copyright file="ListActiveSitesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Lists the active geofence sites for the client side badge.</summary>
public sealed record ListActiveSitesQuery : IQuery<IReadOnlyList<AttSiteDto>>;
