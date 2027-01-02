// <copyright file="CrmAutomationConditions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Stores the exit conditions of a sequence.</summary>
public static class CrmAutomationConditions
{
    /// <summary>Reads the stored conditions.</summary>
    /// <param name="stored">The stored text.</param>
    /// <returns>The conditions.</returns>
    public static IReadOnlyList<string> Split(string? stored) =>
        (stored ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>Writes the conditions.</summary>
    /// <param name="conditions">The conditions.</param>
    /// <returns>The stored text.</returns>
    public static string Join(IEnumerable<string> conditions) => string.Join(',', conditions.Distinct(StringComparer.Ordinal));
}
