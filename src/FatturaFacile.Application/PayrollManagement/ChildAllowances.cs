// <copyright file="ChildAllowances.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Works out the child allowances of the employees for a month with the family allowance rates of the canton of work.</summary>
/// <param name="children">The children.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="rates">The family allowance rates.</param>
/// <param name="employees">The employees.</param>
public sealed class ChildAllowances(
    IRepository<PayrollEmployeeChild> children,
    IRepository<PayrollEmployeeProfile> profiles,
    IRepository<PayrollFamilyAllowanceRate> rates,
    PayrollEmployees employees)
{
    private const int ChildAgeLimit = 16;
    private const int EducationFromAge = 15;
    private const int EducationToAge = 25;

    /// <summary>Gives the allowance a child gives right to on the first day of a month.</summary>
    /// <param name="child">The child.</param>
    /// <param name="periodStart">The first day of the month.</param>
    /// <returns>The age and the category.</returns>
    public static (int Age, string Category) Classify(PayrollEmployeeChild child, DateOnly periodStart)
    {
        ArgumentNullException.ThrowIfNull(child);
        var age = periodStart.Year - child.DateOfBirth.Year;
        if (child.DateOfBirth.AddYears(age) > periodStart)
        {
            age--;
        }

        var inEducation = child.InEducation && (child.EducationEndDate is null || child.EducationEndDate >= periodStart);
        if (inEducation && age is >= EducationFromAge and < EducationToAge)
        {
            return (age, ChildAllowanceCategories.Education);
        }

        return (age, age < ChildAgeLimit ? ChildAllowanceCategories.Child : ChildAllowanceCategories.None);
    }

    /// <summary>Builds the overview of a month.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="employeeId">The employee to keep, none for everyone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    public async Task<ChildAllowanceOverviewDto> OverviewAsync(int year, int month, Guid? employeeId, CancellationToken cancellationToken)
    {
        var periodStart = new DateOnly(year, month, 1);
        var periodEnd = periodStart.AddMonths(1).AddDays(-1);
        var rows = await children.ListAsync(c => c.AllowanceEligible && c.DateOfBirth <= periodEnd && (employeeId == null || c.EmployeeId == employeeId), cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(c => c.EmployeeId).Distinct().ToList();
        var known = await employees.ByIdAsync(ids, cancellationToken).ConfigureAwait(false);
        var cantons = (await profiles.ListAsync(p => ids.Contains(p.EmployeeId), cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.EmployeeId)
            .ToDictionary(g => g.Key, g => g.First().WorkCanton?.ToUpperInvariant());
        var valid = await rates.ListAsync(r => r.ValidFrom <= periodEnd, cancellationToken).ConfigureAwait(false);

        var result = new List<ChildAllowanceEmployeeDto>();
        foreach (var group in rows.GroupBy(c => c.EmployeeId))
        {
            if (!known.TryGetValue(group.Key, out var employee))
            {
                continue;
            }

            _ = cantons.TryGetValue(group.Key, out var canton);
            var rate = canton is null
                ? null
                : valid.Where(r => string.Equals(r.Canton, canton, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(r => r.ValidFrom)
                    .ThenBy(r => r.TenantId is null)
                    .FirstOrDefault();
            result.Add(Employee(employee.Id, employee.FullName, canton, rate, group, periodStart));
        }

        var ordered = result.OrderBy(e => e.EmployeeName, StringComparer.OrdinalIgnoreCase).ToList();
        var total = ordered.Sum(e => decimal.Parse(e.MonthlyTotal, System.Globalization.CultureInfo.InvariantCulture));
        return new ChildAllowanceOverviewDto
        {
            Year = year,
            Month = month,
            ChildCount = ordered.Sum(e => e.ChildCount),
            EducationCount = ordered.Sum(e => e.EducationCount),
            MonthlyTotal = FrontierDecimals.Money(total),
            Employees = ordered,
        };
    }

    private static ChildAllowanceEmployeeDto Employee(Guid employeeId, string name, string? canton, PayrollFamilyAllowanceRate? rate, IEnumerable<PayrollEmployeeChild> rows, DateOnly periodStart)
    {
        var list = new List<ChildAllowanceChildDto>();
        var childCount = 0;
        var educationCount = 0;
        var total = 0m;
        foreach (var child in rows.OrderBy(c => c.DateOfBirth).ThenBy(c => c.FirstName, StringComparer.Ordinal))
        {
            var (age, category) = Classify(child, periodStart);
            decimal? amount = null;
            if (string.Equals(category, ChildAllowanceCategories.Child, StringComparison.Ordinal))
            {
                childCount++;
                amount = rate?.ChildAllowance;
            }
            else if (string.Equals(category, ChildAllowanceCategories.Education, StringComparison.Ordinal))
            {
                educationCount++;
                amount = rate?.EducationAllowance;
            }

            total += amount ?? 0m;
            list.Add(new ChildAllowanceChildDto
            {
                ChildId = child.Id,
                FirstName = child.FirstName,
                LastName = child.LastName,
                DateOfBirth = child.DateOfBirth,
                Age = age,
                Category = category,
                MonthlyAmount = amount is null ? null : FrontierDecimals.Money(amount.Value),
            });
        }

        return new ChildAllowanceEmployeeDto
        {
            EmployeeId = employeeId,
            EmployeeName = name,
            WorkCanton = canton,
            RateFound = rate is not null,
            ChildCount = childCount,
            EducationCount = educationCount,
            MonthlyTotal = FrontierDecimals.Money(total),
            Children = list,
        };
    }
}
