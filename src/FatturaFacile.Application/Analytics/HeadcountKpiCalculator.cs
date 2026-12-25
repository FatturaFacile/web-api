// <copyright file="HeadcountKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics;

/// <summary>Headcount at the end of the period, rebuilt from hire and termination dates. Aggregates only.</summary>
/// <param name="employees">The employees.</param>
/// <param name="departments">The departments.</param>
public sealed class HeadcountKpiCalculator(IRepository<Employee> employees, IRepository<Department> departments) : IKpiCalculator
{
    private const string CandidateStatus = "candidate";

    /// <inheritdoc/>
    public string Key => AnalyticsVocabulary.Headcount;

    /// <inheritdoc/>
    public string Label => "Headcount";

    /// <inheritdoc/>
    public string Unit => AnalyticsVocabulary.UnitCount;

    /// <inheritdoc/>
    public string Kind => AnalyticsVocabulary.KindPeriod;

    /// <inheritdoc/>
    public string RequiredModule => "hr";

    /// <inheritdoc/>
    public Task<KpiFigure> CalculateAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BuildFigureAsync(period, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<KpiTable> TableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BuildTableAsync(period, limit, cancellationToken);
    }

    private static List<Employee> Employed(IReadOnlyList<Employee> hired, DateOnly asOf) =>
        [.. hired.Where(e => e.TerminationDate is null || e.TerminationDate > asOf)];

    private async Task<KpiTable> BuildTableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        var employed = Employed(await HiredAsync(period.To, cancellationToken).ConfigureAwait(false), period.To);
        var names = (await departments.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id, d => d.Name);
        return new KpiTable(
            ["department", "headcount", "full_time_equivalent"],
            [
                .. employed
                    .GroupBy(e => e.DepartmentId is { } id && names.TryGetValue(id, out var name) ? name : "-", StringComparer.Ordinal)
                    .OrderByDescending(g => g.Count())
                    .ThenBy(g => g.Key, StringComparer.Ordinal)
                    .Take(limit)
                    .Select(g => (IReadOnlyList<object?>)[g.Key, g.Count(), KpiAmounts.Text(g.Sum(e => e.FteRatio))]),
            ]);
    }

    private async Task<KpiFigure> BuildFigureAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        var all = await HiredAsync(period.To, cancellationToken).ConfigureAwait(false);
        var employed = Employed(all, period.To);
        var empty = employed.Count == 0;
        return new KpiFigure(
            empty ? null : KpiAmounts.Text(employed.Count, 0),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["as_of"] = period.To,
                ["full_time_equivalent"] = empty ? null : KpiAmounts.Text(employed.Sum(e => e.FteRatio)),
                ["hires_in_period"] = all.Count(e => e.HireDate >= period.From),
                ["terminations_in_period"] = all.Count(e => e.TerminationDate >= period.From && e.TerminationDate <= period.To),
            });
    }

    private Task<IReadOnlyList<Employee>> HiredAsync(DateOnly asOf, CancellationToken cancellationToken) =>
        employees.ListAsync(e => e.EmploymentStatus != CandidateStatus && e.HireDate <= asOf, cancellationToken);
}
