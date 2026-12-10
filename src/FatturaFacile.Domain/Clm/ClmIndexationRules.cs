// <copyright file="ClmIndexationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The price indexation rules of a CLM contract.
/// </summary>
public static class ClmIndexationRules
{
    /// <summary>The value "None".</summary>
    public const string None = "None";

    /// <summary>The value "CH_LIK".</summary>
    public const string SwissLik = "CH_LIK";

    /// <summary>The value "IT_ISTAT_FOI".</summary>
    public const string IstatFoi = "IT_ISTAT_FOI";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [None, SwissLik, IstatFoi];
}
