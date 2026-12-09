// <copyright file="SplitModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// How the commission of a parent agent is derived from the sales of its sub-agent.
/// </summary>
public static class SplitModes
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 30;

    /// <summary>The parent earns an additional rate on top of the commission of the sub-agent.</summary>
    public const string AdditionalRate = "additional_rate";

    /// <summary>The parent keeps a share of the commission of the sub-agent.</summary>
    public const string ShareOfCommission = "share_of_commission";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [AdditionalRate, ShareOfCommission];
}
