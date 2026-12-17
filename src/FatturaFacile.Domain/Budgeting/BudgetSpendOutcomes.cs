// <copyright file="BudgetSpendOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>Outcomes of a spend control.</summary>
public static class BudgetSpendOutcomes
{
    /// <summary>Inside the budget or not controlled.</summary>
    public const string Ok = "ok";

    /// <summary>Over the budget, allowed.</summary>
    public const string Warning = "warning";

    /// <summary>Over the budget, lifted by an approved override.</summary>
    public const string Overridden = "overridden";

    /// <summary>Over the budget, refused.</summary>
    public const string Blocked = "blocked";

    /// <summary>Gets the outcomes that are logged.</summary>
    public static IReadOnlyList<string> Logged { get; } = [Warning, Blocked, Overridden];
}
