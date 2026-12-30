// <copyright file="RecordTranslationsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The translations of a master data record.</summary>
/// <param name="Resource">The resource.</param>
/// <param name="Id">The record.</param>
/// <param name="Fields">The translatable fields.</param>
/// <param name="ActiveLocales">The active locales of the company.</param>
/// <param name="Locales">The translation per locale.</param>
/// <param name="Percent">The overall completeness.</param>
public sealed record RecordTranslationsDto(string Resource, Guid Id, IReadOnlyList<string> Fields, IReadOnlyList<string> ActiveLocales, IReadOnlyList<LocaleTranslationDto> Locales, int Percent);
