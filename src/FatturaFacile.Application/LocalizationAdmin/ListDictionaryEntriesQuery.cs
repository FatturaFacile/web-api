// <copyright file="ListDictionaryEntriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The keys of the dictionary with the locales side by side.</summary>
/// <param name="Search">A text searched in keys and texts.</param>
/// <param name="Key">An exact key.</param>
/// <param name="ModuleScope">A module.</param>
/// <param name="Locale">Only one locale.</param>
/// <param name="OverriddenOnly">Only changed keys.</param>
/// <param name="FiscalProtected">Only protected keys.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListDictionaryEntriesQuery(
    string? Search,
    string? Key,
    string? ModuleScope,
    string? Locale,
    bool OverriddenOnly,
    bool FiscalProtected,
    int Page = 1,
    int PerPage = 50) : IRequest<DictionaryEntryPageDto>;
