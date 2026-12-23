// <copyright file="CustomsTransitDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The common transit document: T1 for non-Union goods, T2 for Union goods.</summary>
public static class CustomsTransitDocumentTypes
{
    /// <summary>Not in transit.</summary>
    public const string None = "none";

    /// <summary>Non-Union goods.</summary>
    public const string T1 = "T1";

    /// <summary>Union goods.</summary>
    public const string T2 = "T2";

    /// <summary>Gets every document type.</summary>
    public static IReadOnlyList<string> All { get; } = [None, T1, T2];
}
