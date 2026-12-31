// <copyright file="Art36RegimeTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>The regimes of art. 36 DPR 633/72, identical to the Laravel enum values.</summary>
public static class Art36RegimeTypes
{
    /// <summary>Separation required by paragraphs 2 to 4.</summary>
    public const string Mandatory = "Mandatory_Art36_Co2_4";

    /// <summary>Separation chosen under paragraph 3.</summary>
    public const string Optional = "Optional_Art36_Co3";

    /// <summary>Gets every regime.</summary>
    public static IReadOnlyList<string> All { get; } = [Mandatory, Optional];
}
