// <copyright file="ClmClauseTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// A clause template as the API returns it (Laravel "ClmClauseTemplateResource"); the title and the body are in the language
/// of the request when a translation exists.
/// </summary>
/// <param name="Id">The template.</param>
/// <param name="TenantId">The company, or null for a global template.</param>
/// <param name="IsGlobal">Whether the template is global (read-only).</param>
/// <param name="Code">The code.</param>
/// <param name="Category">The category.</param>
/// <param name="Title">The localized title.</param>
/// <param name="TitleTranslations">The titles per locale.</param>
/// <param name="Body">The localized clause text.</param>
/// <param name="BodyTranslations">The clause texts per locale.</param>
/// <param name="IsOnerousArt1341">Whether the clause is onerous under Articles 1341 and 1342.</param>
/// <param name="GoverningLaw">The governing law.</param>
/// <param name="Version">The revision number.</param>
/// <param name="IsActive">Whether the template can be used in new contracts.</param>
/// <param name="SortOrder">The position in the library.</param>
public sealed record ClmClauseTemplateDto(
    Guid Id,
    Guid? TenantId,
    bool IsGlobal,
    string Code,
    string Category,
    string Title,
    IReadOnlyDictionary<string, string>? TitleTranslations,
    string Body,
    IReadOnlyDictionary<string, string>? BodyTranslations,
    [property: JsonPropertyName("is_onerous_art_1341")] bool IsOnerousArt1341,
    string GoverningLaw,
    int Version,
    bool IsActive,
    int SortOrder);
