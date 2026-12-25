// <copyright file="GeoSurchargeTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>How the transport zone surcharge of a geographic price list is computed.</summary>
public static class GeoSurchargeTypes
{
    /// <summary>A fixed amount per line.</summary>
    public const string Fixed = "Fixed";

    /// <summary>A percentage of the line.</summary>
    public const string Percentage = "Percentage";

    /// <summary>An amount per weight tier of the line.</summary>
    public const string PerWeightTier = "PerWeightTier";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Fixed, Percentage, PerWeightTier];
}
