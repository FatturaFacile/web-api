// <copyright file="GetLabourCostReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetLabourCostReportQuery"/>.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="payslips">The payslips.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="departments">The departments.</param>
/// <param name="employees">The employees.</param>
public sealed class GetLabourCostReportQueryHandler(
    IRepository<PayrollRunRecord> runs,
    IRepository<PayrollPayslip> payslips,
    IRepository<PayrollEmployeeProfile> profiles,
    IRepository<Department> departments,
    PayrollEmployees employees)
    : IRequestHandler<GetLabourCostReportQuery, PayrollLabourCostDto>
{
    /// <inheritdoc/>
    public Task<PayrollLabourCostDto> Handle(GetLabourCostReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PayrollLabourCostRowDto Row(string? key, string? label, IReadOnlyList<PayrollPayslip> group)
    {
        var gross = group.Sum(p => p.GrossSalary);
        var employer = group.Sum(p => p.EmployerContributions);
        return new PayrollLabourCostRowDto
        {
            Key = key,
            Label = label ?? string.Empty,
            Employees = group.Select(p => p.EmployeeId).Distinct().Count(),
            Payslips = group.Count,
            GrossSalary = FrontierDecimals.Money(gross),
            EmployerContributions = FrontierDecimals.Money(employer),
            TotalCost = FrontierDecimals.Money(gross + employer),
        };
    }

    private async Task<PayrollLabourCostDto> HandleCoreAsync(GetLabourCostReportQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var month = request.Month;
        var closed = await runs.ListAsync(r => r.Year == year && r.Status == PayrollRunStatuses.Final && (month == null || r.Month == month), cancellationToken).ConfigureAwait(false);
        var runIds = closed.Select(r => r.Id).ToList();
        var slips = await payslips.ListAsync(p => runIds.Contains(p.PayrollRunId), cancellationToken).ConfigureAwait(false);
        var ids = slips.Select(p => p.EmployeeId).Distinct().ToList();
        var grouping = string.Equals(request.Grouping, GetLabourCostReportQuery.Sites, StringComparison.Ordinal)
            ? await SitesAsync(ids, cancellationToken).ConfigureAwait(false)
            : await DepartmentsAsync(ids, cancellationToken).ConfigureAwait(false);
        var rows = slips
            .GroupBy(p => grouping.KeyOf(p.EmployeeId), StringComparer.Ordinal)
            .Select(group => Row(group.Key, grouping.LabelOf(group.Key), [.. group]))
            .OrderByDescending(r => decimal.Parse(r.TotalCost, CultureInfo.InvariantCulture))
            .ThenBy(r => r.Label, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var gross = slips.Sum(p => p.GrossSalary);
        var employer = slips.Sum(p => p.EmployerContributions);
        return new PayrollLabourCostDto
        {
            Year = year,
            Month = month,
            GroupBy = request.Grouping,
            Rows = rows,
            TotalEmployees = ids.Count,
            TotalGrossSalary = FrontierDecimals.Money(gross),
            TotalEmployerContributions = FrontierDecimals.Money(employer),
            TotalCost = FrontierDecimals.Money(gross + employer),
        };
    }

    private async Task<Grouping> SitesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var cantons = (await profiles.ListAsync(p => ids.Contains(p.EmployeeId), cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.EmployeeId)
            .ToDictionary(group => group.Key, group => group.First().WorkCanton);
        return new Grouping(id => cantons.GetValueOrDefault(id), key => key);
    }

    private async Task<Grouping> DepartmentsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var people = await employees.ByIdAsync(ids, cancellationToken).ConfigureAwait(false);
        var names = (await departments.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id.ToString(), d => d.Name, StringComparer.Ordinal);
        return new Grouping(id => people.GetValueOrDefault(id)?.DepartmentId?.ToString(), key => key is null ? null : names.GetValueOrDefault(key));
    }

    private sealed record Grouping(Func<Guid, string?> KeyOf, Func<string?, string?> LabelOf);
}
