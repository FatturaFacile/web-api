// <copyright file="GetArt36SettlementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>
/// Handles <see cref="GetArt36SettlementQuery"/>: every period of the year up to the requested one is settled, so that
/// the credit and the debit under the minimum are carried forward.
/// </summary>
/// <param name="activities">The separate activities.</param>
/// <param name="entries">The VAT register lines.</param>
public sealed class GetArt36SettlementQueryHandler(IRepository<SeparateVatActivityArt36> activities, IRepository<ItalianVatRegisterEntry> entries)
    : IRequestHandler<GetArt36SettlementQuery, Art36SettlementDto>
{
    private const string TransferSource = "art36_transfer";

    /// <inheritdoc/>
    public Task<Art36SettlementDto> Handle(GetArt36SettlementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static (DateOnly From, DateOnly To) Range(int year, int period, int months)
    {
        var from = new DateOnly(year, ((period - 1) * months) + 1, 1);
        return (from, from.AddMonths(months).AddDays(-1));
    }

    private static Art36ActivityFiguresDto Figures(IReadOnlyList<ItalianVatRegisterEntry> lines, SeparateVatActivityArt36 activity, DateOnly from, DateOnly to)
    {
        var own = lines.Where(e => e.SeparateVatActivityArt36Id == activity.Id && e.EntryDate >= from && e.EntryDate <= to).ToList();
        var sales = own.Where(e => string.Equals(e.RegisterType, ItalianVatVocabulary.Sales, StringComparison.Ordinal)).ToList();
        var purchases = own.Where(e => string.Equals(e.RegisterType, ItalianVatVocabulary.Purchases, StringComparison.Ordinal)).ToList();

        // An internal transfer between the activities is not an external operation: its VAT counts, its taxable amount does not (VP2 / VP3).
        return Art36SettlementCalculator.SettleActivity(
            sales.Where(static e => !IsTransfer(e)).Sum(e => e.TaxableAmount),
            purchases.Where(static e => !IsTransfer(e)).Sum(e => e.TaxableAmount),
            sales.Sum(e => e.VatAmount),
            purchases.Where(static e => !IsProrated(e)).Sum(e => e.DeductibleVat),
            activity.ProRataDeductionPct,
            purchases.Where(static e => IsProrated(e)).Sum(e => e.DeductibleVat));
    }

    private static bool IsTransfer(ItalianVatRegisterEntry entry) => string.Equals(entry.SourceType, TransferSource, StringComparison.Ordinal);

    private static bool IsProrated(ItalianVatRegisterEntry entry) => string.Equals(entry.NonDeductibleReason, ItalianVatVocabulary.ReasonProRata, StringComparison.Ordinal);

    private async Task<Art36SettlementDto> HandleCoreAsync(GetArt36SettlementQuery request, CancellationToken cancellationToken)
    {
        var periodType = request.PeriodType!;
        var months = string.Equals(periodType, Art36SettlementCalculator.Monthly, StringComparison.Ordinal) ? 1 : 3;
        var year = request.Year!.Value;
        var period = request.Period!.Value;
        if (period > 12 / months)
        {
            throw MultiBranchErrors.PeriodInvalid();
        }

        var active = (await activities.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.ActivityCode, StringComparer.Ordinal)
            .ToList();
        if (active.Count == 0)
        {
            throw MultiBranchErrors.NoActivities();
        }

        var (periodFrom, periodTo) = Range(year, period, months);
        var first = new DateOnly(year, 1, 1);
        var lines = await entries.ListAsync(
            e => e.SeparateVatActivityArt36Id != null && e.EntryDate >= first && e.EntryDate <= periodTo,
            cancellationToken).ConfigureAwait(false);

        var credit = request.OpeningCredit ?? 0m;
        var debit = 0m;
        List<Art36ActivityLedgerDto> rows = [];
        Art36ConsolidatedDto consolidated = null!;
        for (var current = 1; current <= period; current++)
        {
            var (from, to) = Range(year, current, months);
            rows =
            [
                .. active.Select(activity => new Art36ActivityLedgerDto
                {
                    ActivityId = activity.Id,
                    ActivityCode = activity.ActivityCode,
                    AtecoCode = activity.AtecoCode,
                    Description = activity.Description,
                    RegimeType = activity.RegimeType,
                    IsMainActivity = activity.IsMainActivity,
                    Settlement = Figures(lines, activity, from, to),
                }),
            ];
            consolidated = Art36SettlementCalculator.Consolidate([.. rows.Select(r => r.Settlement)], periodType, current, debit, credit);
            credit = consolidated.F24.AmountCredit;
            debit = consolidated.F24.CarriedForwardDebit;
        }

        return new Art36SettlementDto
        {
            Year = year,
            PeriodType = periodType,
            Period = period,
            PeriodFrom = periodFrom,
            PeriodTo = periodTo,
            Activities = rows,
            Consolidated = consolidated,
        };
    }
}
