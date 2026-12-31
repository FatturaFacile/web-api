// <copyright file="WorkflowUserList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows;

/// <summary>The comma separated user ids of a user list assignee.</summary>
public static class WorkflowUserList
{
    /// <summary>Reads the valid user ids.</summary>
    /// <param name="value">The assignee value.</param>
    /// <returns>The ids.</returns>
    public static IReadOnlyList<Guid> Parse(string? value)
    {
        var parts = (value ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return [.. parts.Select(v => Guid.TryParse(v, out var id) ? id : Guid.Empty).Where(id => id != Guid.Empty)];
    }
}
