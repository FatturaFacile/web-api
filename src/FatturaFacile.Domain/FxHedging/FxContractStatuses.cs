// <copyright file="FxContractStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The lifecycle of an FX derivative contract (Laravel "ContractStatus").</summary>
public static class FxContractStatuses
{
    /// <summary>Being prepared; the only status in which the terms can be changed.</summary>
    public const string Draft = "draft";

    /// <summary>In force.</summary>
    public const string Active = "active";

    /// <summary>In force and partly allocated to commercial items.</summary>
    public const string PartiallyAllocated = "partially_allocated";

    /// <summary>Settled.</summary>
    public const string Settled = "settled";

    /// <summary>Matured without being settled.</summary>
    public const string Expired = "expired";

    /// <summary>Cancelled before any settlement.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, PartiallyAllocated, Settled, Expired, Cancelled];
}
