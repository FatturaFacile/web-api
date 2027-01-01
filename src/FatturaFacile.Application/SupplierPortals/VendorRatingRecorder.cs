// <copyright file="VendorRatingRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Rates a supplier and stores the snapshot. A scheduled rating is unique per supplier and period end, an event rating per
/// supplier and day, a manual one is always new. Every snapshot carries the score and tier of the one before it.
/// </summary>
/// <param name="store">The records.</param>
/// <param name="engine">The measurement.</param>
/// <param name="announcer">The downgrade notices.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="context">The clock and unit of work.</param>
public sealed class VendorRatingRecorder(
    VendorRatingStore store,
    VendorRatingEngine engine,
    VendorRatingAnnouncer announcer,
    SupplierComplianceAudit audit,
    ITenantCalendar calendar,
    SupplierPortalContext context)
{
    /// <summary>The rules in force.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules; the defaults before a profile exists.</returns>
    public async Task<VendorRatingRules> RulesAsync(CancellationToken cancellationToken)
    {
        var profiles = await store.Profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return VendorRatingMath.Of(profiles.Count == 0 ? null : profiles[0]);
    }

    /// <summary>The stored profile, created with the default values on first use.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile.</returns>
    public async Task<VendorRatingProfile> EnsureProfileAsync(CancellationToken cancellationToken)
    {
        var profiles = await store.Profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (profiles.Count > 0)
        {
            return profiles[0];
        }

        var rules = VendorRatingMath.Defaults;
        var profile = new VendorRatingProfile
        {
            WeightDelivery = rules.Delivery,
            WeightQuality = rules.Quality,
            WeightPrice = rules.Price,
            WeightCompliance = rules.Compliance,
            ThresholdA = rules.ThresholdA,
            ThresholdB = rules.ThresholdB,
            ThresholdC = rules.ThresholdC,
            WindowMonths = rules.WindowMonths,
        };
        await store.Profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return profile;
    }

    /// <summary>Rates one supplier, stores the snapshot and reports a downgrade.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="trigger">The trigger.</param>
    /// <param name="keepEmpty">Whether to store a rating even without anything to rate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot; empty when there is nothing to rate.</returns>
    public Task<VendorRatingSnapshot?> CaptureAsync(Supplier supplier, string trigger, bool keepEmpty, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(trigger);
        return CaptureCoreAsync(supplier, trigger, keepEmpty, cancellationToken);
    }

    private async Task<VendorRatingSnapshot?> CaptureCoreAsync(Supplier supplier, string trigger, bool keepEmpty, CancellationToken cancellationToken)
    {
        var rules = await RulesAsync(cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var result = await engine.RateAsync(supplier, rules, today, cancellationToken).ConfigureAwait(false);
        var supplierId = supplier.Id;
        var key = string.Equals(trigger, VendorRatingVocabulary.ManualTrigger, StringComparison.Ordinal)
            ? null
            : string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{trigger}:{result.PeriodTo:yyyy-MM-dd}");
        var history = await store.Snapshots.ListAsync(s => s.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        var existing = key is null ? null : history.FirstOrDefault(s => string.Equals(s.IdempotencyKey, key, StringComparison.Ordinal));
        var previous = history
            .Where(s => existing is null || s.Id != existing.Id)
            .OrderByDescending(s => s.IsLatest)
            .ThenByDescending(s => s.ComputedAt)
            .FirstOrDefault();
        var nothingMeasured = result.Score is null && result.Tier is null;
        if (nothingMeasured && previous is null && existing is null && !keepEmpty)
        {
            return null;
        }

        // A snapshot rewritten under the same key replaces its own earlier verdict: the tier change is measured against it.
        var tierBefore = existing is null ? previous?.Tier : existing.Tier;
        var snapshot = existing ?? new VendorRatingSnapshot();
        snapshot.SupplierId = supplierId;
        snapshot.PeriodFrom = result.PeriodFrom;
        snapshot.PeriodTo = result.PeriodTo;
        snapshot.Trigger = trigger;
        snapshot.IdempotencyKey = key;
        snapshot.Kpis = VendorRatingMapping.Write(result.Kpis);
        snapshot.Profile = VendorRatingMapping.Write(VendorRatingMapping.Values(rules));
        snapshot.TotalScore = result.Score;
        snapshot.Tier = result.Tier;
        snapshot.PreviousScore = previous?.TotalScore;
        snapshot.PreviousTier = previous?.Tier;
        snapshot.ScoreDelta = result.Score - previous?.TotalScore;
        snapshot.BlockingReasons = VendorRatingMapping.Write(result.BlockingReasons);
        snapshot.IsLatest = true;
        snapshot.ComputedAt = context.Now;
        foreach (var older in history.Where(s => s.IsLatest && s.Id != snapshot.Id))
        {
            older.IsLatest = false;
            store.Snapshots.Update(older);
        }

        if (existing is null)
        {
            await store.Snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            store.Snapshots.Update(snapshot);
        }

        var changed = !string.Equals(tierBefore, snapshot.Tier, StringComparison.Ordinal);
        if (changed)
        {
            var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supplier_id"] = supplierId, ["from"] = tierBefore, ["to"] = snapshot.Tier, ["score"] = VendorRatingMath.Text(snapshot.TotalScore) };
            await audit.RecordAsync("VENDOR_RATING_TIER_CHANGED", nameof(Supplier), supplierId, details, cancellationToken).ConfigureAwait(false);
        }

        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (changed && VendorRatingMath.IsDowngrade(tierBefore, snapshot.Tier))
        {
            await announcer.AnnounceAsync(supplier, snapshot, cancellationToken).ConfigureAwait(false);
        }

        return snapshot;
    }
}
