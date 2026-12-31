// <copyright file="LocaleTranslationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The translation of a record in one locale.</summary>
/// <param name="Locale">The locale.</param>
/// <param name="Values">The texts by field.</param>
/// <param name="Filled">The translated fields.</param>
/// <param name="Total">The fields.</param>
/// <param name="Percent">The completeness.</param>
public sealed record LocaleTranslationDto(string Locale, IReadOnlyDictionary<string, string?> Values, int Filled, int Total, int Percent);
