// <copyright file="ListTransferSuggestionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list transfer suggestions query.</summary>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="Status">The status.</param>
/// <param name="Search">The search.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListTransferSuggestionsQuery(Guid? WarehouseId, string? Status, string? Search, int? Page, int? PerPage)
    : ICommand<GridPagedResult<TransferSuggestionDto>>, ITransactionalRequest;
