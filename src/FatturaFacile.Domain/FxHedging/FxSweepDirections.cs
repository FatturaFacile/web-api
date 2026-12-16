// <copyright file="FxSweepDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The directions of the transfer of a participant in a sweep (Laravel "SweepDirection").</summary>
public static class FxSweepDirections
{
    /// <summary>The participant pays up to the master account.</summary>
    public const string Upstream = "upstream";

    /// <summary>The master account funds the participant down.</summary>
    public const string Downstream = "downstream";

    /// <summary>The offset is virtual (notional pooling): no cash moves.</summary>
    public const string Virtual = "virtual";

    /// <summary>Nothing moves.</summary>
    public const string None = "none";

    /// <summary>Gets every direction.</summary>
    public static IReadOnlyList<string> All { get; } = [Upstream, Downstream, Virtual, None];
}
