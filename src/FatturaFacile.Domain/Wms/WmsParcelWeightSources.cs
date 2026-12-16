// <copyright file="WmsParcelWeightSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// Where the weight of a parcel comes from.
/// </summary>
public static class WmsParcelWeightSources
{
    /// <summary>Read from the scale of the station.</summary>
    public const string Scale = "scale";

    /// <summary>Typed by the operator.</summary>
    public const string Manual = "manual";

    /// <summary>Computed from the content and the tare of the packaging.</summary>
    public const string Theoretical = "theoretical";

    /// <summary>Gets every source.</summary>
    public static IReadOnlyList<string> All { get; } = [Scale, Manual, Theoretical];
}
