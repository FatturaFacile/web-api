// <copyright file="PpeCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Categories of the personal protective equipment of a course.
/// </summary>
public static class PpeCategories
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 30;

    /// <summary>A harness.</summary>
    public const string Harness = "HARNESS";

    /// <summary>A lanyard.</summary>
    public const string LanyardLonge = "LANYARD_LONGE";

    /// <summary>A carabiner.</summary>
    public const string Carabiner = "CARABINER";

    /// <summary>A pulley.</summary>
    public const string Pulley = "PULLEY";

    /// <summary>An energy absorber.</summary>
    public const string EnergyAbsorber = "ENERGY_ABSORBER";

    /// <summary>A helmet.</summary>
    public const string Helmet = "HELMET";

    /// <summary>A cable of a course.</summary>
    public const string CourseCable = "COURSE_CABLE";

    /// <summary>Gets every category.</summary>
    public static IReadOnlyList<string> All { get; } = [Harness, LanyardLonge, Carabiner, Pulley, EnergyAbsorber, Helmet, CourseCable];
}
