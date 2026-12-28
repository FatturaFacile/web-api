// <copyright file="TimesheetsDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Time booked on projects, without employee identity; cost and charge need write access to projects.</summary>
/// <param name="entries">The time entries.</param>
/// <param name="projects">The projects.</param>
public sealed class TimesheetsDatasetSource(
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjProject> projects) : ISemanticSource
{
    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "timesheets",
        "Timesheets",
        "Time booked on projects. No employee identity is exposed; cost and charge figures are visible only to roles that can write project data.",
        "projects",
        "work_date",
        [
            new("work_date", "Work date", SemanticFieldTypes.Date),
            new("project", "Project"),
            new("project_number", "Project number"),
            new("status", "Status"),
            new("role", "Role"),
            new("is_billable", "Billable", SemanticFieldTypes.Boolean),
        ],
        [
            new("hours", "Hours", MeasureUnits.Quantity),
            new("overtime_hours", "Overtime hours", MeasureUnits.Quantity),
            new("billable_hours", "Billable hours", MeasureUnits.Quantity),
            new("total_cost", "Cost", MeasureUnits.Currency, RequiresWrite: true),
            new("total_charge", "Charge", MeasureUnits.Currency, RequiresWrite: true),
            new("entry_count", "Entries", MeasureUnits.Count, MeasureAggregation.Count),
        ]);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken)
    {
        var (from, to) = SemanticRows.Bounds(window);
        var found = await SemanticLoader.ReadAsync(entries, e => e.WorkDate >= from && e.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        var ids = found.Select(e => e.ProjectId).Distinct().ToList();
        var names = (await projects.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return
        [
            .. found.Select(e =>
            {
                var project = names.GetValueOrDefault(e.ProjectId);
                return SemanticRows.Row(
                    ("work_date", e.WorkDate),
                    ("project", project?.Name),
                    ("project_number", project?.ProjectNumber),
                    ("status", e.Status),
                    ("role", e.Role),
                    ("is_billable", e.IsBillable),
                    ("hours", e.HoursWorked),
                    ("overtime_hours", e.OvertimeHours),
                    ("billable_hours", e.IsBillable ? e.HoursWorked : 0m),
                    ("total_cost", e.TotalCost),
                    ("total_charge", e.TotalCharge),
                    ("entry_count", null));
            }),
        ];
    }
}
