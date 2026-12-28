// <copyright file="ProjectMarginKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Reports;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics;

/// <summary>Gross margin of the running and completed projects, with the figures of the project report.</summary>
/// <param name="projects">The projects.</param>
/// <param name="profitability">The profitability report of a project.</param>
/// <param name="context">The shared context.</param>
public sealed class ProjectMarginKpiCalculator(IRepository<PrjProject> projects, ProfitabilityReader profitability, KpiContext context) : IKpiCalculator
{
    /// <summary>The projects read for the value: the report of each is computed on demand.</summary>
    private const int MaxProjects = 100;

    private static readonly string[] Statuses = [PrjVocabulary.Active, PrjVocabulary.OnHold, PrjVocabulary.Completed, PrjVocabulary.Closed];

    /// <inheritdoc/>
    public string Key => AnalyticsVocabulary.ProjectMargin;

    /// <inheritdoc/>
    public string Label => "Project margin";

    /// <inheritdoc/>
    public string Unit => AnalyticsVocabulary.UnitCurrency;

    /// <inheritdoc/>
    public string Kind => AnalyticsVocabulary.KindSnapshot;

    /// <inheritdoc/>
    public string RequiredModule => "projects";

    /// <inheritdoc/>
    public async Task<KpiFigure> CalculateAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        var accounting = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var reports = await ReportsAsync(MaxProjects, cancellationToken).ConfigureAwait(false);
        var counted = reports.Where(r => string.Equals(r.Report.Currency, accounting, StringComparison.OrdinalIgnoreCase)).ToList();
        var revenue = counted.Sum(r => r.Report.Revenue.Recognised);
        var margin = counted.Sum(r => r.Report.Margin.GrossMargin);
        var empty = counted.Count == 0;
        return new KpiFigure(
            empty ? null : KpiAmounts.Text(margin),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["currency"] = accounting,
                ["project_count"] = counted.Count,
                ["revenue"] = empty ? null : KpiAmounts.Text(revenue),
                ["margin_percent"] = empty || revenue == 0m ? null : KpiAmounts.Text(margin * 100m / revenue),
                ["excluded_other_currency"] = reports.Count - counted.Count,
                ["loss_making_projects"] = counted.Count(r => r.Report.Margin.GrossMargin < 0m),
            });
    }

    /// <inheritdoc/>
    public async Task<KpiTable> TableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        var reports = await ReportsAsync(limit, cancellationToken).ConfigureAwait(false);
        return new KpiTable(
            ["project_number", "name", "currency", "revenue", "cost", "gross_margin", "margin_percent"],
            [
                .. reports.Select(r => (IReadOnlyList<object?>)[
                    r.Project.ProjectNumber,
                    r.Project.Name,
                    r.Report.Currency,
                    KpiAmounts.Text(r.Report.Revenue.Recognised),
                    KpiAmounts.Text(r.Report.Cost.Actual),
                    KpiAmounts.Text(r.Report.Margin.GrossMargin),
                    r.Report.Margin.GrossMarginPercentage is { } percent ? KpiAmounts.Text(percent) : null,
                ]),
            ]);
    }

    private async Task<List<(PrjProject Project, ProjectProfitabilityDto Report)>> ReportsAsync(int limit, CancellationToken cancellationToken)
    {
        var found = await projects.ListAsync(p => Statuses.Contains(p.Status), cancellationToken).ConfigureAwait(false);
        var reports = new List<(PrjProject Project, ProjectProfitabilityDto Report)>();
        foreach (var project in found.OrderBy(p => p.ProjectNumber, StringComparer.Ordinal).Take(limit))
        {
            var report = await profitability.ReportAsync(project, cancellationToken).ConfigureAwait(false);
            if (report.Revenue.Recognised != 0m || report.Cost.Actual != 0m)
            {
                reports.Add((project, report));
            }
        }

        return reports;
    }
}
