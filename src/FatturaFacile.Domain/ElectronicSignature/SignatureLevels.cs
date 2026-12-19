// <copyright file="SignatureLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The tiers of an electronic signature.</summary>
public static class SignatureLevels
{
    /// <summary>Simple electronic signature.</summary>
    public const string Fes = "FES";

    /// <summary>Advanced electronic signature.</summary>
    public const string Fea = "FEA";

    /// <summary>Qualified electronic signature.</summary>
    public const string Feq = "FEQ";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Fes, Fea, Feq];

    /// <summary>Gets the rank of a tier: the higher, the stronger.</summary>
    /// <param name="level">The tier.</param>
    /// <returns>The rank, 0 for an unknown tier.</returns>
    public static int Rank(string level) => level switch
    {
        Fes => 1,
        Fea => 2,
        Feq => 3,
        _ => 0,
    };

    /// <summary>Tells whether a tier is at least as strong as the required one.</summary>
    /// <param name="level">The tier that is offered.</param>
    /// <param name="required">The tier that is required.</param>
    /// <returns>True when the tier satisfies the requirement.</returns>
    public static bool Satisfies(string level, string required) => Rank(level) >= Rank(required);
}
