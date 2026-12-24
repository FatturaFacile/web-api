// <copyright file="TaxSwissSchedules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Finds, recomputes and presents the Swiss installment plans of the company.</summary>
/// <param name="schedules">The plans.</param>
/// <param name="installments">The installments.</param>
/// <param name="rules">The authority rules.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class TaxSwissSchedules(
    IRepository<TaxSwissSchedule> schedules,
    IRepository<TaxSwissInstallment> installments,
    IRepository<TaxSwissAuthorityRule> rules,
    IMapper mapper,
    TimeProvider time)
{
    /// <summary>Gets today.</summary>
    public DateOnly Today => DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);

    /// <summary>Recomputes the overdue status, the advances paid, the balance and the interest. The caller saves.</summary>
    /// <param name="schedule">The plan.</param>
    /// <param name="rows">The installments.</param>
    /// <param name="rule">The rule.</param>
    /// <param name="asOf">The day of the computation.</param>
    public static void Recompute(TaxSwissSchedule schedule, IReadOnlyList<TaxSwissInstallment> rows, TaxSwissAuthorityRule rule, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        ArgumentNullException.ThrowIfNull(rows);
        foreach (var item in rows.Where(i => string.Equals(i.Status, TaxInstallmentStatuses.Planned, StringComparison.Ordinal) || string.Equals(i.Status, TaxInstallmentStatuses.Billed, StringComparison.Ordinal)))
        {
            if (item.BilledAmount > 0m && item.DueDate < asOf && item.PaidAmount < item.BilledAmount)
            {
                item.Status = TaxInstallmentStatuses.Overdue;
            }
        }

        var interest = TaxSwissInterest.Calculate(rows, asOf, rule);
        schedule.PaidAdvancesTotal = rows.Sum(i => i.PaidAmount);
        schedule.EstimatedBalanceDelta = schedule.EstimatedFinalTaxLiability - schedule.PaidAdvancesTotal;
        schedule.RemunerativeInterest = interest.Remunerative;
        schedule.DefaultInterest = interest.Default;
        schedule.CalculatedInterestDelta = interest.Remunerative - interest.Default;
    }

    /// <summary>Lists the issues of the installments.</summary>
    /// <param name="rows">The installments.</param>
    /// <returns>The issues.</returns>
    public static IReadOnlyList<TaxF24IssueDto> Issues(IReadOnlyList<TaxSwissInstallment> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var issues = new List<TaxF24IssueDto>();
        foreach (var item in rows)
        {
            var path = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"installments.{item.InstallmentNumber}");
            var number = ("number", item.InstallmentNumber.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (string.Equals(item.Status, TaxInstallmentStatuses.Overdue, StringComparison.Ordinal))
            {
                issues.Add(TaxF24Rules.Issue(path, "CH_INSTALLMENT_OVERDUE", number, ("due", item.DueDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))));
            }

            if (item.BilledAmount > item.PaidAmount && item.QrBillPayload is null)
            {
                issues.Add(TaxF24Rules.Issue(path, "CH_QR_BILL_MISSING", number));
            }
        }

        return issues;
    }

    /// <summary>Gets a plan of the company.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked plan.</returns>
    public Task<TaxSwissSchedule> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>Lists the tracked installments of a plan by number.</summary>
    /// <param name="scheduleId">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The installments.</returns>
    public Task<IReadOnlyList<TaxSwissInstallment>> InstallmentsAsync(Guid scheduleId, CancellationToken cancellationToken) => InstallmentsCoreAsync(scheduleId, cancellationToken);

    /// <summary>Gets the rule of an authority level and tax year; a cantonal rule wins over the federal one.</summary>
    /// <param name="level">The authority level.</param>
    /// <param name="canton">The canton.</param>
    /// <param name="vatMethod">The VAT method.</param>
    /// <param name="taxYear">The tax year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    public Task<TaxSwissAuthorityRule> RuleAsync(string level, string? canton, string? vatMethod, int taxYear, CancellationToken cancellationToken) =>
        RuleCoreAsync(level, canton, vatMethod, taxYear, cancellationToken);

    /// <summary>Recomputes a plan with its current rule, as of today. The caller saves.</summary>
    /// <param name="schedule">The plan.</param>
    /// <param name="rows">The installments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecomputeTodayAsync(TaxSwissSchedule schedule, IReadOnlyList<TaxSwissInstallment> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        return RecomputeTodayCoreAsync(schedule, rows, cancellationToken);
    }

    /// <summary>Presents a plan with its installments.</summary>
    /// <param name="schedule">The plan.</param>
    /// <param name="rows">The installments.</param>
    /// <returns>The DTO.</returns>
    public TaxSwissScheduleDto Present(TaxSwissSchedule schedule, IEnumerable<TaxSwissInstallment> rows) =>
        mapper.Map<TaxSwissScheduleDto>(schedule) with
        {
            Installments = [.. rows.OrderBy(i => i.InstallmentNumber).Select(mapper.Map<TaxSwissInstallmentDto>)],
        };

    private async Task<TaxSwissSchedule> RequireCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var schedule = await schedules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return schedule is { IsDeleted: false } ? schedule : throw TaxPaymentErrors.ScheduleNotFound();
    }

    private async Task<IReadOnlyList<TaxSwissInstallment>> InstallmentsCoreAsync(Guid scheduleId, CancellationToken cancellationToken)
    {
        var found = await installments.ListAsync(i => i.ScheduleId == scheduleId, cancellationToken).ConfigureAwait(false);
        var tracked = new List<TaxSwissInstallment>(found.Count);
        foreach (var item in found.OrderBy(i => i.InstallmentNumber))
        {
            tracked.Add(await installments.GetByIdAsync(item.Id, cancellationToken).ConfigureAwait(false) ?? item);
        }

        return tracked;
    }

    private async Task<TaxSwissAuthorityRule> RuleCoreAsync(string level, string? canton, string? vatMethod, int taxYear, CancellationToken cancellationToken)
    {
        var found = await rules.ListAsync(
            r => r.AuthorityLevel == level && r.TaxYearFrom <= taxYear && (r.TaxYearTo == null || r.TaxYearTo >= taxYear),
            cancellationToken).ConfigureAwait(false);
        var matching = vatMethod is null || string.Equals(vatMethod, TaxpayerSwissVatMethods.NotApplicable, StringComparison.Ordinal)
            ? [.. found]
            : found.Where(r => string.Equals(r.VatMethod, vatMethod, StringComparison.Ordinal)).ToList();
        return matching.Find(r => string.Equals(r.CantonCode, canton, StringComparison.OrdinalIgnoreCase))
            ?? matching.Find(r => r.CantonCode is null)
            ?? matching.FirstOrDefault()
            ?? throw TaxPaymentErrors.SwissRuleMissing(level, canton);
    }

    private async Task RecomputeTodayCoreAsync(TaxSwissSchedule schedule, IReadOnlyList<TaxSwissInstallment> rows, CancellationToken cancellationToken)
    {
        var rule = await RuleCoreAsync(schedule.AuthorityLevel, schedule.CantonCode, schedule.VatMethod, schedule.TaxYear, cancellationToken).ConfigureAwait(false);
        Recompute(schedule, rows, rule, Today);
    }
}
