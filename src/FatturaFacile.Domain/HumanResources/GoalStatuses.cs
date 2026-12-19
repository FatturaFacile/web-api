// <copyright file="GoalStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a goal.</summary>
public static class GoalStatuses
{
    /// <summary>The goal is being drafted.</summary>
    public const string Draft = "draft";

    /// <summary>The goal is being pursued.</summary>
    public const string Active = "active";

    /// <summary>The goal is reached or its cycle closed on it.</summary>
    public const string Completed = "completed";

    /// <summary>The goal is dropped.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, Completed, Cancelled];
}
