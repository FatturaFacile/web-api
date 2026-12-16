// <copyright file="GetCurrencyExposureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Currencies.Positions;
using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Application.Currencies.Settings;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Currencies.Exposure;

/// <summary>
/// Handles <see cref="GetCurrencyExposureQuery"/> (Laravel "GetCurrencyExposureHandler"): per foreign currency the open receivables,
/// payables, bank and cash balances, their historical value, their value at the rate of the day and the unrealised gain or loss. A
/// currency without a rate within the window is reported with "rate_missing" and no current value: nothing is invented.
/// </summary>
/// <param name="reader">The settings reader.</param>
/// <param name="positions">The position reader.</param>
/// <param name="rates">The rate lookup.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetCurrencyExposureQueryHandler(CurrencySettingsReader reader, CurrencyPositionReader positions, CurrencyRateLookup rates, ITenantCalendar calendar)
    : IRequestHandler<GetCurrencyExposureQuery, CurrencyExposureDto>
{
    /// <inheritdoc/>
    public Task<CurrencyExposureDto> Handle(GetCurrencyExposureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CurrencyExposureDto> HandleCoreAsync(GetCurrencyExposureQuery request, CancellationToken cancellationToken)
    {
        var asOf = IsoDate.TryParse(request.AsOf, out var asked) ? asked : await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var settings = await reader.EffectiveAsync(cancellationToken).ConfigureAwait(false);
        var found = await positions.ReadAsync(settings.FunctionalCurrency, asOf, currencies: null, cancellationToken).ConfigureAwait(false);
        var byCurrency = new SortedDictionary<string, Bucket>(StringComparer.Ordinal);
        foreach (var position in found)
        {
            if (!byCurrency.TryGetValue(position.Currency, out var bucket))
            {
                bucket = new Bucket();
                byCurrency[position.Currency] = bucket;
            }

            bucket.Add(position);
        }

        var items = new List<CurrencyExposureItemDto>();
        var historicalTotal = 0m;
        var currentTotal = 0m;
        var gainTotal = 0m;
        foreach (var (currency, bucket) in byCurrency)
        {
            var rate = await rates.TryAsync(currency, settings.FunctionalCurrency, asOf, ExchangeRateTypes.Mid, cancellationToken).ConfigureAwait(false);
            var historical = CurrencyAmounts.Round(bucket.Book);
            decimal? current = rate is null ? null : CurrencyAmounts.Round(bucket.Balance * rate.Value);
            decimal? gain = current is null ? null : CurrencyAmounts.Round(current.Value - historical);
            if (current is not null && gain is not null)
            {
                historicalTotal += historical;
                currentTotal += current.Value;
                gainTotal += gain.Value;
            }

            items.Add(new CurrencyExposureItemDto(
                currency,
                CurrencyAmounts.Money(bucket.Receivables),
                CurrencyAmounts.Money(bucket.Payables),
                CurrencyAmounts.Money(bucket.Bank),
                CurrencyAmounts.Money(bucket.Cash),
                CurrencyAmounts.Money(bucket.Balance),
                CurrencyAmounts.Money(historical),
                current is null ? null : CurrencyAmounts.Money(current.Value),
                rate is null ? null : RateFormat.Text(rate.Value),
                gain is null ? null : CurrencyAmounts.Money(gain.Value),
                rate is null));
        }

        return new CurrencyExposureDto(
            asOf,
            settings.FunctionalCurrency,
            new CurrencyExposureTotalsDto(CurrencyAmounts.Money(historicalTotal), CurrencyAmounts.Money(currentTotal), CurrencyAmounts.Money(gainTotal)),
            items);
    }

    private sealed class Bucket
    {
        public decimal Receivables { get; private set; }

        public decimal Payables { get; private set; }

        public decimal Bank { get; private set; }

        public decimal Cash { get; private set; }

        public decimal Balance { get; private set; }

        public decimal Book { get; private set; }

        public void Add(CurrencyPosition position)
        {
            // Payables are carried negative: the dashboard shows what is owed as a positive amount.
            switch (position.LineType)
            {
                case CurrencyRevaluationLineTypes.Receivable:
                    Receivables += position.CurrencyBalance;
                    break;
                case CurrencyRevaluationLineTypes.Payable:
                    Payables -= position.CurrencyBalance;
                    break;
                case CurrencyRevaluationLineTypes.Bank:
                    Bank += position.CurrencyBalance;
                    break;
                default:
                    Cash += position.CurrencyBalance;
                    break;
            }

            Balance += position.CurrencyBalance;
            Book += position.BookValue;
        }
    }
}
