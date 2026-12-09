// <copyright file="EntryRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The role of a ledger entry: the agent of the sale or the parent of that agent.
/// </summary>
public static class EntryRoles
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>The commission of the agent that made the sale.</summary>
    public const string Primary = "primary";

    /// <summary>The commission of the parent agent on the sale of a sub-agent.</summary>
    public const string ParentOverride = "parent_override";

    /// <summary>Gets every role.</summary>
    public static IReadOnlyList<string> All { get; } = [Primary, ParentOverride];
}
