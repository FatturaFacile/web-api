// <copyright file="GetCostAllocationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetCostAllocationQuery"/>.</summary>
/// <param name="runs">The shared steps of the run routes.</param>
/// <param name="employees">The employees.</param>
/// <param name="costCenters">The cost centers.</param>
public sealed class GetCostAllocationQueryHandler(PayrollRuns runs, PayrollEmployees employees, IRepository<CostCenter> costCenters)
    : IRequestHandler<GetCostAllocationQuery, PayrollCostAllocationDto>
{
    /// <inheritdoc/>
    public Task<PayrollCostAllocationDto> Handle(GetCostAllocationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollCostAllocationDto> HandleCoreAsync(GetCostAllocationQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var slips = await runs.PayslipsOfAsync(run.Id, cancellationToken).ConfigureAwait(false);
        var people = await employees.ByIdAsync([.. slips.Select(p => p.EmployeeId).Distinct()], cancellationToken).ConfigureAwait(false);
        var centers = (await costCenters.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(keySelector: c => c.Id);
        var rows = slips
            .GroupBy(p => people.GetValueOrDefault(p.EmployeeId)?.CostCenterId is { } id && centers.ContainsKey(id) ? id : (Guid?)null)
            .Select(group =>
            {
                var center = group.Key is { } id ? centers[id] : null;
                var gross = group.Sum(p => p.GrossSalary);
                var employer = group.Sum(p => p.EmployerContributions);
                return new PayrollCostAllocationRowDto
                {
                    CostCenterId = group.Key,
                    Code = center?.Code,
                    Name = center?.Name,
                    Employees = group.Select(p => p.EmployeeId).Distinct().Count(),
                    GrossSalary = FrontierDecimals.Money(gross),
                    EmployerContributions = FrontierDecimals.Money(employer),
                    TotalCost = FrontierDecimals.Money(gross + employer),
                };
            })
            .OrderBy(r => r.Code is null ? 1 : 0)
            .ThenBy(r => r.Code, StringComparer.Ordinal)
            .ToList();
        return new PayrollCostAllocationDto
        {
            PayrollRunId = run.Id,
            Year = run.Year,
            Month = run.Month,
            Currency = run.Currency,
            Rows = rows,
            TotalCost = FrontierDecimals.Money(slips.Sum(p => p.GrossSalary + p.EmployerContributions)),
        };
    }
}
