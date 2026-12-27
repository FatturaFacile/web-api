// <copyright file="GovRiskStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The states of a risk and the changes allowed between them.</summary>
public static class GovRiskStatuses
{
    /// <summary>Registered, not yet assessed.</summary>
    public const string Identified = "identified";

    /// <summary>Scored and owned.</summary>
    public const string Assessed = "assessed";

    /// <summary>Being mitigated by controls.</summary>
    public const string Treating = "treating";

    /// <summary>Accepted by management.</summary>
    public const string Accepted = "accepted";

    /// <summary>No longer managed.</summary>
    public const string Closed = "closed";

    /// <summary>Gets the statuses of a risk that is still managed.</summary>
    public static IReadOnlyList<string> Live { get; } = [Identified, Assessed, Treating, Accepted];

    /// <summary>Gets the allowed status changes: from => targets.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Transitions { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Identified] = [Assessed, Closed],
        [Assessed] = [Treating, Accepted, Closed],
        [Treating] = [Assessed, Accepted, Closed],
        [Accepted] = [Treating, Closed],
        [Closed] = [Assessed],
    };
}
