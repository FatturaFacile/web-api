// <copyright file="GovFindingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The states of a finding and the changes allowed between them.</summary>
public static class GovFindingStatuses
{
    /// <summary>Raised.</summary>
    public const string Open = "open";

    /// <summary>Has live actions.</summary>
    public const string Remediation = "remediation";

    /// <summary>Every action is verified.</summary>
    public const string Resolved = "resolved";

    /// <summary>Closed after a final check.</summary>
    public const string Closed = "closed";

    /// <summary>Accepted by management.</summary>
    public const string RiskAccepted = "risk_accepted";

    /// <summary>Gets the statuses of a finding that still needs work.</summary>
    public static IReadOnlyList<string> StillOpen { get; } = [Open, Remediation, Resolved];

    /// <summary>Gets the allowed status changes: from => targets.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Transitions { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Open] = [Remediation, RiskAccepted],
        [Remediation] = [Resolved, RiskAccepted, Open],
        [Resolved] = [Closed, Remediation],
        [Closed] = [Open],
        [RiskAccepted] = [Open, Closed],
    };
}
