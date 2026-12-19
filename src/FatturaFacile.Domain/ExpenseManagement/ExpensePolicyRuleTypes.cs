// <copyright file="ExpensePolicyRuleTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The kinds of limit a policy rule sets.</summary>
public static class ExpensePolicyRuleTypes
{
    /// <summary>A cap on a single line.</summary>
    public const string MaxPerItem = "max_per_item";

    /// <summary>A cap on what an employee spends in a day.</summary>
    public const string MaxPerDay = "max_per_day";
}
