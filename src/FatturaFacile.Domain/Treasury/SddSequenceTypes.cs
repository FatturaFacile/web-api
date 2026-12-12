// <copyright file="SddSequenceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The sequence type ("SeqTp") of a collection.</summary>
public static class SddSequenceTypes
{
    /// <summary>The first collection.</summary>
    public const string First = "FRST";

    /// <summary>A following collection.</summary>
    public const string Recurrent = "RCUR";

    /// <summary>The final collection.</summary>
    public const string Final = "FNAL";

    /// <summary>A single collection.</summary>
    public const string OneOff = "OOFF";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [First, Recurrent, Final, OneOff];
}
