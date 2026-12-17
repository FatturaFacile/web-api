// <copyright file="BudgetOverrideScopes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>What an override covers.</summary>
public static class BudgetOverrideScopes
{
    /// <summary>One document.</summary>
    public const string Document = "document";

    /// <summary>A temporary allowance of an account, cost center or project.</summary>
    public const string Allowance = "allowance";

    /// <summary>Gets every scope.</summary>
    public static IReadOnlyList<string> All { get; } = [Document, Allowance];
}
