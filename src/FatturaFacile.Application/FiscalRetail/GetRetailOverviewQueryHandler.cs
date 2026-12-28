// <copyright file="GetRetailOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="GetRetailOverviewQuery"/>. Till sales are the only channel registering sales.</summary>
/// <param name="orders">The till sales.</param>
/// <param name="sessions">The till sessions.</param>
/// <param name="cards">The gift cards.</param>
/// <param name="stock">The stock.</param>
/// <param name="promotions">The promotions.</param>
/// <param name="clock">The clock of the company.</param>
public sealed class GetRetailOverviewQueryHandler(
    IRepository<PosOrder> orders,
    IRepository<PosSession> sessions,
    IRepository<RetailGiftCard> cards,
    RetailStockReader stock,
    RetailPromotionReader promotions,
    RetailClock clock) : IRequestHandler<GetRetailOverviewQuery, RetailOverviewDto>
{
    /// <inheritdoc/>
    public async Task<RetailOverviewDto> Handle(GetRetailOverviewQuery request, CancellationToken cancellationToken)
    {
        var (_, local, zone) = await clock.NowAsync(cancellationToken).ConfigureAwait(false);
        var start = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local.Date, DateTimeKind.Unspecified), zone);
        var end = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local.Date.AddDays(1), DateTimeKind.Unspecified), zone);
        var sold = await orders.ListAsync(
            o => (o.Status == PosOrderStatuses.Paid || o.Status == PosOrderStatuses.Invoiced) && o.IssuedAt >= start && o.IssuedAt < end,
            cancellationToken).ConfigureAwait(false);
        var holds = await stock.HoldsAsync(warehouseId: null, cancellationToken).ConfigureAwait(false);
        var running = await promotions.RunningAsync(cancellationToken).ConfigureAwait(false);
        var active = await cards.ListAsync(c => c.Status == RetailGiftCardStatuses.Active, cancellationToken).ConfigureAwait(false);
        return new RetailOverviewDto(
            sold.Count == 0 ? [] : [new RetailChannelSalesDto("pos", sold.Count, sold.Sum(o => o.TotalGross))],
            await sessions.CountAsync(s => s.Status == PosSessionStatuses.Open, cancellationToken).ConfigureAwait(false),
            [.. holds.GroupBy(h => h.Channel, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => new RetailChannelHoldDto(g.Key, g.Sum(h => h.Quantity)))],
            running.Count,
            active.Sum(c => c.Balance),
            await orders.CountAsync(o => o.SyncConflict, cancellationToken).ConfigureAwait(false));
    }
}
