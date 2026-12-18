// <copyright file="RpResourceDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Reads employees, contracts and working locations from the human resources.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="departments">The departments.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The current tenant.</param>
public sealed class RpResourceDirectory(
    IRepository<Employee> employees,
    IRepository<EmploymentContract> contracts,
    IRepository<Department> departments,
    IRepository<CostCenter> costCenters,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
{
    private static readonly string[] Unplannable = [EmploymentStatuses.Terminated, "retired", "candidate"];

    /// <summary>The employees with a contract that covers the day, ordered by name.</summary>
    /// <param name="departmentId">The department, or null for all.</param>
    /// <param name="day">The day the contract must cover.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resources.</returns>
    public Task<IReadOnlyList<RpResource>> ResourcesAsync(Guid? departmentId, DateOnly day, CancellationToken cancellationToken) =>
        ResourcesAsync(employeeIds: null, departmentId, day, cancellationToken);

    /// <summary>The employees with a contract that covers the day, optionally restricted to some employees, ordered by name.</summary>
    /// <param name="employeeIds">The employees, or null for all.</param>
    /// <param name="departmentId">The department, or null for all.</param>
    /// <param name="day">The day the contract must cover.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resources.</returns>
    public async Task<IReadOnlyList<RpResource>> ResourcesAsync(IReadOnlyCollection<Guid>? employeeIds, Guid? departmentId, DateOnly day, CancellationToken cancellationToken)
    {
        var covering = await contracts
            .ListAsync(c => c.IsActive && c.StartDate <= day && (c.EndDate == null || c.EndDate >= day), cancellationToken)
            .ConfigureAwait(false);
        var active = employeeIds is null ? covering : [.. covering.Where(c => employeeIds.Contains(c.EmployeeId))];
        if (active.Count == 0)
        {
            return [];
        }

        var byEmployee = active.GroupBy(c => c.EmployeeId).ToDictionary(g => g.Key, g => g.OrderBy(c => c.StartDate).Last());
        var ids = byEmployee.Keys.ToList();
        var found = await employees
            .ListAsync(e => ids.Contains(e.Id) && !Unplannable.Contains(e.EmploymentStatus) && (departmentId == null || e.DepartmentId == departmentId), cancellationToken)
            .ConfigureAwait(false);

        var departmentIds = found.Select(e => e.DepartmentId).OfType<Guid>().Distinct().ToList();
        var costCenterIds = found.Select(e => e.CostCenterId).OfType<Guid>().Distinct().ToList();
        var departmentNames = (await departments.ListAsync(d => departmentIds.Contains(d.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(d => d.Id, d => d.Name);
        var costCenterNames = (await costCenters.ListAsync(c => costCenterIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.Name);
        var tenant = tenantProvider.TenantId is { } tenantId
            ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            : null;
        var country = string.IsNullOrWhiteSpace(tenant?.Country) ? "IT" : tenant.Country;

        var planned = found
            .OrderBy(e => e.FullName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(e => e.Id)
            .Select(e => Resource(
                e,
                byEmployee[e.Id],
                e.DepartmentId is { } department ? departmentNames.GetValueOrDefault(department) : null,
                e.CostCenterId is { } costCenter ? costCenterNames.GetValueOrDefault(costCenter) : null,
                country));
        return [.. planned];
    }

    private static RpResource Resource(Employee employee, EmploymentContract contract, string? departmentName, string? costCenterName, string country) => new()
    {
        EmployeeId = employee.Id,
        FullName = employee.FullName,
        WeeklyHours = RpResourceRules.ContractWeek(contract.WeeklyHours, contract.FtePercentage),
        WorkWeekdays = RpResourceRules.Weekdays(contract.Terms),
        FteRatio = RpResourceRules.FteRatio(contract.FtePercentage),
        HourlyCost = RpResourceRules.HourlyCost(contract.LoadedHourlyCost, contract.HourlyRate, employee.HourlyCostRate),
        DepartmentId = employee.DepartmentId,
        DepartmentName = departmentName,
        CostCenterId = employee.CostCenterId,
        CostCenterName = costCenterName,
        Location = RpResourceRules.Location(employee.Metadata, country),
    };
}
