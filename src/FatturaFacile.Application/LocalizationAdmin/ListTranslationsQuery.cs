// <copyright file="ListTranslationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Lists the dictionary of one locale.</summary>
/// <param name="Locale">The locale.</param>
/// <param name="Group">The group filter.</param>
/// <param name="Missing">Only the keys without a text.</param>
/// <param name="Search">A text searched in keys and values.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, 1 to 200.</param>
public sealed record ListTranslationsQuery(string? Locale, string? Group, bool Missing, string? Search, int Page, int PerPage) : IRequest<TranslationPageDto>;
