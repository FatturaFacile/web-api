// <copyright file="SupplierRatingCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Rates a supplier (Laravel "SupplierRatingService::rate"): the delivery and quality figures, the invoice accuracy and the RFQ
/// responsiveness are combined with the weights 35, 30, 15, 10 and 10, over the components that have data. The quality score
/// loses the non-conformance penalty of the tenant settings.
/// </summary>
/// <param name="performance">The performance calculator.</param>
/// <param name="ncr">The source of the non-conformance reports.</param>
/// <param name="invoices">The source of the invoice matching runs.</param>
/// <param name="invitations">The RFQ invitations.</param>
/// <param name="settings">The procurement settings.</param>
public sealed class SupplierRatingCalculator(
    SupplierPerformanceCalculator performance,
    ISupplierNcrSource ncr,
    ISupplierInvoiceMatchSource invoices,
    IRepository<RfqInvitation> invitations,
    ProcurementSettingsService settings)
{
    /// <summary>
    /// Gets the weights of the components.
    /// </summary>
    public static SrmWeightsDto Weights { get; } = new(35, 30, 15, 10, 10);

    /// <summary>
    /// Combines the components of a rating into one score.
    /// </summary>
    /// <param name="components">The components; a <see langword="null"/> component is left out together with its weight.</param>
    /// <returns>The weighted average with two decimals, or <see langword="null"/> when no component has data.</returns>
    public static decimal? Composite(SrmComponents components)
    {
        ArgumentNullException.ThrowIfNull(components);
        var weighted = 0m;
        var weights = 0;
        foreach (var (value, weight) in new[]
        {
            (components.OnTimeDeliveryRate, Weights.OnTimeDeliveryRate),
            (components.QualityAcceptanceRate, Weights.QualityAcceptanceRate),
            (components.PriceCompetitivenessScore, Weights.PriceCompetitivenessScore),
            (components.InvoiceAccuracyRate, Weights.InvoiceAccuracyRate),
            (components.RfqResponsivenessRate, Weights.RfqResponsivenessRate),
        })
        {
            if (value is { } number)
            {
                weighted += number * weight;
                weights += weight;
            }
        }

        return weights == 0 ? null : ProcurementDecimal.Round(weighted / weights);
    }

    /// <summary>
    /// Rates a supplier over a period.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rating.</returns>
    public Task<SrmSupplierRatingDto> RateAsync(Supplier supplier, ProcurementPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(period);
        return RateCoreAsync(supplier, period, cancellationToken);
    }

    private async Task<SrmSupplierRatingDto> RateCoreAsync(Supplier supplier, ProcurementPeriod period, CancellationToken cancellationToken)
    {
        var metrics = await performance.MetricsAsync(supplier, period, cancellationToken).ConfigureAwait(false);
        var matched = await invoices.SummarizeAsync(supplier.Id, period, cancellationToken).ConfigureAwait(false);
        var (invited, responded) = await RfqFiguresAsync(supplier.Id, period, cancellationToken).ConfigureAwait(false);
        var reports = await ncr.CountAsync(supplier.Id, period, cancellationToken).ConfigureAwait(false);
        var penalty = await PenaltyAsync(reports, cancellationToken).ConfigureAwait(false);
        var quality = metrics.QualityAcceptanceRate;
        if (reports.Total > 0)
        {
            quality = Math.Max(0m, (quality ?? ProcurementLimits.MaxPercent) - penalty);
        }

        var components = new SrmComponents(
            metrics.OnTimeDeliveryRate,
            quality,
            metrics.PriceCompetitivenessScore,
            matched.Total > 0 ? ProcurementDecimal.PercentOf(matched.Total - matched.Blocked, matched.Total) : null,
            invited > 0 ? ProcurementDecimal.PercentOf(responded, invited) : null);
        var score = Composite(components);
        return new SrmSupplierRatingDto(
            supplier.Id,
            supplier.CompanyName,
            supplier.QualificationStatus,
            new SrmPeriodDto(period.FromText(), period.ToText()),
            new SrmComponentsDto(
                ProcurementDecimal.Text(components.OnTimeDeliveryRate),
                ProcurementDecimal.Text(components.QualityAcceptanceRate),
                ProcurementDecimal.Text(components.PriceCompetitivenessScore),
                ProcurementDecimal.Text(components.InvoiceAccuracyRate),
                ProcurementDecimal.Text(components.RfqResponsivenessRate)),
            Weights,
            ProcurementDecimal.Text(score),
            score is { } value ? SupplierRatings.FromScore(value) : null,
            new SrmSampleDto(metrics.ReceiptLines, reports.Total, penalty, metrics.OrderLines, matched.Total, matched.Blocked, invited, responded));
    }

    private async Task<decimal> PenaltyAsync(NcrCounts reports, CancellationToken cancellationToken)
    {
        if (reports.Total == 0)
        {
            return 0m;
        }

        var tenant = await settings.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        return (reports.Minor * tenant.NcrPenaltyMinor) + (reports.Major * tenant.NcrPenaltyMajor) + (reports.Critical * tenant.NcrPenaltyCritical);
    }

    private async Task<(int Invited, int Responded)> RfqFiguresAsync(Guid supplierId, ProcurementPeriod period, CancellationToken cancellationToken)
    {
        var start = period.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = period.To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rows = await invitations.ListAsync(i => i.SupplierId == supplierId && i.InvitedAt >= start && i.InvitedAt < end, cancellationToken).ConfigureAwait(false);
        var responded = rows.Count(i => i.SubmittedAt is not null || (i.RespondedAt is not null && !string.Equals(i.Status, InvitationStatuses.Declined, StringComparison.Ordinal)));
        return (rows.Count, responded);
    }
}
