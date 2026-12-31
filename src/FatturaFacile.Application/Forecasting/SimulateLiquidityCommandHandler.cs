// <copyright file="SimulateLiquidityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// Handles <see cref="SimulateLiquidityCommand"/>: the open receivables dated by the payment behaviour of their customers, the open
/// supplier bills, the recurring items and the statutory calendar of the company country make a daily P10/P50/P90 projection.
/// </summary>
/// <param name="company">The company.</param>
/// <param name="ledger">The ledgers.</param>
/// <param name="openingCash">The cash of the banks and registers.</param>
/// <param name="profiles">The statutory amounts.</param>
/// <param name="recurringItems">The recurring items.</param>
/// <param name="collections">The expected collections.</param>
/// <param name="models">The payment models.</param>
/// <param name="runs">The runs.</param>
/// <param name="clock">The clock.</param>
public sealed class SimulateLiquidityCommandHandler(
    ForecastingCompany company,
    ForecastingLedgerReader ledger,
    OpeningCashReader openingCash,
    StatutoryProfileResolver profiles,
    IRepository<RecurringCashItem> recurringItems,
    IRepository<InvoiceExpectedCollection> collections,
    IRepository<CustomerPaymentModel> models,
    IRepository<LiquidityForecastRun> runs,
    IDateTimeProvider clock) : IRequestHandler<SimulateLiquidityCommand, LiquidityRunDto>
{
    private const int DriverLimit = 5;

    /// <inheritdoc/>
    public Task<LiquidityRunDto> Handle(SimulateLiquidityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LiquidityRunDto> HandleCoreAsync(SimulateLiquidityCommand command, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var horizon = command.HorizonDays!.Value;
        var whatIf = command.WhatIf ?? new WhatIfDto();
        var tenant = await company.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var currency = ForecastingCompany.Currency(tenant);
        var open = (await ledger.OpenReceivablesAsync(cancellationToken).ConfigureAwait(false))
            .Where(i => string.Equals(i.Currency, currency, StringComparison.Ordinal))
            .ToList();
        var expected = (await collections.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToLookup(c => c.InvoiceId);
        var items = await recurringItems.ListAsync(i => i.IsActive && i.Currency == currency, cancellationToken).ConfigureAwait(false);
        var profile = await profiles.ResolveAsync(tenant, today, cancellationToken).ConfigureAwait(false);
        var statutory = StatutoryCalendar.Between(tenant?.Country, today.AddDays(1), today.AddDays(horizon), profile);
        var cash = await openingCash.ReadAsync(currency, cancellationToken).ConfigureAwait(false);
        var days = LiquidityProjector.Project(new ProjectionInput
        {
            Today = today,
            HorizonDays = horizon,
            StartingCash = cash.Total,
            Receivables = open.ConvertAll(i => expected[i.Id].FirstOrDefault() is { } window
                ? new ProjectionReceivable(i.OpenAmount, window.EarliestCollectionDate, window.ExpectedCollectionDate, window.LatestCollectionDate)
                : new ProjectionReceivable(i.OpenAmount, i.DueDate, i.DueDate, i.DueDate)),
            Payables = await ledger.OpenPayablesAsync(currency, cancellationToken).ConfigureAwait(false),
            Recurring = items.SelectMany(item => item.OccurrencesBetween(today.AddDays(1), today.AddDays(horizon))
                .Select(date => new ProjectionPayment(item.Amount, date, string.Equals(item.Direction, ForecastFlow.Inflow, StringComparison.Ordinal)))).ToList(),
            Statutory = statutory,
            WhatIf = whatIf,
        });
        var drivers = await DriversAsync(open, statutory, today, cancellationToken).ConfigureAwait(false);
        var run = new LiquidityForecastRun
        {
            GeneratedAt = now,
            HorizonDays = horizon,
            Currency = currency,
            StartingCashBalance = cash.Total,
            DailyProjectionsJson = ForecastJson.Write(days),
            KeyDriversJson = ForecastJson.Write(drivers),
            WhatIfParametersJson = whatIf.IsNeutral() ? null : ForecastJson.Write(whatIf),
        };
        if (command.Preview != true)
        {
            await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        }

        return new LiquidityRunDto
        {
            Id = run.Id,
            GeneratedAt = now,
            HorizonDays = horizon,
            Currency = currency,
            StartingCashBalance = cash.Total,
            Trough = CashTroughDto.Of(days),
            DailyProjections = days,
            KeyDrivers = drivers,
            WhatIfParameters = whatIf.IsNeutral() ? null : whatIf,
        };
    }

    private async Task<KeyDriversDto> DriversAsync(
        IReadOnlyList<OpenReceivable> open,
        IReadOnlyList<StatutoryEventDto> statutory,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        var overdue = open.Where(i => i.DueDate < today).OrderByDescending(i => i.OpenAmount).Take(DriverLimit).ToList();
        var behaviours = (await models.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.CustomerId);
        var delays = open
            .GroupBy(i => i.CustomerId)
            .Select(g => (Customer: g.Key, Amount: g.Sum(i => i.OpenAmount), Model: behaviours.GetValueOrDefault(g.Key)))
            .Where(e => e.Model is { PredictedCollectionDateOffsetDays: > 0 })
            .OrderByDescending(e => e.Amount * e.Model!.PredictedCollectionDateOffsetDays)
            .Take(DriverLimit)
            .ToList();
        var names = await ledger.CustomerNamesAsync(overdue.Select(i => i.CustomerId).Concat(delays.Select(e => e.Customer)), cancellationToken).ConfigureAwait(false);
        return new KeyDriversDto
        {
            OverdueInvoices = overdue.ConvertAll(i => new OverdueInvoiceDriverDto
            {
                InvoiceId = i.Id,
                InvoiceNumber = i.Number,
                CustomerId = i.CustomerId,
                CustomerName = names.GetValueOrDefault(i.CustomerId),
                DueDate = ForecastingDates.Iso(i.DueDate),
                OpenAmount = i.OpenAmount,
                DaysOverdue = today.DayNumber - i.DueDate.DayNumber,
            }),
            StatutoryLiabilities = [.. statutory.OrderByDescending(e => e.Amount).Take(DriverLimit)],
            CustomerDelays = delays.ConvertAll(e => new CustomerDelayDriverDto
            {
                CustomerId = e.Customer,
                CustomerName = names.GetValueOrDefault(e.Customer),
                OpenAmount = e.Amount,
                PredictedDelayDays = e.Model!.PredictedCollectionDateOffsetDays,
                RiskTier = e.Model.PaymentRiskTier,
                Impact = e.Amount * e.Model.PredictedCollectionDateOffsetDays,
            }),
        };
    }
}
