// <copyright file="SddSchemes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The SEPA Direct Debit schemes.</summary>
public static class SddSchemes
{
    /// <summary>The consumer scheme.</summary>
    public const string Core = "CORE";

    /// <summary>The business scheme.</summary>
    public const string B2B = "B2B";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Core, B2B];
}
