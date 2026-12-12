// <copyright file="WmsLoadUnitStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The statuses of a load unit (Laravel "LoadUnitStatus").
/// </summary>
public static class WmsLoadUnitStatuses
{
    /// <summary>The unit exists and is empty.</summary>
    public const string Created = "created";

    /// <summary>The unit holds goods and can still change.</summary>
    public const string Open = "open";

    /// <summary>The unit is sealed.</summary>
    public const string Sealed = "sealed";

    /// <summary>The unit is stored in a bin.</summary>
    public const string Stored = "stored";

    /// <summary>The unit is on its way.</summary>
    public const string InTransit = "in_transit";

    /// <summary>The unit is staged for loading.</summary>
    public const string Staged = "staged";

    /// <summary>The unit was shipped.</summary>
    public const string Shipped = "shipped";

    /// <summary>The unit was merged into another one.</summary>
    public const string Consumed = "consumed";

    /// <summary>The unit is damaged.</summary>
    public const string Damaged = "damaged";

    /// <summary>Gets every accepted value, in the order the overview reports them.</summary>
    public static IReadOnlyList<string> All { get; } = [Created, Open, Sealed, Stored, InTransit, Staged, Shipped, Consumed, Damaged];

    /// <summary>Gets the statuses in which the content of a unit can change.</summary>
    public static IReadOnlyList<string> Editable { get; } = [Created, Open, Stored];

    /// <summary>Gets the statuses a unit never leaves.</summary>
    public static IReadOnlyList<string> Terminal { get; } = [Shipped, Consumed];
}
