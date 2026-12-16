// <copyright file="GetParallelSchedulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>
/// Handles <see cref="GetParallelSchedulesQuery"/> (Laravel "ParallelDepreciationScheduleService::compare"): the charges already calculated
/// of the statutory and the tax book, the projected ones after them, the temporary differences and the Italian incentive installments.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="schedules">The depreciation schedules.</param>
/// <param name="books">The book keeper.</param>
/// <param name="clock">The clock.</param>
public sealed class GetParallelSchedulesQueryHandler(IRepository<ManagedAsset> assets, IRepository<DepreciationSchedule> schedules, AssetBookKeeper books, IDateTimeProvider clock)
    : IRequestHandler<GetParallelSchedulesQuery, ParallelScheduleDto>
{
    private const int MaxPeriods = 120;
    private const string Yearly = "yearly";

    /// <inheritdoc/>
    public Task<ParallelScheduleDto> Handle(GetParallelSchedulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Money(decimal value) => AssetFormat.Money(value);

    private static ParallelBookDto Describe(AssetBook book) => new()
    {
        LedgerType = book.LedgerType,
        FiscalRegime = book.FiscalRegime,
        FiscalRateId = book.FiscalRateId,
        DepreciationMethod = book.DepreciationMethod,
        RatePercent = book.RatePercent is { } rate ? AssetFormat.Rate(rate, 4) : AssetFormat.Rate(BookDepreciationCalculator.AnnualRatePercent(book), 4),
        UsefulLifeMonths = book.UsefulLifeMonths,
        ProRataConvention = book.ProRataConvention,
        FirstYearHalfRate = book.FirstYearHalfRate,
        ImmediateExpensing = book.ImmediateExpensing,
        SwitchToStraightLine = book.SwitchToStraightLine,
        ProMemoriaValue = AssetFormat.OptionalMoney(book.ProMemoriaValue),
        Cost = Money(book.Cost),
        AccumulatedDepreciation = Money(book.AccumulatedDepreciation),
        NetBookValue = Money(book.NetBookValue),
    };

    private static decimal FallbackCost(ManagedAsset asset) => asset.CapitalizedCost > 0m ? asset.CapitalizedCost : asset.AcquisitionCost;

    private static decimal InitialCost(AssetBook book, ManagedAsset asset) =>
        AssetFormat.Round2(book.Cost > 0m ? book.Cost : FallbackCost(asset));

    private async Task<ParallelScheduleDto> HandleCoreAsync(GetParallelSchedulesQuery request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.AssetId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        var type = AssetLookups.PeriodTypes.Contains(request.PeriodType, StringComparer.Ordinal) ? request.PeriodType : Yearly;
        var maxPeriods = Math.Clamp(request.Periods, 1, MaxPeriods);
        var civilBook = await books.BookForAsync(asset, AssetLedgers.Statutory, persist: false, cancellationToken).ConfigureAwait(false);
        var taxBook = await books.BookForAsync(asset, AssetLedgers.Tax, persist: false, cancellationToken).ConfigureAwait(false);
        var civil = await TimelineAsync(asset, civilBook, AssetLedgers.Statutory, type, maxPeriods, cancellationToken).ConfigureAwait(false);
        var tax = await TimelineAsync(asset, taxBook, AssetLedgers.Tax, type, maxPeriods, cancellationToken).ConfigureAwait(false);
        var codes = civil.Keys.Union(tax.Keys, StringComparer.Ordinal).Order(StringComparer.Ordinal).Take(maxPeriods).ToList();
        var incentive = FiscalIncentiveCalculator.Summarize(asset, DateOnly.FromDateTime(clock.UtcNow));
        var civilClosing = InitialCost(civilBook, asset);
        var civilAccumulated = 0m;
        var fiscalClosing = InitialCost(taxBook, asset);
        var fiscalAccumulated = 0m;
        var totalCivil = 0m;
        var totalFiscal = 0m;
        var totalTaxCredit = 0m;
        var totalExtra = 0m;
        List<ParallelRowDto> rows = [];
        foreach (var code in codes)
        {
            _ = civil.TryGetValue(code, out var c);
            _ = tax.TryGetValue(code, out var f);
            var civilOpen = c?.Opening ?? civilClosing;
            var civilDepreciation = c?.Depreciation ?? 0m;
            var civilClose = c?.Closing ?? civilOpen;
            var civilAcc = c?.Accumulated ?? civilAccumulated;
            var fiscalOpen = f?.Opening ?? fiscalClosing;
            var fiscalDepreciation = f?.Depreciation ?? 0m;
            var fiscalClose = f?.Closing ?? fiscalOpen;
            var fiscalAcc = f?.Accumulated ?? fiscalAccumulated;
            civilClosing = civilClose;
            civilAccumulated = civilAcc;
            fiscalClosing = fiscalClose;
            fiscalAccumulated = fiscalAcc;
            var taxCredit = string.Equals(type, Yearly, StringComparison.Ordinal) && incentive.AnnualInstallments.TryGetValue(code[..4], out var installment)
                ? decimal.Parse(installment, CultureInfo.InvariantCulture)
                : 0m;
            var extra = FiscalIncentiveCalculator.ExtraDeductionForCharge(incentive, fiscalDepreciation);
            totalCivil = AssetFormat.Round2(totalCivil + civilDepreciation);
            totalFiscal = AssetFormat.Round2(totalFiscal + fiscalDepreciation);
            totalTaxCredit = AssetFormat.Round2(totalTaxCredit + taxCredit);
            totalExtra = AssetFormat.Round2(totalExtra + extra);
            rows.Add(new ParallelRowDto
            {
                PeriodCode = code,
                IsPostedCivil = c?.IsPosted ?? false,
                IsPostedFiscal = f?.IsPosted ?? false,
                CivilOpening = Money(civilOpen),
                CivilDepreciation = Money(civilDepreciation),
                CivilAccumulated = Money(civilAcc),
                CivilClosing = Money(civilClose),
                FiscalOpening = Money(fiscalOpen),
                FiscalDepreciation = Money(fiscalDepreciation),
                FiscalAccumulated = Money(fiscalAcc),
                FiscalClosing = Money(fiscalClose),
                TemporaryDifference = Money(fiscalDepreciation - civilDepreciation),
                CumulativeTemporaryDifference = Money(civilClose - fiscalClose),
                IncentiveTaxCredit = Money(taxCredit),
                IncentiveExtraDeduction = Money(extra),
            });
        }

        return new ParallelScheduleDto
        {
            AssetId = asset.Id,
            AssetNumber = asset.AssetNumber,
            FiscalJurisdiction = asset.FiscalJurisdiction,
            PeriodType = type,
            Books = new ParallelBooksDto { Statutory = Describe(civilBook), Tax = Describe(taxBook) },
            Incentive = incentive,
            Rows = rows,
            Totals = new ParallelTotalsDto
            {
                CivilDepreciation = Money(totalCivil),
                FiscalDepreciation = Money(totalFiscal),
                TemporaryDifference = Money(totalFiscal - totalCivil),
                IncentiveTaxCredit = Money(totalTaxCredit),
                IncentiveExtraDeduction = Money(totalExtra),
            },
        };
    }

    private async Task<Dictionary<string, ParallelTimelineRow>> TimelineAsync(ManagedAsset asset, AssetBook book, string ledger, string periodType, int maxPeriods, CancellationToken cancellationToken)
    {
        Dictionary<string, ParallelTimelineRow> rows = [with(StringComparer.Ordinal)];
        DateOnly? lastPostedEnd = null;
        var posted = await schedules.ListAsync(s => s.AssetId == asset.Id && s.LedgerType == ledger, cancellationToken).ConfigureAwait(false);
        foreach (var schedule in posted.OrderBy(s => s.PeriodCode, StringComparer.Ordinal))
        {
            var key = string.Equals(periodType, Yearly, StringComparison.Ordinal) ? schedule.PeriodCode[..Math.Min(4, schedule.PeriodCode.Length)] : schedule.PeriodCode;
            rows[key] = rows.TryGetValue(key, out var existing)
                ? existing with { Depreciation = AssetFormat.Round2(existing.Depreciation + schedule.DepreciationAmount), Closing = AssetFormat.Round2(schedule.ClosingBookValue), Accumulated = AssetFormat.Round2(schedule.AccumulatedDepreciation) }
                : new ParallelTimelineRow(AssetFormat.Round2(schedule.OpeningBookValue), AssetFormat.Round2(schedule.DepreciationAmount), AssetFormat.Round2(schedule.ClosingBookValue), AssetFormat.Round2(schedule.AccumulatedDepreciation), IsPosted: true);
            if (DepreciationPeriod.TryParse(schedule.PeriodCode, schedule.PeriodType) is { } period && (lastPostedEnd is null || period.End > lastPostedEnd))
            {
                lastPostedEnd = period.End;
            }
        }

        if (book.IsFullyDepreciated || book.DepreciationStartDate is not { } start)
        {
            return rows;
        }

        var from = lastPostedEnd is { } end ? DepreciationPeriod.Containing(end.AddDays(1), periodType) : DepreciationPeriod.Containing(start, periodType);
        var remainingSlots = Math.Max(1, maxPeriods - rows.Count);
        foreach (var projected in BookDepreciationCalculator.Project(book, from, remainingSlots))
        {
            _ = rows.TryAdd(projected.PeriodCode, new ParallelTimelineRow(projected.OpeningBookValue, projected.DepreciationAmount, projected.ClosingBookValue, projected.AccumulatedDepreciation, IsPosted: false));
        }

        return rows;
    }
}
