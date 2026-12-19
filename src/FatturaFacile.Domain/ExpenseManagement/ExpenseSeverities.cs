// <copyright file="ExpenseSeverities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The severity of a policy violation.</summary>
public static class ExpenseSeverities
{
    /// <summary>The line can be submitted.</summary>
    public const string Warning = "warning";

    /// <summary>The line stops the submission of the report.</summary>
    public const string Blocking = "blocking";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Warning, Blocking];
}
