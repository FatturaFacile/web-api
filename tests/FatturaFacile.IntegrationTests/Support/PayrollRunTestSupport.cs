// <copyright file="PayrollRunTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the payroll run HTTP tests: rows are written straight to the database.</summary>
public static class PayrollRunTestSupport
{
    /// <summary>Changes a stored employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="configure">Sets the fields of the employee.</param>
    /// <returns>A task.</returns>
    public static Task UpdateEmployeeAsync(this ApiFactory factory, Guid employeeId, Action<Employee> configure)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(configure);
        return factory.InGlobalScopeAsync(async db =>
        {
            var person = await db.Set<Employee>().IgnoreQueryFilters().SingleAsync(e => e.Id == employeeId);
            configure(person);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds a department.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="name">The name.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedDepartmentAsync(this ApiFactory factory, Guid tenantId, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var department = new Department { Code = name[..3].ToUpperInvariant(), Name = name };
            department.AssignTenant(tenantId);
            _ = db.Set<Department>().Add(department);
            _ = await db.SaveChangesAsync();
            return department.Id;
        });
    }

    /// <summary>Adds a cost center.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="code">The code.</param>
    /// <param name="name">The name.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedCostCenterAsync(this ApiFactory factory, Guid tenantId, string code, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var center = new CostCenter(code, name);
            center.AssignTenant(tenantId);
            _ = db.Set<CostCenter>().Add(center);
            _ = await db.SaveChangesAsync();
            return center.Id;
        });
    }

    /// <summary>Adds a payroll run with a payslip for each employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="period">The calendar year and month.</param>
    /// <param name="status">The status of the run.</param>
    /// <param name="payslips">The employee, the gross salary, the contributions of the employer and the payout.</param>
    /// <returns>The identifier of the run.</returns>
    public static Task<Guid> SeedRunAsync(this ApiFactory factory, Guid tenantId, (int Year, int Month) period, string status, params (Guid Employee, decimal Gross, decimal Employer, decimal Payout)[] payslips)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var run = new PayrollRunRecord { Year = period.Year, Month = period.Month, Status = status, PaymentDate = new DateOnly(period.Year, period.Month, 25) };
            run.AssignTenant(tenantId);
            _ = db.Set<PayrollRunRecord>().Add(run);
            foreach (var (employee, gross, employer, payout) in payslips)
            {
                var payslip = new PayrollPayslip
                {
                    PayrollRunId = run.Id,
                    EmployeeId = employee,
                    Year = period.Year,
                    Month = period.Month,
                    GrossSalary = gross,
                    WithholdingTaxBasis = gross,
                    EmployerContributions = employer,
                    NetSalary = payout,
                    PayoutAmount = payout,
                };
                payslip.AssignTenant(tenantId);
                _ = db.Set<PayrollPayslip>().Add(payslip);
            }

            _ = await db.SaveChangesAsync();
            return run.Id;
        });
    }
}
