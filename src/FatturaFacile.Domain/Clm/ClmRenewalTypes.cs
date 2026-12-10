// <copyright file="ClmRenewalTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The renewal types of a CLM contract.
/// </summary>
public static class ClmRenewalTypes
{
    /// <summary>The value "FixedTerm".</summary>
    public const string FixedTerm = "FixedTerm";

    /// <summary>The value "AutoRenewEvergreen".</summary>
    public const string AutoRenewEvergreen = "AutoRenewEvergreen";

    /// <summary>The value "Perpetual".</summary>
    public const string Perpetual = "Perpetual";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [FixedTerm, AutoRenewEvergreen, Perpetual];
}
