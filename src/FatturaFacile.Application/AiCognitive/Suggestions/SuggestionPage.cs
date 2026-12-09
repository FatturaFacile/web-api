// <copyright file="SuggestionPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// The answer of the workbench queue: the page of suggestions (or the distinct values of a column) and the count of the open items
/// by kind, for the filter chips.
/// </summary>
/// <param name="Result">The grid result.</param>
/// <param name="OpenByKind">The open suggestions of every kind that has some.</param>
public sealed record SuggestionPage(GridResult<SuggestionDto> Result, IReadOnlyDictionary<string, int> OpenByKind);
