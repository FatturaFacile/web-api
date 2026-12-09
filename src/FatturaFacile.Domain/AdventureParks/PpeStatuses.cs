// <copyright file="PpeStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Life-cycle statuses of an item of the EN 365 register.
/// </summary>
public static class PpeStatuses
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 30;

    /// <summary>In the park and ready to be handed out.</summary>
    public const string Available = "AVAILABLE";

    /// <summary>Out with a visitor.</summary>
    public const string InUse = "IN_USE";

    /// <summary>Waiting for maintenance.</summary>
    public const string MaintenanceRequired = "MAINTENANCE_REQUIRED";

    /// <summary>Blocked because the lifespan or the annual inspection ran out.</summary>
    public const string ExpiredBlocked = "EXPIRED_BLOCKED";

    /// <summary>Withdrawn for good.</summary>
    public const string Decommissioned = "DECOMMISSIONED";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Available, InUse, MaintenanceRequired, ExpiredBlocked, Decommissioned];
}
