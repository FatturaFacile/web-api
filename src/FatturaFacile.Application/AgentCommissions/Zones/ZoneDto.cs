// <copyright file="ZoneDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// A commission zone.
/// </summary>
/// <param name="Id">The zone.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Country">The two-letter country.</param>
/// <param name="Regions">The province or canton codes; empty for the whole country.</param>
/// <param name="IsActive">Whether the zone is used to match customers.</param>
public sealed record ZoneDto(Guid Id, string Code, string Name, string? Country, IReadOnlyList<string> Regions, bool IsActive)
{
    /// <summary>Builds the answer for a zone.</summary>
    /// <param name="zone">The zone.</param>
    /// <returns>The answer.</returns>
    public static ZoneDto From(CommissionZone zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        return new ZoneDto(zone.Id, zone.Code, zone.Name, zone.Country, zone.Regions ?? [], zone.IsActive);
    }
}
