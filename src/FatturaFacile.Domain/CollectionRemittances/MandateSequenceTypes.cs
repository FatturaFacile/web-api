// <copyright file="MandateSequenceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The sequence types of a direct debit.</summary>
public static class MandateSequenceTypes
{
    /// <summary>First collection.</summary>
    public const string First = "FRST";

    /// <summary>Recurring collection.</summary>
    public const string Recurring = "RCUR";

    /// <summary>One-off collection.</summary>
    public const string OneOff = "OOFF";

    /// <summary>Final collection.</summary>
    public const string Final = "FNAL";

    /// <summary>Gets every sequence type.</summary>
    public static IReadOnlyList<string> All { get; } = [First, Recurring, OneOff, Final];

    /// <summary>Tells whether a collection of the type is the last one of the mandate.</summary>
    /// <param name="type">The sequence type.</param>
    /// <returns>Whether the mandate closes.</returns>
    public static bool ClosesMandate(string type) => string.Equals(type, OneOff, StringComparison.Ordinal) || string.Equals(type, Final, StringComparison.Ordinal);
}
