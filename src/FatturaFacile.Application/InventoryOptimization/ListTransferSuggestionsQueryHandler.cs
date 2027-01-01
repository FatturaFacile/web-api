// <copyright file="ListTransferSuggestionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list transfer suggestions query handler.</summary>
/// <param name="suggestions">The suggestions.</param>
/// <param name="orders">The orders.</param>
/// <param name="names">The names.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListTransferSuggestionsQueryHandler(
    IRepository<TransferSuggestion> suggestions,
    IRepository<TransferOrder> orders,
    WarehouseNames names,
    IUnitOfWork unitOfWork) : IRequestHandler<ListTransferSuggestionsQuery, GridPagedResult<TransferSuggestionDto>>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<GridPagedResult<TransferSuggestionDto>> Handle(ListTransferSuggestionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int Rank(string status) => status switch
    {
        OptimizationVocabulary.TransferPending => 0,
        OptimizationVocabulary.TransferApproved => 1,
        _ => 2,
    };

    private async Task<GridPagedResult<TransferSuggestionDto>> HandleCoreAsync(ListTransferSuggestionsQuery request, CancellationToken cancellationToken)
    {
        await SyncExecutedAsync(cancellationToken).ConfigureAwait(false);
        var warehouse = request.WarehouseId;
        var rows = await suggestions
            .ListAsync(s => warehouse == null || s.SourceWarehouseId == warehouse || s.DestinationWarehouseId == warehouse, cancellationToken)
            .ConfigureAwait(false);
        var warehouses = await names.LoadAsync(cancellationToken).ConfigureAwait(false);
        var filtered = rows
            .Where(s => request.Status is null || string.Equals(s.Status, request.Status, StringComparison.Ordinal))
            .Where(s => OptimizationViews.Matches(s.ItemSku, s.ItemName, request.Search))
            .OrderBy(s => Rank(s.Status))
            .ThenByDescending(s => s.EstimatedPoSavings)
            .ThenBy(s => s.Id)
            .Select(s => OptimizationViews.Transfer(s, warehouses))
            .ToList();
        return OptimizationPaging.Of<TransferSuggestionDto>(filtered, request.Page, request.PerPage);
    }

    // A suggestion is executed once the transfer order it generated has been received.
    private async Task SyncExecutedAsync(CancellationToken cancellationToken)
    {
        var approved = await suggestions
            .ListAsync(s => s.Status == OptimizationVocabulary.TransferApproved && s.GeneratedTransferOrderId != null, cancellationToken)
            .ConfigureAwait(false);
        if (approved.Count == 0)
        {
            return;
        }

        var ids = approved.Select(s => s.GeneratedTransferOrderId!.Value).Distinct().ToArray();
        var done = (await orders.ListAsync(o => ids.Contains(o.Id) && (o.Status == TransferOrder.Received || o.Status == TransferOrder.Closed), cancellationToken).ConfigureAwait(false))
            .Select(o => o.Id)
            .ToHashSet();
        foreach (var suggestion in approved.Where(s => done.Contains(s.GeneratedTransferOrderId!.Value)))
        {
            suggestion.Status = OptimizationVocabulary.TransferExecuted;
            suggestions.Update(suggestion);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
