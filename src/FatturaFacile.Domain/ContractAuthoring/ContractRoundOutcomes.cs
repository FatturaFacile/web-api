// <copyright file="ContractRoundOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// How a negotiation round can end.
/// </summary>
public static class ContractRoundOutcomes
{
    /// <summary>The value "agreed".</summary>
    public const string Agreed = "agreed";

    /// <summary>The value "countered".</summary>
    public const string Countered = "countered";

    /// <summary>The value "rejected".</summary>
    public const string Rejected = "rejected";

    /// <summary>The value "withdrawn".</summary>
    public const string Withdrawn = "withdrawn";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Agreed, Countered, Rejected, Withdrawn];
}
