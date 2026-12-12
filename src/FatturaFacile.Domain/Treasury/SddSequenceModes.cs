// <copyright file="SddSequenceModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>How often a mandate is collected.</summary>
public static class SddSequenceModes
{
    /// <summary>Collected repeatedly.</summary>
    public const string Recurrent = "RECURRENT";

    /// <summary>Collected once.</summary>
    public const string OneOff = "ONE_OFF";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Recurrent, OneOff];
}
