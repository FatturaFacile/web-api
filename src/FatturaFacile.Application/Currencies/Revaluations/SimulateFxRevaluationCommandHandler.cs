// <copyright file="SimulateFxRevaluationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Currencies.Positions;
using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Application.Currencies.Settings;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>
/// Handles <see cref="SimulateFxRevaluationCommand"/> (Laravel "SimulateFxRevaluationHandler"): values the open receivables and payables
/// and the foreign currency bank and cash accounts at the closing rate of the period end (the closing rate, otherwise the daily rate of
/// the five day window) and keeps the result as a draft with its lines. A currency without a rate refuses the simulation: a period is
/// never revalued with an invented rate.
/// </summary>
/// <param name="reader">The settings reader.</param>
/// <param name="positions">The position reader.</param>
/// <param name="rates">The rate lookup.</param>
/// <param name="revaluations">The revaluations.</param>
/// <param name="lines">The lines.</param>
/// <param name="store">The revaluation store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SimulateFxRevaluationCommandHandler(
    CurrencySettingsReader reader,
    CurrencyPositionReader positions,
    CurrencyRateLookup rates,
    IRepository<CurrencyFxRevaluation> revaluations,
    IRepository<CurrencyFxRevaluationLine> lines,
    CurrencyFxRevaluationStore store,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SimulateFxRevaluationCommand, CurrencyFxRevaluationDto>
{
    /// <summary>The country whose companies keep the net recognised gain as a non-distributable reserve (Art. 2426 n. 8-bis c.c.).</summary>
    public const string ReserveCountry = "IT";

    /// <inheritdoc/>
    public Task<CurrencyFxRevaluationDto> Handle(SimulateFxRevaluationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<decimal> ClosingRateAsync(string currency, string functional, DateOnly date, CancellationToken cancellationToken)
    {
        var closing = await rates.TryAsync(currency, functional, date, ExchangeRateTypes.Closing, cancellationToken).ConfigureAwait(false);
        var found = closing ?? await rates.TryAsync(currency, functional, date, ExchangeRateTypes.Mid, cancellationToken).ConfigureAwait(false);
        return found ?? throw CurrencyRateErrors.Missing(currency, functional, date);
    }

    private async Task<CurrencyFxRevaluationDto> HandleCoreAsync(SimulateFxRevaluationCommand request, CancellationToken cancellationToken)
    {
        var periodEnd = request.PeriodEnd!.Value;
        var periodType = request.PeriodType!;
        if (!RevaluationPeriods.IsValidEnd(periodEnd, periodType))
        {
            throw FxRevaluationErrors.PeriodEndInvalid(periodType);
        }

        var settings = await reader.EffectiveAsync(cancellationToken).ConfigureAwait(false);
        List<string> currencies = request.Currencies is { Count: > 0 } named ? [.. named.Select(c => c.ToUpperInvariant()).Distinct(StringComparer.Ordinal)] : [];
        var found = await positions.ReadAsync(settings.FunctionalCurrency, periodEnd, currencies.Count == 0 ? null : currencies, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            throw FxRevaluationErrors.NothingToRevalue(periodEnd);
        }

        var closing = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var revalued = new List<RevaluedLine>();
        foreach (var position in found)
        {
            if (!closing.TryGetValue(position.Currency, out var rate))
            {
                rate = await ClosingRateAsync(position.Currency, settings.FunctionalCurrency, periodEnd, cancellationToken).ConfigureAwait(false);
                closing[position.Currency] = rate;
            }

            revalued.Add(UnrealizedFxCalculator.Revalue(position, rate, settings.GainTreatment));
        }

        var totals = UnrealizedFxCalculator.Totals(revalued);
        var revaluation = new CurrencyFxRevaluation
        {
            PeriodEnd = periodEnd,
            PeriodType = periodType,
            Status = CurrencyRevaluationStatuses.Draft,
            FunctionalCurrency = settings.FunctionalCurrency,
            Currencies = currencies,
            TotalGain = totals.TotalGain,
            TotalLoss = totals.TotalLoss,
            NetResult = totals.NetResult,
            DeferredGain = totals.DeferredGain,
            ReserveAmount = string.Equals(settings.Country, ReserveCountry, StringComparison.Ordinal) ? totals.ReserveAmount : 0m,
            ReverseOn = periodEnd.AddDays(1),
        };
        await revaluations.AddAsync(revaluation, cancellationToken).ConfigureAwait(false);
        foreach (var line in revalued)
        {
            await lines.AddAsync(
                new CurrencyFxRevaluationLine
                {
                    RevaluationId = revaluation.Id,
                    LineType = line.LineType,
                    Currency = line.Currency,
                    Reference = line.Reference,
                    AccountId = line.AccountId,
                    CurrencyBalance = line.CurrencyBalance,
                    BookValue = line.BookValue,
                    ClosingRate = line.ClosingRate,
                    RevaluedValue = line.RevaluedValue,
                    Difference = line.Difference,
                    Result = line.Result,
                    Treatment = line.Treatment,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(revaluation, cancellationToken).ConfigureAwait(false);
    }
}
