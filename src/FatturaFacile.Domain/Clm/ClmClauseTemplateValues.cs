// <copyright file="ClmClauseTemplateValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The content of a clause template.
/// </summary>
/// <param name="Code">The code, unique per library.</param>
/// <param name="Category">The category, see <see cref="ClmClauseCategories"/>.</param>
/// <param name="Title">The title in the default language.</param>
/// <param name="TitleTranslations">The titles per locale as a JSON object, or null.</param>
/// <param name="Body">The clause text in the default language.</param>
/// <param name="BodyTranslations">The clause texts per locale as a JSON object, or null.</param>
/// <param name="IsOnerousArt1341">Whether the clause is onerous under Articles 1341 and 1342 of the Italian Civil Code.</param>
/// <param name="GoverningLaw">The governing law, see <see cref="ClmGoverningLaws"/>.</param>
/// <param name="IsActive">Whether the clause can be used in new contracts.</param>
/// <param name="SortOrder">The position in the library.</param>
public sealed record ClmClauseTemplateValues(
    string Code,
    string Category,
    string Title,
    string? TitleTranslations,
    string Body,
    string? BodyTranslations,
    bool IsOnerousArt1341,
    string GoverningLaw,
    bool IsActive,
    int SortOrder);
