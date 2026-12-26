// <copyright file="EmployeeBulkSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Employees, export and audit only.</summary>
/// <param name="repository">The employees.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class EmployeeBulkSource(IRepository<Employee> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkReadSource<Employee>(repository, executor, tenant)
{
    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["employees"];

    /// <inheritdoc/>
    protected override IReadOnlyDictionary<string, string?> Read(Employee record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["employee_number"] = record.EmployeeNumber,
            ["first_name"] = record.FirstName,
            ["last_name"] = record.LastName,
            ["work_email"] = record.WorkEmail,
            ["hire_date"] = BulkTextFormat.Date(record.HireDate),
            ["termination_date"] = BulkTextFormat.Date(record.TerminationDate),
            ["base_salary"] = BulkTextFormat.Number(record.BaseAnnualSalary),
            ["currency"] = record.Currency,
        };
    }
}
