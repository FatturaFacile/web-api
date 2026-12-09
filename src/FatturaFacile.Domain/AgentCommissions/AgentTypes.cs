// <copyright file="AgentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The contractual types of an agent.
/// </summary>
public static class AgentTypes
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 30;

    /// <summary>An agent who answers to the company.</summary>
    public const string Direct = "direct";

    /// <summary>An agent who works under another agent (the parent) and shares the commission with it.</summary>
    public const string SubAgent = "sub_agent";

    /// <summary>An agent with several principals.</summary>
    public const string MultiMandate = "multi_mandate";

    /// <summary>An agent with a single principal.</summary>
    public const string SingleMandate = "single_mandate";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Direct, SubAgent, MultiMandate, SingleMandate];
}
