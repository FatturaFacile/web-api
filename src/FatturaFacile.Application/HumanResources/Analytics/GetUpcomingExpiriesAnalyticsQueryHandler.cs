// <copyright file="GetUpcomingExpiriesAnalyticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Handles <see cref="GetUpcomingExpiriesAnalyticsQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="clock">The clock.</param>
public sealed class GetUpcomingExpiriesAnalyticsQueryHandler(IRepository<Employee> employees, IRepository<EmploymentContract> contracts, TimeProvider clock)
    : IRequestHandler<GetUpcomingExpiriesAnalyticsQuery, UpcomingExpiriesDto>
{
    private const int DefaultDays = 90;

    /// <inheritdoc/>
    public Task<UpcomingExpiriesDto> Handle(GetUpcomingExpiriesAnalyticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private async Task<UpcomingExpiriesDto> HandleCoreAsync(HrAnalyticsFilter filter, CancellationToken cancellationToken)
    {
        var today = HrAnalyticsCalendar.Today(clock);
        var days = filter.Days ?? DefaultDays;
        var until = today.AddDays(days);
        var probations = (await employees.ListAsync(
                x => x.EmploymentStatus != EmploymentStatuses.Terminated && x.ConfirmationDate == null && x.ProbationEndDate >= today && x.ProbationEndDate <= until,
                cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.ProbationEndDate).ThenBy(x => x.EmployeeNumber, StringComparer.Ordinal)
            .Select(x => new ProbationExpiryDto
            {
                EmployeeId = x.Id,
                EmployeeNumber = x.EmployeeNumber,
                FullName = x.FullName,
                DepartmentId = x.DepartmentId,
                ProbationEndDate = x.ProbationEndDate,
                DaysRemaining = x.ProbationEndDate!.Value.DayNumber - today.DayNumber,
            })
            .ToList();
        var ending = (await contracts.ListAsync(x => x.IsActive && x.EndDate >= today && x.EndDate <= until, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.EndDate).ThenBy(x => x.ContractNumber, StringComparer.Ordinal)
            .ToList();
        var ids = ending.Select(x => x.EmployeeId).Distinct().ToList();
        var names = ids.Count == 0
            ? []
            : (await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.FullName);
        return new UpcomingExpiriesDto
        {
            From = today,
            To = until,
            Days = days,
            ProbationEnds = probations,
            ContractExpiries =
            [
                .. ending.Select(x => new ContractExpiryDto
                {
                    ContractId = x.Id,
                    EmployeeId = x.EmployeeId,
                    FullName = names.GetValueOrDefault(x.EmployeeId),
                    ContractNumber = x.ContractNumber,
                    ContractType = x.ContractType,
                    EndDate = x.EndDate!.Value,
                    DaysRemaining = x.EndDate.Value.DayNumber - today.DayNumber,
                }),
            ],
        };
    }
}
