// <copyright file="ZoneFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// The fields of a commission zone as received; a field that is not sent keeps its value.
/// </summary>
public abstract record ZoneFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the two-letter country.</summary>
    public Optional<string?> Country { get; init; }

    /// <summary>Gets the province or canton codes.</summary>
    public Optional<IReadOnlyList<string>?> Regions { get; init; }

    /// <summary>Gets whether the zone is used to match customers.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Copies the sent fields on a zone.</summary>
    /// <param name="zone">The zone.</param>
    public void ApplyTo(CommissionZone zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        zone.Code = Code.Value ?? zone.Code;
        zone.Name = Name.Value ?? zone.Name;
        zone.IsActive = IsActive.Value ?? zone.IsActive;
        zone.Country = Country.HasValue ? Country.Value : zone.Country;
        zone.Regions = Regions.HasValue ? Regions.Value : zone.Regions;
    }
}
