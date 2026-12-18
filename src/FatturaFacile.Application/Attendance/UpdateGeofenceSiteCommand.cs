// <copyright file="UpdateGeofenceSiteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Changes a geofence site: only the fields that are sent change.</summary>
public sealed record UpdateGeofenceSiteCommand : ICommand<AttSiteDto>, ITransactionalRequest
{
    /// <summary>Gets the site.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the fields.</summary>
    public GeofenceSiteFields Fields { get; init; } = new();
}
