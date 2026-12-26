// <copyright file="TrainPaymentModelsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// Handles <see cref="TrainPaymentModelsCommand"/>: the behaviour of every customer with settled invoices comes from the weighted
/// delay between the due date and the last payment; every open receivable is dated with it, a customer without history taking the
/// behaviour of the whole company.
/// </summary>
/// <param name="ledger">The ledgers.</param>
/// <param name="models">The payment models.</param>
/// <param name="collections">The expected collections.</param>
/// <param name="clock">The clock.</param>
public sealed class TrainPaymentModelsCommandHandler(
    ForecastingLedgerReader ledger,
    IRepository<CustomerPaymentModel> models,
    IRepository<InvoiceExpectedCollection> collections,
    IDateTimeProvider clock) : IRequestHandler<TrainPaymentModelsCommand, TrainResultDto>
{
    private const decimal Z80 = 1.2815515655446004m;

    /// <inheritdoc/>
    public Task<TrainResultDto> Handle(TrainPaymentModelsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CustomerPaymentModel model, DelayStatistics statistics, DateTime now)
    {
        var mean = Math.Round((decimal)statistics.Mean, 2, MidpointRounding.AwayFromZero);
        var onTime = Math.Round((decimal)statistics.OnTimeProbability, 4, MidpointRounding.AwayFromZero);
        model.SampleSize = statistics.Count;
        model.AverageDaysLate = mean;
        model.StdDevDaysLate = Math.Round((decimal)statistics.StdDev, 2, MidpointRounding.AwayFromZero);
        model.OnTimePaymentProbability = onTime;
        model.PredictedCollectionDateOffsetDays = (int)Math.Round(statistics.Mean, MidpointRounding.AwayFromZero);
        model.PaymentRiskTier = PaymentRiskTiers.Classify(mean, onTime);
        model.LastTrainedAt = now;
    }

    private async Task<TrainResultDto> HandleCoreAsync(TrainPaymentModelsCommand command, CancellationToken cancellationToken)
    {
        var halfLife = command.HalfLifeDays ?? ForecastingRules.DefaultHalfLifeDays;
        var now = clock.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var since = today.AddMonths(-(command.LookbackMonths ?? ForecastingRules.DefaultLookbackMonths));
        var settled = await ledger.SettledSinceAsync(since, cancellationToken).ConfigureAwait(false);
        var samples = settled.ToLookup(
            s => s.CustomerId,
            s => new DelaySample(s.SettledAt.DayNumber - s.DueDate.DayNumber, Math.Max(0, today.DayNumber - s.SettledAt.DayNumber)));

        var stored = (await models.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.CustomerId);
        foreach (var group in samples)
        {
            var known = stored.TryGetValue(group.Key, out var model);
            model ??= new CustomerPaymentModel { CustomerId = group.Key };
            Apply(model, PaymentDelayStatistics.Compute([.. group], halfLife), now);
            if (known)
            {
                models.Update(model);
            }
            else
            {
                stored.Add(group.Key, model);
                await models.AddAsync(model, cancellationToken).ConfigureAwait(false);
            }
        }

        var fallback = new CustomerPaymentModel();
        Apply(fallback, PaymentDelayStatistics.Compute([.. samples.SelectMany(g => g)], halfLife), now);
        var updated = await DateOpenReceivablesAsync(stored, fallback, now, cancellationToken).ConfigureAwait(false);
        return new TrainResultDto(samples.Count, updated);
    }

    private async Task<int> DateOpenReceivablesAsync(
        Dictionary<Guid, CustomerPaymentModel> behaviours,
        CustomerPaymentModel fallback,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var open = await ledger.OpenReceivablesAsync(cancellationToken).ConfigureAwait(false);
        var existing = (await collections.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToLookup(c => c.InvoiceId);
        foreach (var invoice in open)
        {
            var model = behaviours.GetValueOrDefault(invoice.CustomerId) ?? fallback;
            var spread = Z80 * model.StdDevDaysLate;
            var record = existing[invoice.Id].FirstOrDefault();
            var known = record is not null;
            record ??= new InvoiceExpectedCollection { InvoiceId = invoice.Id };
            record.CustomerId = invoice.CustomerId;
            record.DueDate = invoice.DueDate;
            record.ExpectedCollectionDate = invoice.DueDate.AddDays(model.PredictedCollectionDateOffsetDays);
            record.EarliestCollectionDate = invoice.DueDate.AddDays((int)Math.Round(model.PredictedCollectionDateOffsetDays - spread, MidpointRounding.AwayFromZero));
            record.LatestCollectionDate = invoice.DueDate.AddDays((int)Math.Round(model.PredictedCollectionDateOffsetDays + spread, MidpointRounding.AwayFromZero));
            record.OpenAmount = invoice.OpenAmount;
            record.CalculatedAt = now;
            if (known)
            {
                collections.Update(record);
            }
            else
            {
                await collections.AddAsync(record, cancellationToken).ConfigureAwait(false);
            }
        }

        // Receivables collected since the last training no longer need a date.
        var openIds = open.Select(i => i.Id).ToHashSet();
        foreach (var record in existing.Where(g => !openIds.Contains(g.Key)).SelectMany(g => g))
        {
            collections.Remove(record);
        }

        return open.Count;
    }
}
