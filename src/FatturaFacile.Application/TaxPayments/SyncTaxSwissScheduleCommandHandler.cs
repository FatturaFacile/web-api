// <copyright file="SyncTaxSwissScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Handles <see cref="SyncTaxSwissScheduleCommand"/> (Laravel "SwissTaxScheduleService::sync"): profit taxes are estimated from the
/// annualised year-to-date profit and capital, VAT from the returns of the year, and the open estimate is spread over the planned
/// installments.
/// </summary>
/// <param name="store">The plans.</param>
/// <param name="schedules">The plans, to add one.</param>
/// <param name="installments">The installments, to add them.</param>
/// <param name="returns">The Swiss VAT returns.</param>
/// <param name="ledger">The ledger reports.</param>
/// <param name="profiles">The fiscal profile.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncTaxSwissScheduleCommandHandler(
    TaxSwissSchedules store,
    IRepository<TaxSwissSchedule> schedules,
    IRepository<TaxSwissInstallment> installments,
    IRepository<SwissVatReturn> returns,
    LedgerReportReader ledger,
    TaxpayerProfiles profiles,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SyncTaxSwissScheduleCommand, TaxSwissScheduleDto>
{
    /// <inheritdoc/>
    public Task<TaxSwissScheduleDto> Handle(SyncTaxSwissScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    private static decimal Estimate(SyncTaxSwissScheduleCommand request, TaxSwissAuthorityRule rule, string level, Dictionary<int, decimal> vat, decimal profit, decimal capital, DateOnly asOf)
    {
        if (string.Equals(level, TaxSwissAuthorityLevels.EstvMwSt, StringComparison.Ordinal))
        {
            return vat.Values.Sum();
        }

        if (string.Equals(level, TaxSwissAuthorityLevels.WithholdingTax, StringComparison.Ordinal))
        {
            return request.EstimatedAmount ?? 0m;
        }

        var projected = asOf.Year == request.TaxYear && request.YtdProfit is null ? profit * 365m / asOf.DayOfYear : profit;
        return Math.Max(0m, Round((Math.Max(0m, projected) * rule.ProfitTaxRate / 100m) + (capital * rule.CapitalTaxPermille / 1000m)));
    }

    /// <summary>"+1:03-31" = 31 March of the year after the tax year.</summary>
    /// <param name="spec">The due date specification.</param>
    /// <param name="year">The tax year.</param>
    /// <returns>The due date.</returns>
    private static DateOnly DueDate(string spec, int year)
    {
        var parts = spec.Split([':', '-'], StringSplitOptions.None);
        var target = year + int.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
        var month = int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
        var day = int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);
        return new DateOnly(target, month, Math.Min(day, DateTime.DaysInMonth(target, month)));
    }

    private async Task<TaxSwissScheduleDto> HandleCoreAsync(SyncTaxSwissScheduleCommand request, CancellationToken cancellationToken)
    {
        var profile = await profiles.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var level = request.AuthorityLevel!;
        var year = request.TaxYear!.Value;
        var canton = (request.CantonCode ?? profile.CantonCode ?? string.Empty).ToUpperInvariant();
        var method = string.Equals(level, TaxSwissAuthorityLevels.EstvMwSt, StringComparison.Ordinal)
            ? request.VatMethod ?? profile.SwissVatMethod
            : TaxpayerSwissVatMethods.NotApplicable;
        if (canton.Length == 0)
        {
            throw TaxPaymentErrors.ProfileMissing();
        }

        var rule = await store.RuleAsync(level, canton, method, year, cancellationToken).ConfigureAwait(false);
        var asOf = request.AsOf ?? store.Today;
        var vat = string.Equals(level, TaxSwissAuthorityLevels.EstvMwSt, StringComparison.Ordinal)
            ? await VatByPeriodAsync(year, cancellationToken).ConfigureAwait(false)
            : [];
        var (profit, capital) = await FiguresAsync(request, level, year, asOf, cancellationToken).ConfigureAwait(false);
        var estimate = Estimate(request, rule, level, vat, profit, capital, asOf);

        var found = await schedules.ListAsync(
            s => s.TaxYear == year && s.CantonCode == canton && s.AuthorityLevel == level && s.VatMethod == method,
            cancellationToken).ConfigureAwait(false);
        TaxSwissSchedule schedule;
        List<TaxSwissInstallment> rows;
        if (found.Count == 0)
        {
            schedule = new TaxSwissSchedule { TaxYear = year, CantonCode = canton, AuthorityLevel = level, VatMethod = method };
            await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
            rows = [];
        }
        else
        {
            schedule = await store.RequireAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
            rows = [.. await store.InstallmentsAsync(schedule.Id, cancellationToken).ConfigureAwait(false)];
        }

        schedule.YtdProfit = profit;
        schedule.YtdCapital = capital;
        schedule.EstimatedFinalTaxLiability = estimate;
        schedule.CompensatoryInterestRate = rule.RemunerativeRate;
        schedule.DefaultInterestRate = rule.DefaultRate;
        schedule.SyncedOn = asOf;
        await SyncInstallmentsAsync(schedule, rows, rule, vat, estimate, cancellationToken).ConfigureAwait(false);
        TaxSwissSchedules.Recompute(schedule, rows, rule, asOf);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(schedule, rows);
    }

    private async Task<Dictionary<int, decimal>> VatByPeriodAsync(int year, CancellationToken cancellationToken)
    {
        var found = await returns.ListAsync(r => r.FiscalYear == year, cancellationToken).ConfigureAwait(false);
        return found
            .GroupBy(r => r.PeriodNumber)
            .ToDictionary(g => g.Key, g => g.Sum(r => Math.Max(0m, r.Box500PayableAmount - r.Box510CreditAmount)));
    }

    private async Task<(decimal Profit, decimal Capital)> FiguresAsync(SyncTaxSwissScheduleCommand request, string level, int year, DateOnly asOf, CancellationToken cancellationToken)
    {
        if (!TaxSwissAuthorityLevels.IsProfitBased(level))
        {
            return (0m, 0m);
        }

        var capital = request.YtdCapital ?? 0m;
        if (request.YtdProfit is { } given)
        {
            return (given, capital);
        }

        var end = asOf.Year == year ? asOf : new DateOnly(year, 12, 31);
        var movements = await ledger.MovementsAsync(new DateOnly(year, 1, 1), end, ReportFilter.From(ledger: null, costCenterId: null, profitCenterId: null, projectId: null), excludeClosing: true, cancellationToken).ConfigureAwait(false);
        var income = StatementSections.Total(movements, [LedgerAccountTypes.Revenue], creditNormal: true)
            - StatementSections.Total(movements, [LedgerAccountTypes.Cogs], creditNormal: false)
            - StatementSections.Total(movements, [LedgerAccountTypes.Expense], creditNormal: false);
        return (Round(income), capital);
    }

    private async Task SyncInstallmentsAsync(TaxSwissSchedule schedule, List<TaxSwissInstallment> rows, TaxSwissAuthorityRule rule, Dictionary<int, decimal> vat, decimal estimate, CancellationToken cancellationToken)
    {
        var dueDates = rule.DueDates.Split(',').Select(spec => DueDate(spec, schedule.TaxYear)).ToList();
        var byNumber = rows.ToDictionary(i => i.InstallmentNumber);
        bool IsPlanned(int number) => !byNumber.TryGetValue(number, out var item) || string.Equals(item.Status, TaxInstallmentStatuses.Planned, StringComparison.Ordinal);

        var settled = rows.Where(i => !string.Equals(i.Status, TaxInstallmentStatuses.Planned, StringComparison.Ordinal)).Sum(i => i.BilledAmount);
        var planned = Enumerable.Range(1, dueDates.Count).Count(IsPlanned);
        var remaining = Math.Max(0m, estimate - settled);
        var share = planned > 0 ? Math.Floor(remaining * 100m / planned) / 100m : 0m;
        var last = planned > 0 ? remaining - (share * (planned - 1)) : 0m;
        var isVat = string.Equals(schedule.AuthorityLevel, TaxSwissAuthorityLevels.EstvMwSt, StringComparison.Ordinal);

        for (var number = 1; number <= dueDates.Count; number++)
        {
            var due = dueDates[number - 1];
            if (!IsPlanned(number))
            {
                byNumber[number].DueDate = due;
                continue;
            }

            var advance = --planned == 0 ? last : share;
            var billed = isVat ? vat.GetValueOrDefault(number) : advance;

            if (byNumber.TryGetValue(number, out var item))
            {
                item.DueDate = due;
                item.BilledAmount = billed;
                continue;
            }

            var added = new TaxSwissInstallment { ScheduleId = schedule.Id, InstallmentNumber = number, DueDate = due, BilledAmount = billed };
            await installments.AddAsync(added, cancellationToken).ConfigureAwait(false);
            rows.Add(added);
        }
    }
}
