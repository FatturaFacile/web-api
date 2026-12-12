// <copyright file="WmsContainerTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The container types of a load unit (Laravel "ContainerType") with the tare and the footprint each one starts from.
/// </summary>
public static class WmsContainerTypes
{
    /// <summary>A EUR pallet.</summary>
    public const string EuroPallet = "euro_pallet";

    /// <summary>An industrial pallet.</summary>
    public const string IndustrialPallet = "industrial_pallet";

    /// <summary>A roll cage.</summary>
    public const string RollCage = "roll_cage";

    /// <summary>A carton.</summary>
    public const string Carton = "carton";

    /// <summary>A tote.</summary>
    public const string Tote = "tote";

    /// <summary>An intermediate bulk container.</summary>
    public const string Ibc = "ibc";

    /// <summary>A drum.</summary>
    public const string Drum = "drum";

    /// <summary>Any other container.</summary>
    public const string Custom = "custom";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [EuroPallet, IndustrialPallet, RollCage, Carton, Tote, Ibc, Drum, Custom];

    /// <summary>Tells whether a container of a type can hold other units.</summary>
    /// <param name="type">The container type.</param>
    /// <returns>True for pallets, roll cages and custom containers.</returns>
    public static bool IsCarrier(string type) => new[] { EuroPallet, IndustrialPallet, RollCage, Custom }.Contains(type, StringComparer.Ordinal);

    /// <summary>Gets the tare weight (kg) of an empty container of a type.</summary>
    /// <param name="type">The container type.</param>
    /// <returns>The tare weight; zero for a custom container.</returns>
    public static decimal TareKg(string type) => type switch
    {
        EuroPallet => 25m,
        IndustrialPallet => 30m,
        RollCage => 35m,
        Carton => 0.2m,
        Tote => 1.5m,
        Ibc => 60m,
        Drum => 15m,
        _ => 0m,
    };

    /// <summary>Gets the standard footprint (cm) of a container type.</summary>
    /// <param name="type">The container type.</param>
    /// <returns>The length and the width, or null when the type has no standard footprint.</returns>
    public static (decimal Length, decimal Width)? Footprint(string type) => type switch
    {
        EuroPallet => (120m, 80m),
        IndustrialPallet => (120m, 100m),
        RollCage => (80m, 70m),
        Tote => (60m, 40m),
        Ibc => (120m, 100m),
        Drum => (60m, 60m),
        _ => null,
    };
}
