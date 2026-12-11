// <copyright file="ContractSignatureOrderModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// How the signers of a request sign: one after the other or in any order.
/// </summary>
public static class ContractSignatureOrderModes
{
    /// <summary>The signers sign in the order of their position.</summary>
    public const string Sequential = "sequential";

    /// <summary>The signers sign in any order.</summary>
    public const string Parallel = "parallel";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [Sequential, Parallel];
}
