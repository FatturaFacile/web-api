// <copyright file="ExpenseViolations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Reads and writes the violations stored on an expense line.</summary>
public static class ExpenseViolations
{
    /// <summary>Builds a violation from its code, severity and parameters.</summary>
    /// <param name="code">The code.</param>
    /// <param name="severity">The severity.</param>
    /// <param name="values">The name and value of every parameter.</param>
    /// <returns>The violation.</returns>
    public static ExpenseViolation Create(string code, string severity, params (string Key, string Value)[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return new ExpenseViolation(code, severity, values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal));
    }

    /// <summary>Reads the violations of a line.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The violations; none when nothing is stored or the text cannot be read.</returns>
    public static IReadOnlyList<ExpenseViolation> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<ExpenseViolation>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Writes the violations of a line.</summary>
    /// <param name="violations">The violations.</param>
    /// <returns>The JSON, or null when there is none.</returns>
    public static string? Serialize(IReadOnlyList<ExpenseViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(violations);
        return violations.Count == 0 ? null : JsonSerializer.Serialize(violations);
    }

    /// <summary>Tells whether a line has a violation that stops the submission.</summary>
    /// <param name="line">The line.</param>
    /// <returns>True when a violation is blocking.</returns>
    public static bool HasBlocking(ExpenseLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return Parse(line.PolicyViolationsJson).Any(v => string.Equals(v.Severity, ExpenseSeverities.Blocking, StringComparison.Ordinal));
    }
}
