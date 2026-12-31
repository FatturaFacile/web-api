// <copyright file="GeoZones.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>The destinations and emitting branches a geographic price list applies to; without any, it applies everywhere.</summary>
/// <param name="Countries">The ISO 3166-1 alpha-2 countries.</param>
/// <param name="Cantons">The Swiss cantons.</param>
/// <param name="Regions">The regions.</param>
/// <param name="Provinces">The Italian provinces.</param>
/// <param name="BranchIds">The emitting branches.</param>
public sealed record GeoZones(
    IReadOnlyList<string> Countries,
    IReadOnlyList<string> Cantons,
    IReadOnlyList<string> Regions,
    IReadOnlyList<string> Provinces,
    IReadOnlyList<string> BranchIds)
{
    /// <summary>Gets the zones that apply everywhere.</summary>
    public static GeoZones Everywhere { get; } = new([], [], [], [], []);
}
