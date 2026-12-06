// <copyright file="ListPurchaseSuggestionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Lists the purchase suggestions, the earliest required day first ("GET /procurement/purchase-suggestions").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Keeps the suggestions in one status.</param>
public sealed record ListPurchaseSuggestionsQuery(GridRequest Grid, string? Status) : IQuery<GridResult<PurchaseSuggestionDto>>;
