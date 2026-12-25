// <copyright file="HeadcountDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Employees by department, status and type. Organisational data only: no salary and no personal details.</summary>
/// <param name="employees">The employees.</param>
/// <param name="departments">The departments.</param>
/// <param name="loader">The shared reader.</param>
public sealed class HeadcountDatasetSource(
    IRepository<Employee> employees,
    IRepository<Department> departments,
    SemanticLoader loader) : ISemanticSource
{
    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "hr_headcount",
        "HR headcount",
        "Employees by department, status and type. Only organisational data: no salary, no personal or contact details. Active means not terminated at the day of the report.",
        "hr",
        PeriodDimension: null,
        [
            new("department", "Department"),
            new("employment_status", "Employment status"),
            new("employment_type", "Employment type"),
            new("hire_date", "Hire date", SemanticFieldTypes.Date),
            new("termination_date", "Termination date", SemanticFieldTypes.Date),
        ],
        [
            new("employee_count", "Employees (all records)", MeasureUnits.Count, MeasureAggregation.Count),
            new("active_headcount", "Active headcount", MeasureUnits.Count, MeasureAggregation.SumOrZero),
            new("active_fte", "Active FTE", MeasureUnits.Quantity, MeasureAggregation.SumOrZero),
        ]);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken)
    {
        var today = await loader.TodayAsync(cancellationToken).ConfigureAwait(false);
        var found = await SemanticLoader.ReadAsync(employees, e => e.EmploymentStatus != "candidate", cancellationToken).ConfigureAwait(false);
        var names = (await departments.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id, d => d.Name);
        var rows = new List<IReadOnlyDictionary<string, object?>>(found.Count);
        foreach (var employee in found)
        {
            var active = employee.TerminationDate is null || employee.TerminationDate > today;
            rows.Add(SemanticRows.Row(
                ("department", employee.DepartmentId is { } id && names.TryGetValue(id, out var name) ? name : "-"),
                ("employment_status", employee.EmploymentStatus),
                ("employment_type", employee.EmploymentType),
                ("hire_date", employee.HireDate),
                ("termination_date", employee.TerminationDate),
                ("employee_count", null),
                ("active_headcount", active ? 1m : 0m),
                ("active_fte", active ? employee.FteRatio : null)));
        }

        return rows;
    }
}
