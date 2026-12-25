// <copyright file="WorkforceRegister.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Reads the average workforce from the employee records, on the month ends of the period.</summary>
/// <param name="employees">The employees.</param>
public sealed class WorkforceRegister(IRepository<Employee> employees)
{
    /// <summary>Gets the average workforce.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public async Task<WorkforceFigures> AverageAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var people = await employees.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var points = MonthEnds(from, to);
        var present = points
            .SelectMany(point => people.Where(e => e.HireDate <= point && (e.TerminationDate is null || e.TerminationDate >= point)))
            .ToList();
        var rows = new JsonArray();
        var headcount = 0m;
        var fte = 0m;
        foreach (var group in present.GroupBy(e => string.IsNullOrEmpty(e.EmploymentType) ? "other" : e.EmploymentType, StringComparer.Ordinal))
        {
            var heads = SfMoney.Round((decimal)group.Count() / points.Count);
            var equivalents = SfMoney.Round(group.Sum(e => e.FteRatio) / points.Count);
            headcount += heads;
            fte += equivalents;
            rows.Add(new JsonObject { ["category"] = group.Key, ["average_headcount"] = SfMoney.Text(heads), ["average_fte"] = SfMoney.Text(equivalents) });
        }

        return new WorkforceFigures(rows, headcount, fte);
    }

    private static List<DateOnly> MonthEnds(DateOnly from, DateOnly to)
    {
        var points = new List<DateOnly>();
        for (var month = new DateOnly(from.Year, from.Month, 1); month <= to && points.Count < 12; month = month.AddMonths(1))
        {
            var end = month.AddMonths(1).AddDays(-1);
            points.Add(end < to ? end : to);
        }

        return points;
    }
}
