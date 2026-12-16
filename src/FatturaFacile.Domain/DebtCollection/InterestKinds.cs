// <copyright file="InterestKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The kinds of late-payment interest rate.</summary>
public static class InterestKinds
{
    /// <summary>The Swiss statutory rate (Art. 104 CO).</summary>
    public const string StatutoryCh = "statutory_ch";

    /// <summary>The Italian ECB reference rate plus 8 points (D.Lgs. 231/2002).</summary>
    public const string EcbIt = "ecb_it";

    /// <summary>The rate agreed in the contract.</summary>
    public const string Contractual = "contractual";

    /// <summary>Gets the kinds a rate period can be written with.</summary>
    public static IReadOnlyList<string> Writable { get; } = [StatutoryCh, EcbIt];

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [StatutoryCh, EcbIt, Contractual];

    /// <summary>Gets the kind of statutory rate of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns>The kind.</returns>
    public static string For(string jurisdiction) =>
        string.Equals(jurisdiction, DebtJurisdictions.Switzerland, StringComparison.Ordinal) ? StatutoryCh : EcbIt;
}
