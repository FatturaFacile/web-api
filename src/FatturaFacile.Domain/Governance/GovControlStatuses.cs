// <copyright file="GovControlStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The states of a control and the changes allowed between them.</summary>
public static class GovControlStatuses
{
    /// <summary>Being designed.</summary>
    public const string Draft = "draft";

    /// <summary>In force and tested.</summary>
    public const string Active = "active";

    /// <summary>No longer in force.</summary>
    public const string Retired = "retired";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, Retired];

    /// <summary>Gets the allowed status changes: from => targets.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Transitions { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Draft] = [Active, Retired],
        [Active] = [Retired],
        [Retired] = [Active],
    };
}
