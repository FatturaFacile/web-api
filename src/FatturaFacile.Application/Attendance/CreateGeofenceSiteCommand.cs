// <copyright file="CreateGeofenceSiteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Creates a geofence site.</summary>
public sealed record CreateGeofenceSiteCommand : ICommand<AttSiteDto>, ITransactionalRequest
{
    /// <summary>Gets the fields.</summary>
    public GeofenceSiteFields Fields { get; init; } = new();
}
