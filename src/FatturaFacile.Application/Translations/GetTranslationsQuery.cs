// <copyright file="GetTranslationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Translations;

/// <summary>
/// Reads the translations of a locale for the backend-driven i18n of the clients.
/// </summary>
/// <param name="Locale">The locale, one of "it-CH", "de-CH", "fr-CH", "en", "it-IT".</param>
/// <param name="Group">The group, or <see langword="null"/> for every group.</param>
public sealed record GetTranslationsQuery(string Locale, string? Group) : IQuery<TranslationBundleDto>;
