// <copyright file="SodDutySet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The duties of a membership.</summary>
/// <param name="Duties">The duties held one by one.</param>
/// <param name="Patterns">The wildcard grants ("*" or "module.*").</param>
/// <param name="Denied">The denied duties or modules.</param>
public sealed record SodDutySet(IReadOnlySet<string> Duties, IReadOnlyList<string> Patterns, IReadOnlyList<string> Denied)
{
    /// <summary>Tells whether a duty is held; "module.*" asks for any duty of the module.</summary>
    /// <param name="duty">The duty.</param>
    /// <returns>True when held and not denied.</returns>
    public bool Holds(string duty)
    {
        ArgumentNullException.ThrowIfNull(duty);
        var denied = Denied.Any(d => string.Equals(duty, d, StringComparison.Ordinal) || duty.StartsWith(d + ".", StringComparison.Ordinal));
        return !denied && (Duties.Contains(duty) || HoldsAny(duty) || Patterns.Any(p => string.Equals(p, "*", StringComparison.Ordinal) || duty.StartsWith(p[..^1], StringComparison.Ordinal)));
    }

    private bool HoldsAny(string duty) => duty.EndsWith(".*", StringComparison.Ordinal) && Duties.Any(d => d.StartsWith(duty[..^1], StringComparison.Ordinal));
}
