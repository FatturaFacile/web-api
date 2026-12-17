// <copyright file="BudgetCommitmentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>Statuses of a commitment.</summary>
public static class BudgetCommitmentStatuses
{
    /// <summary>Still taking budget.</summary>
    public const string Open = "open";

    /// <summary>Fully consumed or taken over.</summary>
    public const string Closed = "closed";

    /// <summary>Cancelled.</summary>
    public const string Released = "released";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Closed, Released];
}
