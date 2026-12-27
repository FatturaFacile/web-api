// <copyright file="ExportOverridesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Exports company texts (or the whole dictionary) as JSON, CSV or XLIFF.</summary>
/// <param name="Format">"json", "csv" or "xliff".</param>
/// <param name="Locale">Only one locale.</param>
/// <param name="Module">Only one module.</param>
/// <param name="Scope">"overrides" (default) or "all".</param>
/// <param name="XliffVersion">"1.2" (default) or "2.0".</param>
public sealed record ExportOverridesQuery(string? Format, string? Locale, string? Module, string? Scope, string? XliffVersion) : IRequest<TranslationFileDto>;
