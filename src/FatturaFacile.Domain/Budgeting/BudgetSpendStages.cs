// <copyright file="BudgetSpendStages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>Stages of a document at which the budget is controlled.</summary>
public static class BudgetSpendStages
{
    /// <summary>Creation.</summary>
    public const string Create = "create";

    /// <summary>Submission.</summary>
    public const string Submit = "submit";

    /// <summary>Approval.</summary>
    public const string Approve = "approve";

    /// <summary>Gets every stage.</summary>
    public static IReadOnlyList<string> All { get; } = [Create, Submit, Approve];
}
