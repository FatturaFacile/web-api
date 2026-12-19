// <copyright file="GetHeadcountAnalyticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Handles <see cref="GetHeadcountAnalyticsQuery"/>.</summary>
/// <param name="roster">The people and the departments.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="clock">The clock.</param>
public sealed class GetHeadcountAnalyticsQueryHandler(HrAnalyticsRoster roster, IRepository<EmploymentContract> contracts, TimeProvider clock)
    : IRequestHandler<GetHeadcountAnalyticsQuery, HeadcountAnalyticsDto>
{
    private const string Unknown = "unknown";

    /// <inheritdoc/>
    public Task<HeadcountAnalyticsDto> Handle(GetHeadcountAnalyticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private async Task<HeadcountAnalyticsDto> HandleCoreAsync(HrAnalyticsFilter filter, CancellationToken cancellationToken)
    {
        var today = HrAnalyticsCalendar.Today(clock);
        var (from, to) = HrAnalyticsCalendar.RangeOf(filter, today);
        var asOf = filter.AsOf ?? today;
        var employees = await roster.EmployeesAsync(cancellationToken).ConfigureAwait(false);
        var names = await roster.DepartmentNamesAsync(cancellationToken).ConfigureAwait(false);
        var active = await contracts.ListAsync(x => x.IsActive, cancellationToken).ConfigureAwait(false);
        var contractTypes = active.GroupBy(x => x.EmployeeId).ToDictionary(x => x.Key, x => x.First().ContractType);
        var present = employees.Where(x => HrAnalyticsCalendar.IsEmployedOn(x, asOf)).ToList();
        var series = HrAnalyticsCalendar.Periods(from, to, HrAnalyticsGranularities.Month)
            .Select(period => new HeadcountPeriodDto
            {
                Period = period.Label,
                Date = period.End,
                Headcount = employees.Count(x => HrAnalyticsCalendar.IsEmployedOn(x, period.End)),
            })
            .ToList();
        return new HeadcountAnalyticsDto
        {
            AsOf = asOf,
            Total = present.Count,
            ByDepartment =
            [
                .. present.GroupBy(x => x.DepartmentId)
                    .Select(x => new HeadcountDepartmentDto
                    {
                        DepartmentId = x.Key,
                        DepartmentName = x.Key is { } id ? names.GetValueOrDefault(id) : null,
                        Headcount = x.Count(),
                    })
                    .OrderByDescending(x => x.Headcount).ThenBy(x => x.DepartmentId),
            ],
            ByContractType =
            [
                .. present.GroupBy(x => contractTypes.GetValueOrDefault(x.Id) ?? Unknown, StringComparer.Ordinal)
                    .Select(x => new HeadcountContractTypeDto { ContractType = x.Key, Headcount = x.Count() })
                    .OrderByDescending(x => x.Headcount).ThenBy(x => x.ContractType, StringComparer.Ordinal),
            ],
            ByEmploymentType =
            [
                .. present.GroupBy(x => string.IsNullOrEmpty(x.EmploymentType) ? Unknown : x.EmploymentType, StringComparer.Ordinal)
                    .Select(x => new HeadcountEmploymentTypeDto { EmploymentType = x.Key, Headcount = x.Count() })
                    .OrderByDescending(x => x.Headcount).ThenBy(x => x.EmploymentType, StringComparer.Ordinal),
            ],
            Series = series,
        };
    }
}
