// <copyright file="GovernanceStatusMachine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>Checks a change of status against the transitions of a record.</summary>
public static class GovernanceStatusMachine
{
    /// <summary>Refuses unknown targets and targets that the current status cannot reach.</summary>
    /// <param name="transitions">From => targets.</param>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The status is unknown or unreachable.</exception>
    public static void EnsureAllowed(IReadOnlyDictionary<string, IReadOnlyList<string>> transitions, string from, string to)
    {
        ArgumentNullException.ThrowIfNull(transitions);
        if (!transitions.ContainsKey(to))
        {
            throw GovernanceErrors.UnknownStatus(to);
        }

        var allowed = transitions.GetValueOrDefault(from) ?? [];
        if (!allowed.Contains(to, StringComparer.Ordinal))
        {
            throw GovernanceErrors.StatusNotAllowed(from, to, allowed);
        }
    }
}
