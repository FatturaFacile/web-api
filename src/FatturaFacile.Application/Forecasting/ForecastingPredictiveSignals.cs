// <copyright file="ForecastingPredictiveSignals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Insights;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// The signals of the predictive insights taken from the forecasting module: the latest liquidity run and the payment models. The
/// reorder candidates stay empty.
/// </summary>
/// <param name="runs">The stored runs.</param>
/// <param name="models">The payment models.</param>
/// <param name="collections">The expected collections.</param>
public sealed class ForecastingPredictiveSignals(
    LiquidityRunReader runs,
    IRepository<CustomerPaymentModel> models,
    IRepository<InvoiceExpectedCollection> collections) : IPredictiveSignals
{
    /// <inheritdoc/>
    public async Task<CashFlowProjection?> CashFlowAsync(int? horizonDays, CancellationToken cancellationToken)
    {
        if (await runs.LatestAsync(runId: null, horizonDays, cancellationToken).ConfigureAwait(false) is not { } run)
        {
            return null;
        }

        var days = ForecastJson.Read<List<DailyProjectionDto>>(run.DailyProjectionsJson);
        return new CashFlowProjection(
            run.Id.ToString("D"),
            run.Currency,
            run.HorizonDays,
            [.. days.Select(d => d.Date)],
            [.. days.Select(d => d.Balance.P10)],
            [.. days.Select(d => d.Balance.P50)],
            [.. days.Select(d => d.Balance.P90)]);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<PaymentBehaviour>> PaymentBehavioursAsync(CancellationToken cancellationToken)
    {
        var rows = await models.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var open = (await collections.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToLookup(c => c.CustomerId, c => c.OpenAmount);
        return rows
            .OrderByDescending(m => PaymentRiskTiers.Severity(m.PaymentRiskTier))
            .ThenByDescending(m => m.AverageDaysLate)
            .Select(m => new PaymentBehaviour(
                m.Id,
                m.CustomerId,
                m.PaymentRiskTier,
                PaymentRiskTiers.Severity(m.PaymentRiskTier),
                m.AverageDaysLate,
                m.OnTimePaymentProbability,
                m.SampleSize,
                open[m.CustomerId].Sum())).ToList();
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ReorderCandidate>> ReorderCandidatesAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ReorderCandidate>>([]);
}
