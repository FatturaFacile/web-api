// <copyright file="GetItalianTfrLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>
/// Handles <see cref="GetItalianTfrLedgerQuery"/> from the accounting figures of the months of the year. The retained part (accrual minus
/// the part paid to a fund) of each month is revalued up to 31 December for the months that remain: rate = 1.5 percent plus 75 percent of the
/// FOI increase (never below 1.5 percent), taxed 17 percent. It is an estimate of the revaluation of the year; the opening balance of the
/// fund and the revaluation of previous years are not part of the figures.
/// </summary>
/// <param name="periods">The periods.</param>
/// <param name="imports">The accounting imports.</param>
public sealed class GetItalianTfrLedgerQueryHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollAccountingImport> imports)
    : IRequestHandler<GetItalianTfrLedgerQuery, ItalianTfrLedgerDto>
{
    private const int Months = 12;
    private const decimal FixedRate = 1.5m;
    private const decimal IndexShare = 0.75m;
    private const decimal SubstituteTaxRate = 0.17m;

    /// <inheritdoc/>
    public Task<ItalianTfrLedgerDto> Handle(GetItalianTfrLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Text(decimal value) => ItalianPayrollAmounts.Text(value);

    private async Task<ItalianTfrLedgerDto> HandleCoreAsync(GetItalianTfrLedgerQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var legalEntity = request.LegalEntityId;
        var rows = await periods.ListAsync(p => p.Year == year && (legalEntity == null || p.LegalEntityId == legalEntity), cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(p => p.Id).ToList();
        var figures = await imports.ListAsync(i => ids.Contains(i.PayrollPeriodId), cancellationToken).ConfigureAwait(false);
        decimal? rate = request.FoiPercent is { } foi ? FixedRate + (IndexShare * Math.Max(foi, 0m)) : null;
        var months = new List<ItalianTfrLedgerMonthDto>();
        var accrued = 0m;
        var transferred = 0m;
        var retained = 0m;
        var revalued = 0m;
        var taxed = 0m;
        for (var month = 1; month <= Months; month++)
        {
            var own = rows.Where(p => p.Month == month).ToList();
            var ownIds = own.Select(p => p.Id).ToHashSet();
            var accrual = ItalianPayrollAmounts.Round(figures.Where(i => ownIds.Contains(i.PayrollPeriodId)).Sum(i => i.TfrMonthlyAccrual));
            var fund = ItalianPayrollAmounts.Round(figures.Where(i => ownIds.Contains(i.PayrollPeriodId)).Sum(i => i.TfrFondoTesoreriaOrPrevidenza));
            var kept = accrual - fund;
            accrued += accrual;
            transferred += fund;
            retained += kept;
            decimal? revaluation = rate is { } yearly ? ItalianPayrollAmounts.Round(kept * yearly / 100m * (Months - month) / Months) : null;
            decimal? tax = revaluation is { } value ? ItalianPayrollAmounts.Round(value * SubstituteTaxRate) : null;
            revalued += revaluation ?? 0m;
            taxed += tax ?? 0m;
            months.Add(new ItalianTfrLedgerMonthDto(
                month,
                own.Count > 0 ? own.OrderBy(p => p.Id).First().Id : null,
                Text(accrual),
                Text(fund),
                Text(kept),
                Text(retained),
                revaluation is null ? null : Text(revaluation.Value),
                tax is null ? null : Text(tax.Value),
                revaluation is null ? null : Text(revaluation.Value - tax!.Value)));
        }

        var totals = new ItalianTfrLedgerMonthDto(
            Month: 0,
            PeriodId: null,
            Text(accrued),
            Text(transferred),
            Text(retained),
            Text(retained),
            rate is null ? null : Text(revalued),
            rate is null ? null : Text(taxed),
            rate is null ? null : Text(revalued - taxed));
        return new ItalianTfrLedgerDto(
            year,
            legalEntity,
            request.FoiPercent?.ToString("0.##", CultureInfo.InvariantCulture),
            rate?.ToString("0.####", CultureInfo.InvariantCulture),
            months,
            totals);
    }
}
