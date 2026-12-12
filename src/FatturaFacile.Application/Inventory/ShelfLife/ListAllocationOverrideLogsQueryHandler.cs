// <copyright file="ListAllocationOverrideLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Handles <see cref="ListAllocationOverrideLogsQuery"/> (the legacy "ShelfLifeController::overrideLogs").
/// </summary>
/// <param name="logs">The override logs.</param>
/// <param name="items">The items.</param>
/// <param name="lots">The lots.</param>
/// <param name="pickLists">The pick lists.</param>
/// <param name="users">The user directory.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListAllocationOverrideLogsQueryHandler(
    IRepository<AllocationOverrideLog> logs,
    IRepository<StockItem> items,
    IRepository<StockLot> lots,
    IRepository<StockPickList> pickLists,
    IUserDirectory users,
    IGridQuery gridQuery)
    : IRequestHandler<ListAllocationOverrideLogsQuery, GridResult<AllocationOverrideLogDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AllocationOverrideLogDto>> Handle(ListAllocationOverrideLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal? Delta(AllocationOverrideLog log) =>
        log.CalculatedResidualPercent is { } calculated && log.RequiredResidualPercent is { } required ? Math.Round(calculated - required, 2, MidpointRounding.AwayFromZero) : null;

    private IQueryable<AllocationOverrideLog> Filtered(ListAllocationOverrideLogsQuery request)
    {
        var query = logs.Query();
        if (request.From.Value is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(l => l.AuthorizedAt >= start);
        }

        if (request.To.Value is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(l => l.AuthorizedAt < end);
        }

        if (request.StockItemId.Value is { } itemId)
        {
            query = query.Where(l => l.StockItemId == itemId);
        }

        if (request.OverrideReasonCode.Value is { } reason)
        {
            query = query.Where(l => l.OverrideReasonCode == reason);
        }

        if (request.ViolationType.Value is { } violation)
        {
            query = query.Where(l => l.ViolationType == violation);
        }

        if (request.AuthorizedByUserId.Value is { } authorizer)
        {
            query = query.Where(l => l.AuthorizedByUserId == authorizer);
        }

        if (request.SalesOrderId.Value is { } orderId)
        {
            query = query.Where(l => l.SalesOrderId == orderId);
        }

        if (request.PickListId.Value is { } pickListId)
        {
            query = query.Where(l => l.PickListId == pickListId);
        }

        return query;
    }

    private async Task<GridResult<AllocationOverrideLogDto>> HandleCoreAsync(ListAllocationOverrideLogsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Filtered(request).OrderByDescending(l => l.AuthorizedAt).ThenByDescending(l => l.Id);
        var page = await gridQuery.ExecuteAsync(ordered, AllocationOverrideLogListing.Columns, request.Grid, found => found, cancellationToken).ConfigureAwait(false);
        var rows = page.Page is { } current ? current.Items : [];
        var itemIds = rows.Where(l => l.StockItemId is not null).Select(l => l.StockItemId!.Value).Distinct().ToArray();
        var lotIds = rows.SelectMany(l => new[] { l.SelectedLotId, l.RecommendedFefoLotId }).Where(id => id is not null).Select(id => id!.Value).Distinct().ToArray();
        var pickListIds = rows.Where(l => l.PickListId is not null).Select(l => l.PickListId!.Value).Distinct().ToArray();
        var itemMap = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var lotMap = (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var pickMap = (await pickLists.ListAsync(p => pickListIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var names = new Dictionary<Guid, string?>();
        foreach (var userId in rows.SelectMany(l => new[] { l.RequestedByUserId, l.AuthorizedByUserId }).Where(id => id is not null).Select(id => id!.Value).Distinct())
        {
            names[userId] = (await users.FindAsync(userId, cancellationToken).ConfigureAwait(false))?.Name;
        }

        return page.Map(log =>
        {
            var item = log.StockItemId is { } itemId && itemMap.TryGetValue(itemId, out var foundItem) ? foundItem : null;
            var selected = log.SelectedLotId is { } selectedId && lotMap.TryGetValue(selectedId, out var foundSelected) ? foundSelected : null;
            var recommended = log.RecommendedFefoLotId is { } recommendedId && lotMap.TryGetValue(recommendedId, out var foundRecommended) ? foundRecommended : null;
            var pick = log.PickListId is { } pickId && pickMap.TryGetValue(pickId, out var foundPick) ? foundPick : null;
            return new AllocationOverrideLogDto(
                log.Id,
                log.AuthorizedAt,
                log.SalesOrderId,
                log.SalesOrderLineId,
                log.PickListId,
                pick?.PickListNumber,
                log.PickLineId,
                log.StockItemId,
                item?.Sku,
                item?.Name,
                log.SelectedLotId,
                selected?.LotNumber,
                log.RecommendedFefoLotId,
                recommended?.LotNumber,
                log.ViolationType,
                log.EnforcementMode,
                log.OverrideReasonCode,
                log.JustificationNotes,
                log.CalculatedResidualDays,
                log.CalculatedResidualPercent,
                log.RequiredResidualDays,
                log.RequiredResidualPercent,
                Delta(log),
                log.RequestedByUserId,
                log.RequestedByUserId is { } requestedId ? names[requestedId] : null,
                log.AuthorizedByUserId,
                names[log.AuthorizedByUserId],
                log.IpAddress);
        });
    }
}
