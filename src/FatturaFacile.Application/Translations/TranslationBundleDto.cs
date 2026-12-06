// <copyright file="TranslationBundleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Translations;

/// <summary>
/// The translations served to a client for one locale.
/// </summary>
/// <param name="Locale">The locale.</param>
/// <param name="Group">The group, or <see langword="null"/> for every group.</param>
/// <param name="Translations">The translated texts keyed by "group.key".</param>
public sealed record TranslationBundleDto(string Locale, string? Group, IReadOnlyDictionary<string, string> Translations);
