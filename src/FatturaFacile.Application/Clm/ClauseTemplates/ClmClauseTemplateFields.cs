// <copyright file="ClmClauseTemplateFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// The fields a clause template is created or changed with. A field that was not sent keeps its value on a change.
/// </summary>
public abstract record ClmClauseTemplateFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the title in the default language.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the titles per locale.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> TitleTranslations { get; init; }

    /// <summary>Gets the clause text in the default language.</summary>
    public Optional<string?> Body { get; init; }

    /// <summary>Gets the clause texts per locale.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> BodyTranslations { get; init; }

    /// <summary>Gets a value indicating whether the clause is onerous under Articles 1341 and 1342.</summary>
    public Optional<bool?> IsOnerousArt1341 { get; init; }

    /// <summary>Gets the governing law.</summary>
    public Optional<string?> GoverningLaw { get; init; }

    /// <summary>Gets a value indicating whether the template can be used in new contracts.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the position in the library.</summary>
    public Optional<int?> SortOrder { get; init; }
}
