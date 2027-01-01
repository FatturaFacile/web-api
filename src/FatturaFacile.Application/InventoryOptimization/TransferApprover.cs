// <copyright file="TransferApprover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The transfer approver.</summary>
/// <param name="suggestions">The suggestions.</param>
/// <param name="orders">The orders.</param>
/// <param name="lines">The lines.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="data">The data.</param>
/// <param name="sequence">The sequence.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected dependencies.")]
public sealed class TransferApprover(
    IRepository<TransferSuggestion> suggestions,
    IRepository<TransferOrder> orders,
    IRepository<TransferOrderLine> lines,
    IRepository<Warehouse> warehouses,
    OptimizationData data,
    IDocumentSequence sequence,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>The not pending.</summary>
    public const string NotPending = "transfer_not_pending";

    /// <summary>The insufficient stock.</summary>
    public const string InsufficientStock = "source_stock_insufficient";

    /// <summary>The unknown warehouse.</summary>
    public const string UnknownWarehouse = "warehouse_unknown";

    /// <summary>Runs the approve async operation.</summary>
    /// <param name="candidates">The candidates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<TransferFailureDto>> ApproveAsync(IReadOnlyList<TransferSuggestion> candidates, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        return ApproveEachAsync(candidates, cancellationToken);
    }

    private async Task<string?> RefusalAsync(TransferSuggestion suggestion, Dictionary<Guid, Warehouse> known, decimal alreadyTaken, CancellationToken cancellationToken)
    {
        if (!string.Equals(suggestion.Status, OptimizationVocabulary.TransferPending, StringComparison.Ordinal))
        {
            return NotPending;
        }

        if (!known.ContainsKey(suggestion.SourceWarehouseId) || !known.ContainsKey(suggestion.DestinationWarehouseId))
        {
            return UnknownWarehouse;
        }

        // The excess was measured at the last recalculation: the stock may have moved since.
        var available = await data.AvailableInWarehouseAsync(suggestion.StockItemId, suggestion.SourceWarehouseId, cancellationToken).ConfigureAwait(false);
        return available - alreadyTaken < suggestion.SuggestedQty ? InsufficientStock : null;
    }

    private async Task CreateOrderAsync(Warehouse source, Guid destinationId, IReadOnlyList<TransferSuggestion> route, CancellationToken cancellationToken)
    {
        var number = (await sequence.NextAsync(DocumentTypes.InventoryTransferOrder, clock.UtcNow.Year, cancellationToken).ConfigureAwait(false)).Number;
        var order = new TransferOrder(number, source.Id, destinationId, TransferOrder.InterWarehouse);
        order.AssignCompany(source.CompanyId);
        order.Request(requestedDate: null, "Inventory optimization", isInterCompany: false);
        order.Approve(currentUser.UserId, clock.UtcNow);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        foreach (var item in route.GroupBy(s => s.StockItemId))
        {
            var line = new TransferOrderLine(order.Id, item.Key, lotId: null, item.Sum(s => s.SuggestedQty));
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        foreach (var suggestion in route)
        {
            suggestion.Status = OptimizationVocabulary.TransferApproved;
            suggestion.GeneratedTransferOrderId = order.Id;
            suggestion.GeneratedTransferNumber = number;
            suggestion.ApprovedBy = currentUser.UserId;
            suggestion.ApprovedAt = clock.UtcNow;
            suggestions.Update(suggestion);
        }
    }

    private async Task<IReadOnlyList<TransferFailureDto>> ApproveEachAsync(IReadOnlyList<TransferSuggestion> candidates, CancellationToken cancellationToken)
    {
        var failed = new List<TransferFailureDto>();
        var accepted = new List<TransferSuggestion>();
        var reserved = new Dictionary<(Guid Item, Guid Warehouse), decimal>();
        var known = (await warehouses.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id);
        foreach (var suggestion in candidates)
        {
            var key = (suggestion.StockItemId, suggestion.SourceWarehouseId);
            var reason = await RefusalAsync(suggestion, known, reserved.GetValueOrDefault(key), cancellationToken).ConfigureAwait(false);
            if (reason is not null)
            {
                failed.Add(new TransferFailureDto(suggestion.Id, reason));
                continue;
            }

            reserved[key] = reserved.GetValueOrDefault(key) + suggestion.SuggestedQty;
            accepted.Add(suggestion);
        }

        foreach (var route in accepted.GroupBy(s => (s.SourceWarehouseId, s.DestinationWarehouseId)))
        {
            await CreateOrderAsync(known[route.Key.SourceWarehouseId], route.Key.DestinationWarehouseId, [.. route], cancellationToken).ConfigureAwait(false);
        }

        return failed;
    }
}
