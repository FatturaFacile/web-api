// <copyright file="CorridorService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>
/// The arm's length corridor monitor: the provider of every active agreement is measured with its profit level indicators,
/// year to date (invoiced runs against the cost incurred, including the cost not yet recharged) and projected to the full year.
/// </summary>
/// <param name="records">The agreements, runs and lines.</param>
/// <param name="studies">The benchmark studies.</param>
/// <param name="costs">The cost collector.</param>
/// <param name="directory">The directory of the entities.</param>
/// <param name="capitals">The invested capital of the responsibility centers.</param>
/// <param name="clock">The clock.</param>
public sealed class CorridorService(
    RunInvoicingRepositories records,
    CorridorStudies studies,
    RunCostCollector costs,
    ConsolidationTenantDirectory directory,
    InvestedCapitalReader capitals,
    IDateTimeProvider clock)
{
    private const int MonthsOfYear = 12;

    /// <summary>Builds the monitor.</summary>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="asOf">The date of the figures; today by default.</param>
    /// <param name="bufferPct">The width of the warning zone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The monitor.</returns>
    public async Task<CorridorMonitorDto> MonitorAsync(int fiscalYear, DateOnly? asOf, decimal? bufferPct, CancellationToken cancellationToken)
    {
        var date = asOf ?? Today();
        var buffer = bufferPct ?? CorridorEvaluator.DefaultBufferPct;
        var (start, end) = (new DateOnly(fiscalYear, 1, 1), new DateOnly(fiscalYear, MonthsOfYear, 31));
        var active = (await records.Agreements.ListAsync(
            a => a.Status == TransferPricingVocabulary.Active && a.EffectiveFrom <= end && (a.EffectiveTo == null || a.EffectiveTo >= start),
            cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.ContractCode, StringComparer.Ordinal)
            .ToList();
        var figures = await FiguresAsync(active, fiscalYear, date, cancellationToken).ConfigureAwait(false);
        var library = await studies.ActiveAsync(cancellationToken).ConfigureAwait(false);
        var names = await directory.NamesAsync([.. active.Select(a => a.RecipientTenantId).Distinct()], cancellationToken).ConfigureAwait(false);
        var capital = await capitals.ByAgreementAsync(active, cancellationToken).ConfigureAwait(false);
        var entries = active.Select(agreement => Entry(
            agreement, fiscalYear, figures[agreement.Id] with { Capital = capital[agreement.Id] }, library, buffer, names.GetValueOrDefault(agreement.RecipientTenantId)));
        return new CorridorMonitorDto(fiscalYear, date, MonthsElapsed(fiscalYear, date), buffer, [.. entries]);
    }

    /// <summary>Gets one indicator of an agreement with its year-end adjustment to the median, as of today.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="indicator">The indicator; the one of the method by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The indicator.</returns>
    public Task<CorridorIndicatorDto> AdjustmentAsync(TransferPricingAgreement agreement, int fiscalYear, string? indicator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return AdjustmentCoreAsync(agreement, fiscalYear, indicator, cancellationToken);
    }

    private static int MonthsElapsed(int fiscalYear, DateOnly asOf)
    {
        var elapsed = asOf.Year > fiscalYear ? MonthsOfYear : asOf.Month;
        return asOf.Year < fiscalYear ? 0 : elapsed;
    }

    private static CorridorEntryDto Entry(
        TransferPricingAgreement agreement,
        int fiscalYear,
        CorridorFigures figures,
        IReadOnlyList<BenchmarkCorridor> library,
        decimal buffer,
        string? recipient)
    {
        var primary = CorridorStudies.PrimaryIndicator(agreement);
        List<string> codes = [CorridorEvaluator.NetCostPlus, CorridorEvaluator.Ros, CorridorEvaluator.Berry];

        // ROCE appears when the method tests it, or when a responsibility center gives the capital to measure it.
        if (figures.Capital > 0m || string.Equals(primary, CorridorEvaluator.Roce, StringComparison.Ordinal))
        {
            codes.Add(CorridorEvaluator.Roce);
        }

        List<CorridorIndicatorDto> indicators = [.. codes.Select(code => Result(agreement, code, fiscalYear, figures, library, buffer))];
        return new CorridorEntryDto
        {
            AgreementId = agreement.Id,
            ContractCode = agreement.ContractCode,
            Title = agreement.Title,
            RecipientTenantId = agreement.RecipientTenantId,
            RecipientName = recipient,
            ServiceCategory = agreement.ServiceCategory,
            TpMethod = agreement.TpMethod,
            Currency = agreement.Currency,
            PrimaryIndicator = primary,
            Alert = indicators.Exists(i => i.Primary
                && (string.Equals(i.Ytd.Status, CorridorEvaluator.Below, StringComparison.Ordinal) || string.Equals(i.Ytd.Status, CorridorEvaluator.Above, StringComparison.Ordinal))),
            Indicators = indicators,
        };
    }

    private static CorridorIndicatorDto Result(
        TransferPricingAgreement agreement,
        string indicator,
        int fiscalYear,
        CorridorFigures figures,
        IReadOnlyList<BenchmarkCorridor> library,
        decimal buffer)
    {
        var study = CorridorStudies.Match(library, agreement, indicator, fiscalYear);
        var revenue = figures.Revenue + figures.PendingEligible + figures.PendingPassThrough + figures.PendingMarkup;
        CorridorAdjustmentDto? adjustment = null;
        var measurable = figures.Capital > 0m || !string.Equals(indicator, CorridorEvaluator.Roce, StringComparison.Ordinal);
        if (study is not null && figures.Eligible > 0m && measurable)
        {
            var required = CorridorEvaluator.MarkupForTarget(indicator, study.MedianValue, figures.Eligible, figures.PassThrough, figures.Capital);
            var amount = required - (figures.Revenue - figures.Eligible - figures.PassThrough);
            adjustment = new CorridorAdjustmentDto(
                study.MedianValue,
                RunAmounts.Format(figures.Eligible + figures.PassThrough + required),
                RunAmounts.Format(amount),
                CorridorEvaluator.Direction(amount));
        }

        return new CorridorIndicatorDto
        {
            AgreementId = agreement.Id,
            FiscalYear = fiscalYear,
            Indicator = indicator,
            Primary = string.Equals(indicator, CorridorStudies.PrimaryIndicator(agreement), StringComparison.Ordinal),
            Corridor = study is null ? null : Study(study),
            Ytd = Position(indicator, figures.Revenue, figures, study, buffer, scale: 1m),
            Projected = Position(indicator, revenue, figures, study, buffer, figures.Factor),
            Adjustment = adjustment,
        };
    }

    private static CorridorStudyDto Study(BenchmarkCorridor source) => new()
    {
        Id = source.Id,
        StudyReference = source.StudyReference,
        SampleSize = source.SampleSize,
        MinValue = source.MinValue,
        Q1Value = source.Q1Value,
        MedianValue = source.MedianValue,
        Q3Value = source.Q3Value,
        MaxValue = source.MaxValue,
    };

    private static CorridorPositionDto Position(string indicator, decimal revenue, CorridorFigures figures, BenchmarkCorridor? study, decimal buffer, decimal scale)
    {
        var profit = revenue - figures.Eligible - figures.PassThrough;
        // The capital is a stock: only the projected ROCE scales the profit to the full year, the other ratios are scale free.
        var measuredProfit = string.Equals(indicator, CorridorEvaluator.Roce, StringComparison.Ordinal) ? profit * scale : profit;
        var value = CorridorEvaluator.Indicator(indicator, measuredProfit, figures.Eligible, figures.PassThrough, figures.Capital);
        var measured = revenue == 0m && figures.Eligible == 0m ? null : value;
        var status = measured is { } known ? Against(known, study, buffer) : CorridorEvaluator.NoData;

        string Scaled(decimal amount) => RunAmounts.Format(Math.Round(amount * scale, 2, MidpointRounding.AwayFromZero));
        return new CorridorPositionDto(Scaled(revenue), Scaled(figures.Eligible), Scaled(figures.PassThrough), Scaled(profit), value, status);
    }

    private static string Against(decimal value, BenchmarkCorridor? study, decimal buffer) =>
        study is null ? CorridorEvaluator.NoBenchmark : CorridorEvaluator.Status(value, study.Q1Value, study.Q3Value, buffer);

    private DateOnly Today() => DateOnly.FromDateTime(clock.UtcNow);

    private async Task<CorridorIndicatorDto> AdjustmentCoreAsync(TransferPricingAgreement agreement, int fiscalYear, string? indicator, CancellationToken cancellationToken)
    {
        var figures = await FiguresAsync([agreement], fiscalYear, Today(), cancellationToken).ConfigureAwait(false);
        var library = await studies.ActiveAsync(cancellationToken).ConfigureAwait(false);
        var capital = await capitals.ByAgreementAsync([agreement], cancellationToken).ConfigureAwait(false);
        var own = figures[agreement.Id] with { Capital = capital[agreement.Id] };
        return Result(agreement, indicator ?? CorridorStudies.PrimaryIndicator(agreement), fiscalYear, own, library, CorridorEvaluator.DefaultBufferPct);
    }

    private async Task<Dictionary<Guid, CorridorFigures>> FiguresAsync(
        IReadOnlyList<TransferPricingAgreement> scope,
        int fiscalYear,
        DateOnly asOf,
        CancellationToken cancellationToken)
    {
        var runIds = (await records.Runs.ListAsync(
            r => r.FiscalYear == fiscalYear && r.Status == TransferPricingRunVocabulary.Invoiced && r.PeriodStart <= asOf,
            cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToList();
        Guid[] ids = [.. scope.Select(a => a.Id)];
        var rows = await records.Lines.ListAsync(l => runIds.Contains(l.RunId) && ids.Contains(l.AgreementId), cancellationToken).ConfigureAwait(false);
        var pending = await PendingAsync(scope, fiscalYear, asOf, cancellationToken).ConfigureAwait(false);
        var months = MonthsElapsed(fiscalYear, asOf);
        var factor = months is > 0 and < MonthsOfYear ? (decimal)MonthsOfYear / months : 1m;
        return scope.ToDictionary(a => a.Id, a =>
        {
            var own = rows.Where(l => l.AgreementId == a.Id).ToList();
            var charged = RunFigures.Of(own);
            var open = pending.GetValueOrDefault(a.Id) ?? new RunFigures(0m, 0m, 0m, 0m);
            return new CorridorFigures(
                own.Sum(l => l.TotalLineAmount),
                charged.Eligible + open.Eligible,
                charged.PassThrough + open.PassThrough,
                open.Markup,
                open.Eligible,
                open.PassThrough,
                factor);
        });
    }

    /// <summary>Allocates the costs that no approved run recharged, one allocation per driver.</summary>
    /// <param name="scope">The agreements.</param>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="asOf">The date of the figures.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    private async Task<Dictionary<Guid, RunFigures>> PendingAsync(
        IReadOnlyList<TransferPricingAgreement> scope,
        int fiscalYear,
        DateOnly asOf,
        CancellationToken cancellationToken)
    {
        var from = new DateOnly(fiscalYear, 1, 1);
        var to = asOf.Year == fiscalYear ? asOf : new DateOnly(fiscalYear, MonthsOfYear, 31);
        var result = new Dictionary<Guid, RunFigures>();
        var none = new Dictionary<string, RunOverride>(StringComparer.Ordinal);
        foreach (var group in scope.GroupBy(a => a.AllocationDriver, StringComparer.Ordinal))
        {
            List<TransferPricingAgreement> list = [.. group];
            var context = new RunContext(list, from, to, 1m, list[0].Currency, TransferPricingRunVocabulary.Monthly, none);
            var collected = await costs.CollectAsync(context, exceptRunId: null, cancellationToken).ConfigureAwait(false);
            RunAllocation allocation;
            try
            {
                allocation = RunAllocationEngine.Allocate(collected, list, 1m, none);
            }
            catch (BusinessRuleViolationException)
            {
                // An incomplete driver key leaves the pending costs out of the monitor instead of failing it.
                continue;
            }

            foreach (var agreement in list)
            {
                result[agreement.Id] = RunFigures.Of(allocation.Lines.Where(l => l.AgreementId == agreement.Id));
            }
        }

        return result;
    }
}
