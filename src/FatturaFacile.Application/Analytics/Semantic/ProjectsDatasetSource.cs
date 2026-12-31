// <copyright file="ProjectsDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Projects with their contract value (in the currency of each project) and progress.</summary>
/// <param name="projects">The projects.</param>
/// <param name="loader">The shared reader.</param>
public sealed class ProjectsDatasetSource(IRepository<PrjProject> projects, SemanticLoader loader) : ISemanticSource
{
    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "projects",
        "Projects",
        "Projects with their contract value (in the currency of each project: group by currency before summing) and progress. The period applies to the planned start date.",
        "projects",
        "planned_start_date",
        [
            new("planned_start_date", "Planned start", SemanticFieldTypes.Date),
            new("project_number", "Project number"),
            new("project", "Project"),
            new("customer", "Customer"),
            new("status", "Status"),
            new("project_type", "Type"),
            new("health_status", "Health"),
            new("currency", "Currency"),
        ],
        [
            new("contract_value", "Contract value", MeasureUnits.Currency),
            new("average_progress", "Average progress", MeasureUnits.Percent, MeasureAggregation.Average),
            new("project_count", "Projects", MeasureUnits.Count, MeasureAggregation.Count),
        ]);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken)
    {
        var (from, to) = SemanticRows.Bounds(window);
        var found = await SemanticLoader
            .ReadAsync(projects, p => p.PlannedStartDate >= from && p.PlannedStartDate <= to, cancellationToken)
            .ConfigureAwait(false);
        var contacts = await loader.ContactsAsync(found.Select(p => p.ContactId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.Select(p => SemanticRows.Row(
                ("planned_start_date", p.PlannedStartDate),
                ("project_number", p.ProjectNumber),
                ("project", p.Name),
                ("customer", contacts.GetValueOrDefault(p.ContactId)?.DisplayName),
                ("status", p.Status),
                ("project_type", p.ProjectType),
                ("health_status", p.HealthStatus),
                ("currency", p.Currency.ToUpperInvariant()),
                ("contract_value", p.ContractValue),
                ("average_progress", p.ProgressPercentage),
                ("project_count", null))),
        ];
    }
}
