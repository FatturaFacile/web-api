// <copyright file="GovAuditPlanStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The states of an audit plan and the changes allowed between them.</summary>
public static class GovAuditPlanStatuses
{
    /// <summary>Being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>Committing the audits of the year.</summary>
    public const string Approved = "approved";

    /// <summary>Taking no more audits.</summary>
    public const string Closed = "closed";

    /// <summary>Gets the allowed status changes: from => targets.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Transitions { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Draft] = [Approved],
        [Approved] = [Closed],
        [Closed] = [],
    };
}
