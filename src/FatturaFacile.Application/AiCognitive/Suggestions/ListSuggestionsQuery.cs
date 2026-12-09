// <copyright file="ListSuggestionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// The Cognitive Review Workbench queue: the open suggestions (pending and failed) with the most urgent first, or, with a status,
/// the suggestions of that status (Laravel "GetAiWorkbenchQueueQuery"). Grid protocol for paging, sorting and filtering.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to list; without one only the open ones.</param>
/// <param name="Kind">The kind to list.</param>
/// <param name="Priority">The priority to list.</param>
public sealed record ListSuggestionsQuery(GridRequest Grid, string? Status, string? Kind, string? Priority) : IQuery<SuggestionPage>;
