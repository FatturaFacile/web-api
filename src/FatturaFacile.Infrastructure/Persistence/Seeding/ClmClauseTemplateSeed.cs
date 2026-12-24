// <copyright file="ClmClauseTemplateSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>One template of the embedded file "clm-clause-templates.json".</summary>
public sealed record ClmClauseTemplateSeed
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the governing law.</summary>
    public string GoverningLaw { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the clause is onerous under Articles 1341 and 1342 of the Italian Civil Code.</summary>
    public bool IsOnerousArt1341 { get; init; }

    /// <summary>Gets the position in the library.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the title in the default language.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the titles by language.</summary>
    public IReadOnlyDictionary<string, string?> TitleTranslations { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets the clause text in the default language.</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Gets the clause texts by language.</summary>
    public IReadOnlyDictionary<string, string?> BodyTranslations { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);
}
