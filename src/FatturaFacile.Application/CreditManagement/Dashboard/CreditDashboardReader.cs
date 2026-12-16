// <copyright file="CreditDashboardReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Exposure;
using FatturaFacile.Application.CreditManagement.Insurance;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>
/// Reads the credit dashboard (Laravel "CreditDashboardService"). The days sales outstanding are the open receivables over the
/// gross value invoiced in the last ninety days, times ninety (none when nothing was invoiced).
/// </summary>
/// <param name="exposures">The exposure reader.</param>
/// <param name="source">The customer reader.</param>
/// <param name="history">The stored scores.</param>
/// <param name="requests">The credit limit requests.</param>
/// <param name="insurance">The credit insurance figures.</param>
/// <param name="activity">The collection side.</param>
public sealed class CreditDashboardReader(
    CreditExposureReader exposures,
    CustomerScoringSource source,
    ScoreHistory history,
    IRepository<CreditLimitRequest> requests,
    CreditInsuranceLedger insurance,
    ICreditCollectionActivity activity)
{
    private const int DsoDays = 90;

    private const int TopOverdue = 5;

    /// <summary>Reads the dashboard on a day.</summary>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    public async Task<CreditDashboardDto> ReadAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var aging = await exposures.AgingAsync(today, customerId: null, cancellationToken).ConfigureAwait(false);
        var current = aging.Buckets.Where(b => string.Equals(b.Key, CreditAgingBuckets.Current, StringComparison.Ordinal)).Sum(b => b.Amount);
        var overdue = ReceivablesMath.Round(aging.Total - current);
        var invoiced = ReceivablesMath.Round(source.Invoiced(today.AddDays(1 - DsoDays), today));
        var rows = await exposures.ListAsync(today, overLimitOnly: false, cancellationToken).ConfigureAwait(false);
        var scores = await history.LatestByCustomerAsync(cancellationToken).ConfigureAwait(false);
        var pending = await requests.ListAsync(r => r.Status == CreditLimitRequestStatuses.Pending, cancellationToken).ConfigureAwait(false);
        var collection = await activity.SnapshotAsync(today, cancellationToken).ConfigureAwait(false);
        return new CreditDashboardDto
        {
            AsOf = today,
            ReceivablesTotal = aging.Total,
            OverdueTotal = overdue,
            OverduePercentage = aging.Total > 0m ? ReceivablesMath.Round(overdue / aging.Total * 100m) : 0m,
            InvoicedLast90Days = invoiced,
            DsoDays = invoiced > 0m ? ReceivablesMath.Round(aging.Total / invoiced * DsoDays) : null,
            OverdueByBucket = aging.Buckets,
            CustomersOverLimit = rows.Count(r => r.IsOverLimit),
            Cases = collection.Cases,
            Promises = collection.Promises,
            Disputes = collection.Disputes,
            PendingLimitRequests = pending.Count,
            RatingDistribution = [.. scores.Values.GroupBy(s => s.Rating, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => new RatingCountDto { Rating = g.Key, Count = g.Count() })],
            Insurance = await insurance.DashboardAsync(today, cancellationToken).ConfigureAwait(false),
            TopOverdueCustomers = TopOverdueOf(rows),
        };
    }

    private static List<TopOverdueCustomerDto> TopOverdueOf(IReadOnlyList<ExposureDto> rows) =>
        [.. rows.Where(r => r.OverdueAmount > 0m).OrderByDescending(r => r.OverdueAmount).Take(TopOverdue).Select(ToTop)];

    private static TopOverdueCustomerDto ToTop(ExposureDto row) =>
        new() { CustomerId = row.CustomerId, CustomerName = row.CustomerName, OverdueAmount = row.OverdueAmount, MaxDaysOverdue = row.MaxDaysOverdue };
}
