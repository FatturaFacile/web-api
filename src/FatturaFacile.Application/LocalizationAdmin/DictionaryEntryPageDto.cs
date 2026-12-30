// <copyright file="DictionaryEntryPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A page of the dictionary explorer.</summary>
/// <param name="Rows">The keys.</param>
/// <param name="Total">The number of matching keys.</param>
/// <param name="CurrentPage">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="LastPage">The last page.</param>
/// <param name="Modules">The modules of the dictionary.</param>
/// <param name="Locales">The locales of the customizer.</param>
public sealed record DictionaryEntryPageDto(IReadOnlyList<DictionaryEntryDto> Rows, int Total, int CurrentPage, int PerPage, int LastPage, IReadOnlyList<string> Modules, IReadOnlyList<string> Locales);
