// <copyright file="PayrollTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the payroll HTTP tests: rows are written straight to the database.</summary>
public static class PayrollTestSupport
{
    /// <summary>The route of the module.</summary>
    public const string Root = "/api/v1";

    /// <summary>Adds an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="first">The first name.</param>
    /// <param name="last">The last name.</param>
    /// <param name="hired">The hire day.</param>
    /// <param name="terminated">The termination day.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedEmployeeAsync(this ApiFactory factory, Guid tenantId, string first, string last, string hired = "2018-01-01", string? terminated = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var person = new Employee
            {
                EmployeeNumber = "P" + Guid.NewGuid().ToString("N")[..8],
                FirstName = first,
                LastName = last,
                FullName = first + " " + last,
                WorkEmail = first.ToLowerInvariant() + "." + Guid.NewGuid().ToString("N")[..8] + "@example.test",
                HireDate = Day(hired),
                TerminationDate = terminated is null ? null : Day(terminated),
            };
            person.AssignTenant(tenantId);
            _ = db.Set<Employee>().Add(person);
            _ = await db.SaveChangesAsync();
            return person.Id;
        });
    }

    /// <summary>Adds the payroll profile of an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="configure">Sets the fields of the profile.</param>
    /// <returns>A task.</returns>
    public static Task SeedProfileAsync(this ApiFactory factory, Guid tenantId, Guid employeeId, Action<PayrollEmployeeProfile> configure)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(configure);
        return factory.InGlobalScopeAsync(async db =>
        {
            var profile = new PayrollEmployeeProfile { EmployeeId = employeeId };
            configure(profile);
            profile.AssignTenant(tenantId);
            _ = db.Set<PayrollEmployeeProfile>().Add(profile);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds the days of the work location ledger of an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="days">The days: the day, the location and the part of the day.</param>
    /// <returns>A task.</returns>
    public static Task SeedWorkLogsAsync(this ApiFactory factory, Guid tenantId, Guid employeeId, params (string Date, string Location, decimal Fraction)[] days)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            foreach (var (date, location, fraction) in days)
            {
                var row = new PayrollFrontierWorkLog { EmployeeId = employeeId, WorkDate = Day(date), Location = location, DayFraction = fraction };
                row.AssignTenant(tenantId);
                _ = db.Set<PayrollFrontierWorkLog>().Add(row);
            }

            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds the nights away from home of an employee in a year.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="nights">The nights.</param>
    /// <returns>A task.</returns>
    public static Task SeedNightsAsync(this ApiFactory factory, Guid tenantId, Guid employeeId, int year, int nights)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = new PayrollFrontierYear { EmployeeId = employeeId, Year = year, NightsAway = nights };
            row.AssignTenant(tenantId);
            _ = db.Set<PayrollFrontierYear>().Add(row);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds a payroll run with one payslip and its lines.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="period">The calendar year and month.</param>
    /// <param name="status">The status of the run.</param>
    /// <param name="gross">The gross salary.</param>
    /// <param name="lines">The wage type codes with their amounts.</param>
    /// <returns>The identifier of the payslip.</returns>
    public static Task<Guid> SeedPayslipAsync(this ApiFactory factory, Guid tenantId, Guid employeeId, (int Year, int Month) period, string status, decimal gross, params (string Code, decimal Amount)[] lines)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var run = new PayrollRunRecord { Year = period.Year, Month = period.Month, Status = status };
            run.AssignTenant(tenantId);
            var payslip = new PayrollPayslip { PayrollRunId = run.Id, EmployeeId = employeeId, Year = period.Year, Month = period.Month, GrossSalary = gross, WithholdingTaxBasis = gross };
            payslip.AssignTenant(tenantId);
            _ = db.Set<PayrollRunRecord>().Add(run);
            _ = db.Set<PayrollPayslip>().Add(payslip);
            foreach (var (code, amount) in lines)
            {
                var line = new PayrollPayslipLine { PayslipId = payslip.Id, WageTypeCode = code, Amount = amount };
                line.AssignTenant(tenantId);
                _ = db.Set<PayrollPayslipLine>().Add(line);
            }

            _ = await db.SaveChangesAsync();
            return payslip.Id;
        });
    }

    /// <summary>Reads the frozen statements of an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="employeeId">The employee.</param>
    /// <returns>The statements.</returns>
    public static Task<IReadOnlyList<PayrollFrontierTaxStatement>> ReadStatementsAsync(this ApiFactory factory, Guid employeeId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PayrollFrontierTaxStatement>>(async db => await db.Set<PayrollFrontierTaxStatement>().IgnoreQueryFilters().AsNoTracking().Where(s => s.EmployeeId == employeeId).ToListAsync());
    }

    /// <summary>Reads the stored payroll profile of an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="employeeId">The employee.</param>
    /// <returns>The profile.</returns>
    public static Task<PayrollEmployeeProfile> ReadProfileAsync(this ApiFactory factory, Guid employeeId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<PayrollEmployeeProfile>().IgnoreQueryFilters().AsNoTracking().SingleAsync(p => p.EmployeeId == employeeId));
    }

    /// <summary>Reads the municipalities of a code.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="code">The ISTAT code.</param>
    /// <returns>The municipalities, shared and of the companies.</returns>
    public static Task<IReadOnlyList<PayrollFrontierMunicipality>> ReadMunicipalitiesAsync(this ApiFactory factory, string code)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PayrollFrontierMunicipality>>(async db => await db.Set<PayrollFrontierMunicipality>().IgnoreQueryFilters().AsNoTracking().Where(m => m.IstatCode == code).ToListAsync());
    }

    private static DateOnly Day(string text) => DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}
