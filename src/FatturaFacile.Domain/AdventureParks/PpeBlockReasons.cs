// <copyright file="PpeBlockReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Why an item cannot be handed out.
/// </summary>
public static class PpeBlockReasons
{
    /// <summary>The manufacturer lifespan ran out.</summary>
    public const string LifespanExpired = "LIFESPAN_EXPIRED";

    /// <summary>The annual EN 365 inspection is overdue.</summary>
    public const string InspectionOverdue = "INSPECTION_OVERDUE";

    /// <summary>The status is not available.</summary>
    public const string Status = "STATUS";
}
