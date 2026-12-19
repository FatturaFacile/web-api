// <copyright file="GetPositionsAnalyticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Handles <see cref="GetPositionsAnalyticsQuery"/>.</summary>
/// <param name="roster">The people and the departments.</param>
/// <param name="positions">The positions.</param>
/// <param name="postings">The job postings.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPositionsAnalyticsQueryHandler(HrAnalyticsRoster roster, IRepository<Position> positions, IRepository<JobPosting> postings, TimeProvider clock)
    : IRequestHandler<GetPositionsAnalyticsQuery, PositionsAnalyticsDto>
{
    /// <inheritdoc/>
    public Task<PositionsAnalyticsDto> Handle(GetPositionsAnalyticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private async Task<PositionsAnalyticsDto> HandleCoreAsync(HrAnalyticsFilter filter, CancellationToken cancellationToken)
    {
        var asOf = filter.AsOf ?? HrAnalyticsCalendar.Today(clock);
        var employees = await roster.EmployeesAsync(cancellationToken).ConfigureAwait(false);
        var filled = employees
            .Where(x => x.PositionId is not null && HrAnalyticsCalendar.IsEmployedOn(x, asOf))
            .GroupBy(x => x.PositionId!.Value)
            .ToDictionary(x => x.Key, x => x.Count());
        var open = await postings.ListAsync(x => x.Status == JobPostingStatuses.Open, cancellationToken).ConfigureAwait(false);
        var postingsByPosition = open
            .Where(x => x.PositionId is not null)
            .GroupBy(x => x.PositionId!.Value)
            .ToDictionary(x => x.Key, x => x.Count());
        var rows = (await positions.ListAsync(x => x.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.Code, StringComparer.Ordinal)
            .Select(x => new PositionHeadcountDto
            {
                PositionId = x.Id,
                Code = x.Code,
                Title = x.Title,
                DepartmentId = x.DepartmentId,
                Budget = x.HeadcountBudget,
                Filled = filled.GetValueOrDefault(x.Id),
                Open = Math.Max(0, x.HeadcountBudget - filled.GetValueOrDefault(x.Id)),
                OpenPostings = postingsByPosition.GetValueOrDefault(x.Id),
            })
            .ToList();
        return new PositionsAnalyticsDto
        {
            AsOf = asOf,
            Budget = rows.Sum(x => x.Budget),
            Filled = rows.Sum(x => x.Filled),
            Open = rows.Sum(x => x.Open),
            OpenJobPostings = open.Count,
            Positions = rows,
        };
    }
}
