// <copyright file="GetCrossBorderSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="GetCrossBorderSummaryQuery"/>.</summary>
/// <param name="transactions">The ledger.</param>
/// <param name="tracker">The thresholds.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCrossBorderSummaryQueryHandler(IRepository<TaxEngineTransaction> transactions, TaxThresholdTracker tracker, IDateTimeProvider clock)
    : IRequestHandler<GetCrossBorderSummaryQuery, CrossBorderSummaryDto>
{
    /// <inheritdoc/>
    public Task<CrossBorderSummaryDto> Handle(GetCrossBorderSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static TaxGaugeDto Gauge(decimal volume, decimal threshold, string currency, bool exceeded, bool optIn) =>
        new(volume, threshold, currency, Math.Round(Math.Clamp(volume / threshold * 100m, 0m, 100m), 2, MidpointRounding.AwayFromZero), exceeded, optIn);

    private static decimal Consumers(IEnumerable<TaxEngineTransaction> rows, bool isConsumer) =>
        rows.Where(t => string.Equals(t.BuyerType, TaxBuyerTypes.Consumer, StringComparison.Ordinal) == isConsumer).Sum(t => t.NetAmountEur);

    private async Task<CrossBorderSummaryDto> HandleCoreAsync(GetCrossBorderSummaryQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year ?? clock.UtcNow.Year;
        var startMonth = request.Quarter is { } quarter ? ((quarter - 1) * 3) + 1 : 1;
        var from = new DateOnly(year, startMonth, 1);
        var to = from.AddMonths(request.Quarter is null ? 12 : 3).AddDays(-1);
        var rows = await transactions.ListAsync(t => t.SupplyDate >= from && t.SupplyDate <= to, cancellationToken).ConfigureAwait(false);

        var countries = rows.GroupBy(t => t.ShipToCountry, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new TaxCountrySalesDto(
                g.Key,
                g.Sum(t => t.NetAmountEur),
                Consumers(g, isConsumer: true),
                Consumers(g, isConsumer: false),
                g.Sum(t => t.VatAmountEur),
                g.Select(t => t.DocumentNumber).Distinct(StringComparer.Ordinal).Count()))
            .ToList();
        var state = await tracker.StateAsync(to, 0, 0, cancellationToken).ConfigureAwait(false);
        var settings = await tracker.SettingsAsync(cancellationToken).ConfigureAwait(false);

        return new CrossBorderSummaryDto(
            year,
            request.Quarter,
            from,
            to,
            countries,
            new TaxSalesTotalsDto(
                countries.Sum(c => c.RevenueEur),
                countries.Sum(c => c.B2cRevenueEur),
                countries.Sum(c => c.B2bRevenueEur),
                countries.Sum(c => c.VatCollectedEur),
                rows.Select(t => t.DocumentNumber).Distinct(StringComparer.Ordinal).Count()),
            new TaxGaugesDto(
                Gauge(state.EuB2cVolumeEur, state.OssThresholdEur, "EUR", state.OssThresholdExceeded, state.OssVoluntaryOptIn),
                Gauge(state.ChMailOrderVolumeChf, state.MailOrderThresholdChf, "CHF", state.MailOrderThresholdExceeded, state.ChMailOrderOptIn)),
            new TaxSettingsSummaryDto(
                settings.FiscalCountry,
                settings.ViesActive,
                settings.VatIdentificationNumber,
                settings.OssVoluntaryOptIn,
                settings.IossRegistered,
                settings.IossNumber,
                settings.ChMailOrderOptIn,
                settings.ChMailOrderRegisteredAt));
    }
}
