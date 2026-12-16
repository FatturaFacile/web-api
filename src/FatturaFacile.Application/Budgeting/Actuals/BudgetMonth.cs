// <copyright file="BudgetMonth.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>The "yyyy-MM" format of a calendar month.</summary>
public static partial class BudgetMonth
{
    [GeneratedRegex(@"^\d{4}-(0[1-9]|1[0-2])\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 100)]
    private static partial Regex Pattern { get; }

    /// <summary>Whether the text is a month.</summary>
    /// <param name="value">The text.</param>
    /// <returns>True when it is.</returns>
    public static bool IsValid(string? value) => value is not null && Pattern.IsMatch(value);
}
