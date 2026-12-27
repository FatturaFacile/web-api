// <copyright file="GovFindingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The states of a finding.</summary>
public static class GovFindingStatuses
{
    /// <summary>Raised.</summary>
    public const string Open = "open";

    /// <summary>Has live actions.</summary>
    public const string Remediation = "remediation";

    /// <summary>Every action is verified.</summary>
    public const string Resolved = "resolved";

    /// <summary>Gets the statuses of a finding that still needs work.</summary>
    public static IReadOnlyList<string> StillOpen { get; } = [Open, Remediation, Resolved];
}
