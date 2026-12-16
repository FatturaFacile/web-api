// <copyright file="AllocationRunStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>The life cycle of an allocation run.</summary>
public static class AllocationRunStatuses
{
    /// <summary>A draft.</summary>
    public const string Draft = "DRAFT";

    /// <summary>A simulation.</summary>
    public const string Simulated = "SIMULATED";

    /// <summary>The closed period.</summary>
    public const string Closed = "CLOSED";

    /// <summary>A closed period already exported.</summary>
    public const string Exported = "EXPORTED";
}
