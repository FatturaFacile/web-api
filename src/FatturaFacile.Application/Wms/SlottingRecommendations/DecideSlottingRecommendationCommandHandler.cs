// <copyright file="DecideSlottingRecommendationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Handles <see cref="DecideSlottingRecommendationCommand"/> (Laravel "SlottingService::accept" and "reject"): accepting creates a move
/// task for everything the item still has in the source bin, rejecting only records the decision.
/// </summary>
/// <param name="recommendations">The slotting recommendations.</param>
/// <param name="tasks">The WMS tasks.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="directory">The bin directory.</param>
/// <param name="reader">The recommendation presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideSlottingRecommendationCommandHandler(
    IRepository<SlottingRecommendation> recommendations,
    IRepository<WmsTask> tasks,
    IRepository<StockQuant> quants,
    WmsBinDirectory directory,
    SlottingRecommendationReader reader,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideSlottingRecommendationCommand, SlottingRecommendationDto>
{
    /// <summary>The priority of the move task an accepted recommendation creates.</summary>
    public const int MoveTaskPriority = 40;

    /// <summary>The prefix of the reference of that task, followed by the recommendation.</summary>
    public const string ReferencePrefix = "slotting:";

    /// <inheritdoc/>
    public Task<SlottingRecommendationDto> Handle(DecideSlottingRecommendationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SlottingRecommendationDto> HandleCoreAsync(DecideSlottingRecommendationCommand command, CancellationToken cancellationToken)
    {
        var recommendation = await recommendations.GetByIdAsync(command.RecommendationId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.SlottingRecommendationNotFound();
        if (!string.Equals(recommendation.Status, WmsSlottingStatuses.Pending, StringComparison.Ordinal))
        {
            throw WmsErrors.SlottingNotPending(recommendation.Status);
        }

        if (command.Decision == SlottingDecision.Accept)
        {
            var task = await CreateMoveTaskAsync(recommendation, cancellationToken).ConfigureAwait(false);
            recommendation.Accept(task.Id, clock.UtcNow);
        }
        else
        {
            recommendation.Reject(clock.UtcNow);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([recommendation], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<WmsTask> CreateMoveTaskAsync(SlottingRecommendation recommendation, CancellationToken cancellationToken)
    {
        var quantity = await StockedAsync(recommendation, cancellationToken).ConfigureAwait(false);
        if (quantity <= 0m)
        {
            throw WmsErrors.SlottingStockMoved();
        }

        await EnsureBinAsync(recommendation.FromBinId, recommendation.WarehouseId, "source_bin_id", locked: false, cancellationToken).ConfigureAwait(false);
        await EnsureBinAsync(recommendation.ToBinId, recommendation.WarehouseId, "destination_bin_id", locked: true, cancellationToken).ConfigureAwait(false);
        var task = new WmsTask(recommendation.WarehouseId, WmsTaskTypes.Move, quantity);
        task.AssignTenant(tenants.TenantId);
        task.Route(recommendation.StockItemId, recommendation.FromBinId, recommendation.ToBinId);
        task.Schedule(MoveTaskPriority, ReferencePrefix + recommendation.Id.ToString(), dueAt: null, notes: null);
        await tasks.AddAsync(task, cancellationToken).ConfigureAwait(false);
        return task;
    }

    private async Task<decimal> StockedAsync(SlottingRecommendation recommendation, CancellationToken cancellationToken)
    {
        if (recommendation.FromBinId is not { } fromBin)
        {
            return 0m;
        }

        var itemId = recommendation.StockItemId;
        var rows = await quants.ListAsync(q => q.WarehouseBinId == fromBin && q.StockItemId == itemId, cancellationToken).ConfigureAwait(false);
        return rows.Sum(q => q.QuantityOnHand);
    }

    private async Task EnsureBinAsync(Guid? binId, Guid warehouseId, string field, bool locked, CancellationToken cancellationToken)
    {
        var bin = binId is { } id ? await directory.FindAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (bin is null || bin.WarehouseId != warehouseId)
        {
            throw WmsErrors.TaskBinOtherWarehouse(field);
        }

        if (locked && bin.IsLocked)
        {
            throw WmsErrors.TaskBinLocked(bin.Code);
        }
    }
}
