// <copyright file="BudgetVersionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The steps of the approval of a budget version.</summary>
public static class BudgetVersionStatuses
{
    /// <summary>Being prepared: the only status that takes changes.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting for approval.</summary>
    public const string Submitted = "submitted";

    /// <summary>Approved.</summary>
    public const string Approved = "approved";

    /// <summary>Immutable.</summary>
    public const string Locked = "locked";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Submitted, Approved, Locked];
}
