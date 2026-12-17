// <copyright file="BudgetSpendModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>Modes of a spend rule, from the most lenient.</summary>
public static class BudgetSpendModes
{
    /// <summary>No control.</summary>
    public const string Allow = "allow";

    /// <summary>Allowed with a warning.</summary>
    public const string Warning = "warning";

    /// <summary>Blocked unless an override covers the excess.</summary>
    public const string HardBlock = "hard_block";

    /// <summary>Gets every mode, ordered by strictness.</summary>
    public static IReadOnlyList<string> All { get; } = [Allow, Warning, HardBlock];
}
