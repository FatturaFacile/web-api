// <copyright file="RosterStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ShiftPlanning;

/// <summary>The life cycle of a roster period: managers edit a draft, a published roster is visible to the employees, a locked roster is frozen.</summary>
public static class RosterStatuses
{
    /// <summary>The roster is being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>The employees see the roster; open shifts can be claimed and shifts swapped.</summary>
    public const string Published = "published";

    /// <summary>The frozen baseline handed to payroll.</summary>
    public const string Locked = "locked";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Published, Locked];

    /// <summary>Gets the statuses in which the employees see the roster.</summary>
    public static IReadOnlyList<string> VisibleToEmployees { get; } = [Published, Locked];
}
