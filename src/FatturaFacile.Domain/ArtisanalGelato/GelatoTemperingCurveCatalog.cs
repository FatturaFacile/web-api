// <copyright file="GelatoTemperingCurveCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Reference chocolate tempering curves (melt, pre-crystallization cool, working temperature in °C)
/// and validation of measured temperatures against them.
/// </summary>
public static class GelatoTemperingCurveCatalog
{
    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, decimal[]>> Curves =
        new Dictionary<string, IReadOnlyDictionary<string, decimal[]>>(StringComparer.Ordinal)
        {
            [GelatoChocolateTypes.Dark] = new Dictionary<string, decimal[]>(StringComparer.Ordinal)
            {
                ["melt"] = [45.0m, 50.0m],
                ["cool"] = [27.0m, 28.0m],
                ["work"] = [31.0m, 32.0m],
            },
            [GelatoChocolateTypes.Milk] = new Dictionary<string, decimal[]>(StringComparer.Ordinal)
            {
                ["melt"] = [40.0m, 45.0m],
                ["cool"] = [26.0m, 27.0m],
                ["work"] = [29.0m, 30.5m],
            },
            [GelatoChocolateTypes.White] = new Dictionary<string, decimal[]>(StringComparer.Ordinal)
            {
                ["melt"] = [40.0m, 45.0m],
                ["cool"] = [25.0m, 26.0m],
                ["work"] = [28.0m, 29.0m],
            },
        };

    /// <summary>Gets all supported chocolate types.</summary>
    public static IReadOnlyList<string> Types { get; } =
    [
        GelatoChocolateTypes.Dark,
        GelatoChocolateTypes.Milk,
        GelatoChocolateTypes.White,
    ];

    /// <summary>Returns the reference tempering curve for the given chocolate type.</summary>
    /// <param name="type">The chocolate type ("dark", "milk", "white").</param>
    /// <returns>The stage temperature ranges keyed by "melt", "cool", "work".</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="type"/> is unknown.</exception>
    public static IReadOnlyDictionary<string, decimal[]> Curve(string type) =>
        Curves.TryGetValue(type, out var curve)
            ? curve
            : throw new ArgumentOutOfRangeException(nameof(type), type, $"Unknown chocolate type {type}.");
}
