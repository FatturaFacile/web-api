// <copyright file="ExportTranslationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Exports the effective texts of some locales.</summary>
/// <param name="Locales">The locales.</param>
/// <param name="Format">"xlsx" (default) or "csv".</param>
public sealed record ExportTranslationsQuery(IReadOnlyList<string> Locales, string? Format) : IRequest<TranslationFileDto>;
