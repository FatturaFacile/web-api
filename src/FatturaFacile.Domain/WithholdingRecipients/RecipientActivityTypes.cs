// <copyright file="RecipientActivityTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>Activities of non-resident performers working in Switzerland.</summary>
public static class RecipientActivityTypes
{
    /// <summary>Artist.</summary>
    public const string Artist = "artist";

    /// <summary>Athlete.</summary>
    public const string Athlete = "athlete";

    /// <summary>Speaker.</summary>
    public const string Speaker = "speaker";

    /// <summary>Gets all activities.</summary>
    public static IReadOnlyList<string> All { get; } = [Artist, Athlete, Speaker];
}
