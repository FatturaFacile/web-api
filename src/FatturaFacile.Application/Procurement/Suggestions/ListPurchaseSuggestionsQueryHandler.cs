// <copyright file="ListPurchaseSuggestionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Handles <see cref="ListPurchaseSuggestionsQuery"/> (Laravel "PurchaseSuggestionController::index").
/// </summary>
/// <param name="suggestions">The purchase suggestions.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListPurchaseSuggestionsQueryHandler(IRepository<PurchaseSuggestion> suggestions, IGridQuery gridQuery)
    : IRequestHandler<ListPurchaseSuggestionsQuery, GridResult<PurchaseSuggestionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PurchaseSuggestionDto>> Handle(ListPurchaseSuggestionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PurchaseSuggestionDto>> HandleCoreAsync(ListPurchaseSuggestionsQuery request, CancellationToken cancellationToken)
    {
        var query = suggestions.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(s => s.Status == status);
        }

        var ordered = query.OrderBy(s => s.RequiredByDate == null).ThenBy(s => s.RequiredByDate).ThenBy(s => s.Id);
        var page = await gridQuery.ExecuteAsync(ordered, PurchaseSuggestionListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(PurchaseSuggestionPresenter.Map);
    }
}
