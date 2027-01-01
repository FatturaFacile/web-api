// <copyright file="OwnVendorRatingHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The rating a supplier sees about itself: never other suppliers, the profile weights as set or price benchmarks.</summary>
/// <param name="sessions">The supplier sessions.</param>
/// <param name="store">The records.</param>
/// <param name="hints">The improvement hints.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class OwnVendorRatingHandler(
    SupplierPortalSessions sessions,
    VendorRatingStore store,
    VendorRatingHints hints,
    ITenantCalendar calendar)
    : IRequestHandler<GetOwnVendorRatingQuery, OwnVendorRatingDto>
{
    private static readonly Dictionary<string, string[]> Visible = new(StringComparer.Ordinal)
    {
        [VendorRatingVocabulary.Delivery] = ["lines", "on_time_lines", "in_full_lines", "otif_lines", "late_or_short_lines"],
        [VendorRatingVocabulary.Quality] = ["receipt_lines", "inspected_lines", "rejected_lines", "rejected_lines_percent", "ncr_count", "ncr_open"],
        [VendorRatingVocabulary.Price] = ["invoice_lines"],
        [VendorRatingVocabulary.Compliance] = ["completeness_percent", "blocking_issues"],
    };

    /// <inheritdoc/>
    public Task<OwnVendorRatingDto> Handle(GetOwnVendorRatingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReadAsync(request, cancellationToken);
    }

    private async Task<OwnVendorRatingDto> ReadAsync(GetOwnVendorRatingQuery request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var supplierId = identity.Supplier.Id;
        var current = await store.Snapshots.ListAsync(s => s.SupplierId == supplierId && s.IsLatest, cancellationToken).ConfigureAwait(false);
        if (current.Count == 0)
        {
            return new(Rated: false, Tier: null, TotalScore: null, PreviousTier: null, ScoreDelta: null, PeriodFrom: null, PeriodTo: null, ComputedAt: null, Thresholds: null, Kpis: [], BlockingReasons: [], Hints: []);
        }

        var snapshot = current[0];
        IReadOnlyList<VendorRatingKpiDto> kpis =
        [
            .. VendorRatingMapping.Kpis(snapshot).Select(k => k with
            {
                Sample = k.Sample
                    .Where(p => Visible.TryGetValue(k.Key, out var keys) && keys.Contains(p.Key, StringComparer.Ordinal))
                    .ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal),
            }),
        ];
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new(
            snapshot.Tier is not null,
            snapshot.Tier,
            VendorRatingMath.Text(snapshot.TotalScore),
            snapshot.PreviousTier,
            VendorRatingMath.Text(snapshot.ScoreDelta),
            snapshot.PeriodFrom,
            snapshot.PeriodTo,
            snapshot.ComputedAt,
            VendorRatingMapping.Profile(snapshot)?.Thresholds,
            kpis,
            VendorRatingMapping.Blocking(snapshot),
            await hints.BuildAsync(snapshot, today, cancellationToken).ConfigureAwait(false));
    }
}
