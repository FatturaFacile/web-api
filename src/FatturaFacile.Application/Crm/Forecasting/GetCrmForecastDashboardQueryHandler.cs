// <copyright file="GetCrmForecastDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Handles <see cref="GetCrmForecastDashboardQuery"/>.</summary>
/// <param name="deals">The deals.</param>
/// <param name="quotas">The quotas.</param>
/// <param name="people">The people.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCrmForecastDashboardQueryHandler(
    IRepository<CrmOpportunity> deals,
    IRepository<CrmSalesQuota> quotas,
    IWorkflowPeopleDirectory people,
    IDateTimeProvider clock)
    : IRequestHandler<GetCrmForecastDashboardQuery, CrmForecastDashboardDto>
{
    /// <inheritdoc/>
    public Task<CrmForecastDashboardDto> Handle(GetCrmForecastDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static T Range<T>(string key, DateOnly start, int months)
        where T : CrmForecastFiguresDto, new() =>
        new() { Key = key, Label = key, Start = start, End = start.AddMonths(months).AddDays(-1) };

    private async Task<CrmForecastDashboardDto> HandleCoreAsync(GetCrmForecastDashboardQuery request, CancellationToken cancellationToken)
    {
        var granularity = request.Granularity ?? "month";
        var year = request.Year ?? clock.UtcNow.Year;
        var (first, length) = (1, 12);
        if (request.Month is { } month)
        {
            (first, length) = (month, 1);
        }
        else if (request.Quarter is { } quarter)
        {
            (first, length) = (((quarter - 1) * 3) + 1, 3);
        }

        var start = new DateOnly(year, first, 1);
        var end = start.AddMonths(length).AddDays(-1);
        var owner = request.OwnerUserId;
        var pipeline = request.PipelineId;
        var found = await deals.ListAsync(
            d => d.Status != CrmOpportunityStatuses.Cancelled && (owner == null || d.OwnerUserId == owner),
            cancellationToken).ConfigureAwait(false);
        var rows = found.Where(d => CrmForecastMath.Day(d) >= start && CrmForecastMath.Day(d) <= end && (pipeline == null || d.PipelineId == pipeline)).ToList();
        var targets = await quotas.ListAsync(
            q => q.PeriodStart <= end && q.PeriodEnd >= start && (owner == null || q.UserId == owner),
            cancellationToken).ConfigureAwait(false);

        var buckets = new List<CrmForecastFiguresDto>();
        var step = string.Equals(granularity, "quarter", StringComparison.Ordinal) ? 3 : 1;
        for (var offset = 0; offset < length; offset += step)
        {
            var from = start.AddMonths(offset);
            var key = step == 3
                ? string.Create(CultureInfo.InvariantCulture, $"{year}-Q{((from.Month - 1) / 3) + 1}")
                : from.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            buckets.Add(CrmForecastMath.Fill(Range<CrmForecastFiguresDto>(key, from, Math.Min(step, length)), rows, targets));
        }

        var label = string.Create(CultureInfo.InvariantCulture, $"{year}");
        var totals = CrmForecastMath.Fill(Range<CrmForecastTotalsDto>(label, start, length), rows, targets);
        var users = rows.Select(d => d.OwnerUserId).Concat(targets.Select(q => (Guid?)q.UserId)).Distinct().ToList();
        var names = await people.NamesAsync([.. users.Where(u => u is not null).Select(u => u!.Value)], cancellationToken).ConfigureAwait(false);
        var reps = users.Select(user =>
        {
            var rep = Range<CrmForecastRepDto>(label, start, length);
            rep.UserId = user;
            rep.Name = user is { } id && names.TryGetValue(id, out var name) ? name : null;
            return CrmForecastMath.Fill(rep, [.. rows.Where(d => d.OwnerUserId == user)], [.. targets.Where(q => q.UserId == user)]);
        }).OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
        return new CrmForecastDashboardDto(granularity, year, new CrmForecastPeriodDto(start, end), buckets, totals, reps);
    }
}
