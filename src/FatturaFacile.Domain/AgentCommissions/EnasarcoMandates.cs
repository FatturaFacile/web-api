// <copyright file="EnasarcoMandates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The Enasarco mandate of an agent: it selects the yearly ceiling.
/// </summary>
public static class EnasarcoMandates
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 10;

    /// <summary>A single principal.</summary>
    public const string SingleMandate = "single";

    /// <summary>Several principals.</summary>
    public const string Multi = "multi";

    /// <summary>Gets every mandate.</summary>
    public static IReadOnlyList<string> All { get; } = [SingleMandate, Multi];
}
