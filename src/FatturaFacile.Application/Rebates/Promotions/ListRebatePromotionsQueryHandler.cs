// <copyright file="ListRebatePromotionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Handles <see cref="ListRebatePromotionsQuery"/>: the promotions, the latest start first; the state filter is evaluated on the day sent
/// (today by default).
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListRebatePromotionsQueryHandler(IRepository<RebatePromotion> promotions, ITenantCalendar calendar, IGridQuery gridQuery)
    : IRequestHandler<ListRebatePromotionsQuery, GridResult<RebatePromotionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RebatePromotionDto>> Handle(ListRebatePromotionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<RebatePromotion> Narrow(IQueryable<RebatePromotion> query, ListRebatePromotionsQuery request, DateOnly day)
    {
        if (Guid.TryParse(request.ProductId, out var productId))
        {
            query = query.Where(p => p.ProductId == productId);
        }

        if (Guid.TryParse(request.ContactId, out var contactId))
        {
            query = query.Where(p => p.ContactId == contactId);
        }

        return request.State switch
        {
            RebatePromotionStates.Inactive => query.Where(p => !p.IsActive),
            RebatePromotionStates.Active => query.Where(p => p.IsActive && p.StartsOn <= day && p.EndsOn >= day),
            RebatePromotionStates.Scheduled => query.Where(p => p.IsActive && p.StartsOn > day),
            RebatePromotionStates.Expired => query.Where(p => p.IsActive && p.EndsOn < day),
            _ => query,
        };
    }

    private async Task<GridResult<RebatePromotionDto>> HandleCoreAsync(ListRebatePromotionsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var day = DateOnly.TryParseExact(request.On, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var given) ? given : today;
        var source = Narrow(promotions.Query(), request, day).OrderByDescending(p => p.StartsOn).ThenBy(p => p.Code).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(source, RebatePromotionGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RebatePromotionDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(p => RebatePresenter.Present(p, today)).ToList();
        return GridResult.FromPage(new GridPagedResult<RebatePromotionDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
