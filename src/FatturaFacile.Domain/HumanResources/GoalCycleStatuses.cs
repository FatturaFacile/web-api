// <copyright file="GoalCycleStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a goal cycle.</summary>
public static class GoalCycleStatuses
{
    /// <summary>The cycle is being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>The cycle is running.</summary>
    public const string Active = "active";

    /// <summary>The cycle is closed: its goals are frozen.</summary>
    public const string Closed = "closed";

    /// <summary>Gets the statuses a cycle can be saved with (a cycle is closed by its own action).</summary>
    public static IReadOnlyList<string> Writable { get; } = [Draft, Active];
}
