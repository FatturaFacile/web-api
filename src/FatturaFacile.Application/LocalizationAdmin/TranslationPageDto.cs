// <copyright file="TranslationPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A page of the translation editor.</summary>
/// <param name="Rows">The rows.</param>
/// <param name="Total">The matching rows.</param>
/// <param name="CurrentPage">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="LastPage">The last page.</param>
/// <param name="MissingCount">The keys without a text in the locale.</param>
/// <param name="Groups">The groups.</param>
public sealed record TranslationPageDto(IReadOnlyList<TranslationRowDto> Rows, int Total, int CurrentPage, int PerPage, int LastPage, int MissingCount, IReadOnlyList<string> Groups);
