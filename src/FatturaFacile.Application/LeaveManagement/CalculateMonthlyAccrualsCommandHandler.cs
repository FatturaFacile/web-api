// <copyright file="CalculateMonthlyAccrualsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Handles <see cref="CalculateMonthlyAccrualsCommand"/>: every employee employed in the month accrues, by each active policy
/// of the country the employee works in, a twelfth of the entitlement (the whole entitlement once for a yearly policy), reduced by
/// the full-time share and by the part of the month employed.
/// </summary>
/// <param name="ledgers">The ledgers.</param>
/// <param name="policies">The policies.</param>
/// <param name="employees">The employees.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CalculateMonthlyAccrualsCommandHandler(
    IRepository<LmAccrualLedger> ledgers,
    IRepository<LmEntitlementPolicy> policies,
    IRepository<Employee> employees,
    LmActors actors,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<CalculateMonthlyAccrualsCommand, LmAccrualRunDto>
{
    private const string PeriodFormat = "{0:D4}-{1:D2}";

    /// <inheritdoc/>
    public Task<LmAccrualRunDto> Handle(CalculateMonthlyAccrualsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static LmAccrualLedger NewLedger(Employee employee, LmEntitlementPolicy policy, int year, IReadOnlyList<LmAccrualLedger> known, DateOnly today)
    {
        var carry = 0m;
        if (known.FirstOrDefault(x => x.EmployeeId == employee.Id && x.FiscalYear == year - 1 && string.Equals(x.LeaveType, policy.LeaveType, StringComparison.Ordinal)) is { } previous)
        {
            carry = Math.Max(0m, LmAccrualRules.Available(previous));
            if (policy.MaxCarryOver is { } cap)
            {
                carry = Math.Min(carry, cap);
            }

            carry = LmDecimal.Round2(carry);
        }

        var fte = policy.ProrateByFte ? LmAccrualRules.FteRatio(employee) : 1m;
        var ledger = new LmAccrualLedger
        {
            EmployeeId = employee.Id,
            PolicyId = policy.Id,
            FiscalYear = year,
            Country = policy.Country,
            LeaveType = policy.LeaveType,
            UnitMode = policy.UnitMode,
            PriorYearCarryOver = carry,
            AnnualEntitlementTarget = LmDecimal.Round2(LmDecimal.Mul(policy.AnnualEntitlement, fte)),
            DeadlineAlertLevel = LmDeadlineAlertLevels.None,
        };
        LmAccrualRules.Refresh(ledger, policy, today);
        return ledger;
    }

    private static void Accrue(LmAccrualLedger ledger, Employee employee, LmEntitlementPolicy policy, Dictionary<string, LmJournalEntryDto> journal, (string Period, DateOnly Start, DateOnly End, DateTimeOffset Now) month)
    {
        var annual = policy.AnnualEntitlement;
        var fte = policy.ProrateByFte ? LmAccrualRules.FteRatio(employee) : 1m;
        var service = policy.ProrateHireTermination ? LmAccrualRules.ServiceFactor(employee, policy, month.Start, month.End) : 1m;
        var monthly = LmDecimal.Mul(LmDecimal.Mul(LmDecimal.Div(annual, 12m), fte), service);
        var yearlyOnce = journal.Count > 0 ? 0m : LmDecimal.Mul(annual, fte);
        var increment = string.Equals(policy.AccrualFrequency, LmAccrualFrequencies.Yearly, StringComparison.Ordinal) ? yearlyOnce : monthly;
        var rounded = LmDecimal.Round2(increment);
        journal[month.Period] = new LmJournalEntryDto
        {
            Amount = rounded,
            FteFactor = LmDecimal.Round2(fte),
            ServiceFactor = LmDecimal.Round2(service),
            CalculatedAt = month.Now.ToString("O", System.Globalization.CultureInfo.InvariantCulture),
        };
        ledger.PolicyId = policy.Id;
        ledger.AnnualEntitlementTarget = LmDecimal.Round2(LmDecimal.Mul(annual, fte));
        ledger.AccruedYtd = LmDecimal.Round2(ledger.AccruedYtd + rounded);
        ledger.LastAccruedPeriod = month.Period;
        ledger.AccrualJournalJson = LmLedgerJson.Serialize(journal);
    }

    private async Task<LmAccrualRunDto> HandleCoreAsync(CalculateMonthlyAccrualsCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var year = request.FiscalYear!.Value;
        var month = request.Month!.Value;
        var period = string.Format(System.Globalization.CultureInfo.InvariantCulture, PeriodFormat, year, month);
        var monthStart = new DateOnly(year, month, 1);
        var monthEnd = new DateOnly(year, month, DateTime.DaysInMonth(year, month));
        var only = request.EmployeeId;
        var country = string.IsNullOrEmpty(request.Country) ? null : request.Country.ToUpperInvariant();
        var candidates = only is { } one
            ? [.. new[] { await employees.GetByIdAsync(one, cancellationToken).ConfigureAwait(false) }.OfType<Employee>()]
            : await employees.ListAsync(x => x.HireDate <= monthEnd, cancellationToken).ConfigureAwait(false);
        var people = candidates.Where(x => x.HireDate <= monthEnd && (x.TerminationDate is null || x.TerminationDate >= monthStart)).ToList();
        var active = (await policies.ListAsync(x => x.IsActive && x.AccrualFrequency != LmAccrualFrequencies.None, cancellationToken).ConfigureAwait(false))
            .Where(x => country is null || string.Equals(x.Country, country, StringComparison.Ordinal))
            .OrderBy(x => x.Code, StringComparer.Ordinal)
            .ToList();
        Guid[] ids = [.. people.Select(x => x.Id)];
        var known = await ledgers.ListAsync(x => ids.Contains(x.EmployeeId) && (x.FiscalYear == year || x.FiscalYear == year - 1), cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var now = clock.GetUtcNow();
        List<LmAccrualLedger> touched = [];
        foreach (var employee in people.OrderBy(x => x.FullName, StringComparer.Ordinal).ThenBy(x => x.Id))
        {
            var employeeCountry = LmAbsenceRules.CountryOf(employee);
            foreach (var policy in active.Where(p => country is not null || string.Equals(p.Country, employeeCountry, StringComparison.Ordinal)))
            {
                var ledger = known.FirstOrDefault(x => x.EmployeeId == employee.Id && x.FiscalYear == year && string.Equals(x.LeaveType, policy.LeaveType, StringComparison.Ordinal));
                if (ledger is null)
                {
                    ledger = NewLedger(employee, policy, year, known, today);
                    await ledgers.AddAsync(ledger, cancellationToken).ConfigureAwait(false);
                    known = [.. known, ledger];
                }
                else
                {
                    ledgers.Update(ledger);
                }

                var journal = new Dictionary<string, LmJournalEntryDto>(LmLedgerJson.Journal(ledger.AccrualJournalJson), StringComparer.Ordinal);
                if (!journal.ContainsKey(period))
                {
                    Accrue(ledger, employee, policy, journal, (period, monthStart, monthEnd, now));
                }

                LmAccrualRules.Refresh(ledger, policy, monthEnd);
                touched.Add(ledger);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var byId = people.ToDictionary(x => x.Id);
        List<LmLedgerDto> views = [.. touched.Select(x => LmViews.Ledger(x, byId.GetValueOrDefault(x.EmployeeId)))];
        return new LmAccrualRunDto { ProcessedLedgers = views.Count, Ledgers = views };
    }
}
