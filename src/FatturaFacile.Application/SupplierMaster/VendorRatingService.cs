// <copyright file="VendorRatingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>
/// Calculates, stores and reads the vendor rating (Laravel "VendorRatingService"): a component without data is left out and
/// the weights of the others are renormalised. The changes are saved by the caller.
/// </summary>
/// <param name="deliveries">The delivery and price reader.</param>
/// <param name="ncr">The non-conformity reports.</param>
/// <param name="ncrSettings">The penalty points of the reports.</param>
/// <param name="vault">The certificate vault.</param>
/// <param name="onboardings">The onboardings.</param>
/// <param name="policy">The policy.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="clock">The clock.</param>
public sealed class VendorRatingService(
    VendorDeliveryReader deliveries,
    ISupplierNcrSource ncr,
    ProcurementSettingsService ncrSettings,
    SupplierVault vault,
    IRepository<SupplierOnboarding> onboardings,
    SupplierRatingPolicy policy,
    IRepository<SupplierRatingSnapshot> snapshots,
    IDateTimeProvider clock)
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Recalculates a supplier and stores a snapshot when something changed (or when forced).</summary>
    /// <param name="supplier">The tracked supplier.</param>
    /// <param name="trigger">What asked for it.</param>
    /// <param name="force">Whether to store a snapshot anyway.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result and the snapshot.</returns>
    public async Task<(VendorRatingResult Result, SupplierRatingSnapshot? Snapshot)> RecalculateAsync(
        Supplier supplier,
        string trigger,
        bool force,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        var settings = await policy.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var result = await CalculateAsync(supplier, settings, cancellationToken).ConfigureAwait(false);
        if (result.Score is not { } score || result.Tier is not { } tier)
        {
            return (result, null);
        }

        var last = await LatestAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        var snapshot = last;
        if (force || last is null || !Same(last, result))
        {
            snapshot = new SupplierRatingSnapshot
            {
                SupplierId = supplier.Id,
                CalculatedAt = clock.UtcNow,
                Trigger = trigger,
                Score = score,
                Tier = tier,
                OtifScore = result.Components.Otif,
                QualityScore = result.Components.Quality,
                PriceScore = result.Components.Price,
                ComplianceScore = result.Components.Compliance,
                Weights = JsonSerializer.Serialize(result.Weights, Json),
                Sample = JsonSerializer.Serialize(result.Sample, Json),
            };
            await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
        }

        supplier.Rate(score, tier);
        return (result, snapshot);
    }

    /// <summary>Gets the newest snapshot of a supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot, or <see langword="null"/>.</returns>
    public async Task<SupplierRatingSnapshot?> LatestAsync(Guid supplierId, CancellationToken cancellationToken) =>
        (await HistoryAsync(supplierId, 1, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Gets the newest snapshots of a supplier, oldest first.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="limit">The number of snapshots.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshots.</returns>
    public async Task<IReadOnlyList<SupplierRatingSnapshot>> HistoryAsync(Guid supplierId, int limit, CancellationToken cancellationToken)
    {
        var rows = await snapshots.ListAsync(s => s.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(s => s.CalculatedAt).ThenByDescending(s => s.Id).Take(limit).Reverse()];
    }

    private static bool Same(SupplierRatingSnapshot last, VendorRatingResult result) =>
        last.Score == result.Score
        && string.Equals(last.Tier, result.Tier, StringComparison.Ordinal)
        && new VendorRatingComponents(last.OtifScore, last.QualityScore, last.PriceScore, last.ComplianceScore) == result.Components;

    private static string Tier(decimal score, SupplierRatingSettings settings) =>
        score >= settings.TierAThreshold ? SupplierRatings.A
        : score >= settings.TierBThreshold ? SupplierRatings.B
        : score >= settings.TierCThreshold ? SupplierRatings.C
        : SupplierRatings.D;

    private async Task<VendorRatingResult> CalculateAsync(Supplier supplier, SupplierRatingSettings settings, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var to = DateOnly.FromDateTime(now);
        var from = to.AddMonths(-Math.Max(1, settings.EvaluationMonths));
        var (otif, quality, lines) = await deliveries.DeliveriesAsync(supplier.Id, from, to, settings, cancellationToken).ConfigureAwait(false);
        var reports = await ncr.CountAsync(supplier.Id, new ProcurementPeriod(from, to), cancellationToken).ConfigureAwait(false);
        if (reports.Total > 0)
        {
            var points = await ncrSettings.ForTenantAsync(cancellationToken).ConfigureAwait(false);
            var penalty = (reports.Minor * points.NcrPenaltyMinor) + (reports.Major * points.NcrPenaltyMajor) + (reports.Critical * points.NcrPenaltyCritical);
            quality = Math.Round(Math.Max(0m, (quality ?? 100m) - penalty), 2, MidpointRounding.AwayFromZero);
        }

        var (price, matched) = await deliveries.PricesAsync(supplier.Id, from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc), now, cancellationToken).ConfigureAwait(false);
        var compliance = await ComplianceAsync(supplier, cancellationToken).ConfigureAwait(false);
        var components = new VendorRatingComponents(otif, quality, price, compliance);
        var weights = new VendorRatingWeights(settings.WeightOtif, settings.WeightQuality, settings.WeightPrice, settings.WeightCompliance);
        var parts = new[] { (otif, weights.Otif), (quality, weights.Quality), (price, weights.Price), (compliance, weights.Compliance) }
            .Where(p => p.Item1 is not null && p.Item2 > 0)
            .ToList();
        var weightSum = parts.Sum(p => p.Item2);
        decimal? score = weightSum == 0 ? null : Math.Round(parts.Sum(p => p.Item1!.Value * p.Item2) / weightSum, 2, MidpointRounding.AwayFromZero);
        return new VendorRatingResult(
            score,
            score is { } value ? Tier(value, settings) : null,
            components,
            weights,
            new VendorRatingSample(lines, matched, reports.Total));
    }

    private async Task<decimal?> ComplianceAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        var state = await vault.ReadAsync(supplier, cancellationToken).ConfigureAwait(false);
        var id = supplier.Id;
        var approved = await onboardings.ListAsync(o => o.SupplierId == id && o.Status == "approved", cancellationToken).ConfigureAwait(false);
        var esg = approved.OrderByDescending(o => o.DecidedAt).FirstOrDefault()?.OverallScore;
        var available = new[] { CertificationRules.ValidityScore(state.Matrix), esg }.OfType<decimal>().ToList();
        return available.Count == 0 ? null : Math.Round(available.Average(), 2, MidpointRounding.AwayFromZero);
    }
}
