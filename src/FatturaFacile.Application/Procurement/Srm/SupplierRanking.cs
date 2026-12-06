// <copyright file="SupplierRanking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Rates every supplier that was active in a period, best score first (Laravel "SupplierRatingService::ranking"). A supplier is
/// active when it has an order dated in the period or was invited to a request for quotation in it.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="invitations">The request for quotation invitations.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="calculator">The supplier rating calculator.</param>
public sealed class SupplierRanking(
    IRepository<PurchaseOrder> orders,
    IRepository<RfqInvitation> invitations,
    IRepository<Supplier> suppliers,
    SupplierRatingCalculator calculator)
{
    /// <summary>
    /// Ranks the suppliers active in the period: rated suppliers by descending score and then by name, unrated ones last.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ratings, best first.</returns>
    public Task<IReadOnlyList<SrmSupplierRatingDto>> RankAsync(ProcurementPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return RankCoreAsync(period, cancellationToken);
    }

    private static decimal? ScoreOf(SrmSupplierRatingDto rating) =>
        rating.Score is { } text ? decimal.Parse(text, CultureInfo.InvariantCulture) : null;

    private async Task<IReadOnlyList<SrmSupplierRatingDto>> RankCoreAsync(ProcurementPeriod period, CancellationToken cancellationToken)
    {
        var start = period.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = period.To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var ordered = await orders.ListAsync(o => o.Date >= period.From && o.Date <= period.To, cancellationToken).ConfigureAwait(false);
        var invited = await invitations.ListAsync(i => i.InvitedAt != null && i.InvitedAt >= start && i.InvitedAt < end, cancellationToken).ConfigureAwait(false);
        var ids = ordered.Select(o => o.SupplierId).Concat(invited.Select(i => i.SupplierId)).Distinct().ToList();
        if (ids.Count == 0)
        {
            return [];
        }

        var ratings = new List<SrmSupplierRatingDto>(ids.Count);
        foreach (var supplier in await suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false))
        {
            ratings.Add(await calculator.RateAsync(supplier, period, cancellationToken).ConfigureAwait(false));
        }

        return
        [
            .. ratings
                .OrderBy(r => ScoreOf(r) is null)
                .ThenByDescending(ScoreOf)
                .ThenBy(r => r.SupplierName, StringComparer.Ordinal),
        ];
    }
}
