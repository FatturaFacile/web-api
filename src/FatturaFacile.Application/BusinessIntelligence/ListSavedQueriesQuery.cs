// <copyright file="ListSavedQueriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lists the saved queries the caller can open.</summary>
/// <param name="Grid">Paging, sorting and filtering.</param>
/// <param name="Dataset">An optional dataset.</param>
/// <param name="Search">An optional part of the name.</param>
public sealed record ListSavedQueriesQuery(GridRequest Grid, string? Dataset, string? Search) : IQuery<GridResult<SavedQueryDto>>;
