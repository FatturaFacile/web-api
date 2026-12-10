// <copyright file="ListPriceHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.History;

/// <summary>
/// Handles <see cref="ListPriceHistoryQuery"/> (Laravel "PriceHistoryController::index"): newest change first, with the name
/// of the author of every change.
/// </summary>
/// <param name="histories">The history rows.</param>
/// <param name="users">The user directory.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPriceHistoryQueryHandler(
    IRepository<PriceListHistory> histories,
    IUserDirectory users,
    IGridQuery gridQuery) : IRequestHandler<ListPriceHistoryQuery, GridResult<PriceListHistoryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PriceListHistoryDto>> Handle(ListPriceHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PriceListHistoryDto Present(PriceListHistory row, IReadOnlyDictionary<Guid, string?> authors) =>
        new(
            row.Id,
            row.TenantId,
            row.PriceListId,
            row.PriceListItemId,
            row.CustomerSpecialPriceId,
            row.ProductId,
            row.OldPrice,
            row.NewPrice,
            row.OldDiscountCascade,
            row.NewDiscountCascade,
            row.EffectiveAt,
            row.ChangedByUserId,
            row.Reason,
            row.CreatedAt,
            row.ChangedByUserId is { } author && authors.TryGetValue(author, out var name) ? name : null);

    private async Task<GridResult<PriceListHistoryDto>> HandleCoreAsync(ListPriceHistoryQuery request, CancellationToken cancellationToken)
    {
        var source = histories.Query();
        if (request.PriceListId is { } list)
        {
            source = source.Where(h => h.PriceListId == list);
        }

        if (request.PriceListItemId is { } item)
        {
            source = source.Where(h => h.PriceListItemId == item);
        }

        if (request.ProductId is { } product)
        {
            source = source.Where(h => h.ProductId == product);
        }

        var ordered = source.OrderByDescending(h => h.EffectiveAt).ThenByDescending(h => h.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PriceHistoryGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PriceListHistoryDto>(values);
        }

        var page = result.Page!;
        var authors = new Dictionary<Guid, string?>();
        foreach (var id in page.Items.Select(h => h.ChangedByUserId).OfType<Guid>().Distinct())
        {
            authors[id] = (await users.FindAsync(id, cancellationToken).ConfigureAwait(false))?.Name;
        }

        return GridResult.FromPage(new GridPagedResult<PriceListHistoryDto>([.. page.Items.Select(h => Present(h, authors))], page.Total, page.CurrentPage, page.PerPage));
    }
}
