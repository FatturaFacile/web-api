// <copyright file="ScenarioPreset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Common;

/// <summary>A built-in what-if preset (not stored); its texts are translation keys of the seeded dictionary.</summary>
/// <param name="Code">The code.</param>
/// <param name="Levers">The levers.</param>
public sealed record ScenarioPreset(string Code, Levers Levers)
{
    /// <summary>Gets the built-in presets: a share of the collections slipping later, a raw-material price spike and the acceleration of the investments (Laravel "ScenarioPresets").</summary>
    public static IReadOnlyList<ScenarioPreset> All { get; } =
    [
        new("collection_delay_20", new Levers { CollectionDelayDays = 30, CollectionDelaySharePercent = 20 }),
        new("raw_material_spike", new Levers { RawMaterialIncreasePercent = 15m }),
        new("capex_acceleration", new Levers { CapexAccelerationDays = 90 }),
    ];

    /// <summary>Gets the translation key of the name.</summary>
    public string NameKey => "lpApi.preset." + Code + ".name";

    /// <summary>Gets the translation key of the description.</summary>
    public string DescriptionKey => "lpApi.preset." + Code + ".description";
}
