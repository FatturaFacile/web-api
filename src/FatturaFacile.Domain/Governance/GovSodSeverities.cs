// <copyright file="GovSodSeverities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>What a segregation of duties rule does when it is broken.</summary>
public static class GovSodSeverities
{
    /// <summary>The conflict is allowed and recorded.</summary>
    public const string Warn = "warn";

    /// <summary>The assignment or the approval is refused.</summary>
    public const string Block = "block";

    /// <summary>Gets every severity.</summary>
    public static IReadOnlyList<string> All { get; } = [Warn, Block];
}
