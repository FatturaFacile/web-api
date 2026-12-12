// <copyright file="WmsPickingStrategies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The picking strategies of a wave (Laravel "PickingStrategy").
/// </summary>
public static class WmsPickingStrategies
{
    /// <summary>One routed walk for the whole wave.</summary>
    public const string Wave = "wave";

    /// <summary>Several orders picked together into one tote.</summary>
    public const string Batch = "batch";

    /// <summary>Orders picked into the compartments of a cart.</summary>
    public const string Cluster = "cluster";

    /// <summary>One picker per zone, handing the tote over.</summary>
    public const string Zone = "zone";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> Values { get; } = [Wave, Batch, Cluster, Zone];
}
