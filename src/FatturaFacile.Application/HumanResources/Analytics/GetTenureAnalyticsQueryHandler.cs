// <copyright file="GetTenureAnalyticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Handles <see cref="GetTenureAnalyticsQuery"/>.</summary>
/// <param name="roster">The people and the departments.</param>
/// <param name="clock">The clock.</param>
public sealed class GetTenureAnalyticsQueryHandler(HrAnalyticsRoster roster, TimeProvider clock)
    : IRequestHandler<GetTenureAnalyticsQuery, TenureAnalyticsDto>
{
    private const double DaysInYear = 365.25;
    private static readonly string[] Buckets = ["lt_1", "from_1_to_3", "from_3_to_5", "from_5_to_10", "gte_10"];

    /// <inheritdoc/>
    public Task<TenureAnalyticsDto> Handle(GetTenureAnalyticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private static double YearsOf(Employee employee, DateOnly until) =>
        Math.Max(0d, Math.Abs(until.DayNumber - employee.HireDate.DayNumber) / DaysInYear);

    private static string BucketOf(double years) => years switch
    {
        < 1 => Buckets[0],
        < 3 => Buckets[1],
        < 5 => Buckets[2],
        < 10 => Buckets[3],
        _ => Buckets[4],
    };

    private static decimal? Average(IEnumerable<double> years)
    {
        var values = years.ToList();
        return values.Count == 0 ? null : HrAnalyticsCalendar.Round(values.Average());
    }

    private async Task<TenureAnalyticsDto> HandleCoreAsync(HrAnalyticsFilter filter, CancellationToken cancellationToken)
    {
        var asOf = filter.AsOf ?? HrAnalyticsCalendar.Today(clock);
        var employees = await roster.EmployeesAsync(cancellationToken).ConfigureAwait(false);
        var names = await roster.DepartmentNamesAsync(cancellationToken).ConfigureAwait(false);
        var present = employees.Where(x => HrAnalyticsCalendar.IsEmployedOn(x, asOf)).ToList();
        var left = employees.Where(x => x.TerminationDate is { } date && date < asOf).ToList();
        var counts = present.GroupBy(x => BucketOf(YearsOf(x, asOf)), StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Count(), StringComparer.Ordinal);
        return new TenureAnalyticsDto
        {
            AsOf = asOf,
            Employees = present.Count,
            AverageTenureYears = Average(present.Select(x => YearsOf(x, asOf))),
            AverageTenureLeaversYears = Average(left.Select(x => YearsOf(x, x.TerminationDate!.Value))),
            Distribution = [.. Buckets.Select(x => new TenureBucketDto { Bucket = x, Employees = counts.GetValueOrDefault(x) })],
            ByDepartment =
            [
                .. present.GroupBy(x => x.DepartmentId)
                    .OrderBy(x => x.Key)
                    .Select(x => new TenureDepartmentDto
                    {
                        DepartmentId = x.Key,
                        DepartmentName = x.Key is { } id ? names.GetValueOrDefault(id) : null,
                        AverageTenureYears = Average(x.Select(y => YearsOf(y, asOf))),
                    }),
            ],
        };
    }
}
