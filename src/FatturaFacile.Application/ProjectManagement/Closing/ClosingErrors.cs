// <copyright file="ClosingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>The rule violations of the closure of a project.</summary>
public static class ClosingErrors
{
    /// <summary>The project is closed or cancelled already.</summary>
    /// <param name="number">The project number.</param>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static ConflictException AlreadyClosed(string number, string status) =>
        new("prj_closure_already_closed", $"Project {number} is {status}: it cannot be closed again.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status });

    /// <summary>The checks found blockers.</summary>
    /// <param name="messages">The messages of the blockers.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Blocked(IReadOnlyList<string> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);
        var text = string.Join(' ', messages);
        return new("prj_closure_blocked", "closure", text, new Dictionary<string, object?>(StringComparer.Ordinal) { ["blockers"] = text });
    }
}
