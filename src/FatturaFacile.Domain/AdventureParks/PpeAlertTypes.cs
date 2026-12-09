// <copyright file="PpeAlertTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Kinds of the alerts of the equipment register.
/// </summary>
public static class PpeAlertTypes
{
    /// <summary>The lifespan ends within the warning window.</summary>
    public const string LifespanExpiring = "LIFESPAN_EXPIRING";

    /// <summary>The lifespan ran out.</summary>
    public const string LifespanExpired = "LIFESPAN_EXPIRED";

    /// <summary>The inspection is due within the warning window.</summary>
    public const string InspectionDueSoon = "INSPECTION_DUE_SOON";

    /// <summary>The inspection is overdue.</summary>
    public const string InspectionOverdue = "INSPECTION_OVERDUE";
}
