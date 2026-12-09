// <copyright file="UpdateZoneCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Changes a commission zone.
/// </summary>
public sealed record UpdateZoneCommand : ZoneFields, ICommand<ZoneDto>, ITransactionalRequest
{
    /// <summary>Gets the zone.</summary>
    public Guid Id { get; init; }
}
