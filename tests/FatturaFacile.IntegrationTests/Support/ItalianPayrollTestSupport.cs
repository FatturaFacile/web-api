// <copyright file="ItalianPayrollTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ItalianPayroll;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeding and reading helpers of the Italian payroll HTTP tests.</summary>
public static class ItalianPayrollTestSupport
{
    /// <summary>The route of the module.</summary>
    public const string Root = "/api/v1/italian-payroll";

    /// <summary>The content to give a payslip whose file is not in the vault.</summary>
    public const string LostFile = "<lost-file>";

    /// <summary>Links an employee to a user, so the user reaches the payslips of the employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="userId">The user.</param>
    /// <returns>A task.</returns>
    public static Task LinkEmployeeAsync(this ApiFactory factory, Guid employeeId, Guid userId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var employee = await db.Set<Employee>().IgnoreQueryFilters().SingleAsync(e => e.Id == employeeId);
            employee.UserId = userId;
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds a period.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedPeriodAsync(this ApiFactory factory, Guid tenantId, int year, int month)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var period = new ItalianPayrollPeriod { Year = year, Month = month, ValidationReportJson = /*lang=json,strict*/ """{"errors":0}""" };
            period.AssignTenant(tenantId);
            _ = db.Set<ItalianPayrollPeriod>().Add(period);
            _ = await db.SaveChangesAsync();
            return period.Id;
        });
    }

    /// <summary>Adds a distribution with its documents; a missing file is a document whose file is not in the vault.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="periodId">The period.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="cedolino">The content of the payslip, null for none.</param>
    /// <param name="cu">The content of the certification, null for none.</param>
    /// <param name="net">The net salary.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedDistributionAsync(this ApiFactory factory, Guid tenantId, Guid periodId, Guid employeeId, string? cedolino, string? cu, decimal net = 1500m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedDistributionCoreAsync(factory, tenantId, periodId, employeeId, cedolino, cu, net);
    }

    /// <summary>Reads the download audits of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The audits.</returns>
    public static Task<IReadOnlyList<ItalianPayrollDownloadAudit>> AuditsAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<ItalianPayrollDownloadAudit>>(async db =>
            await db.Set<ItalianPayrollDownloadAudit>().IgnoreQueryFilters().Where(a => EF.Property<Guid?>(a, "TenantId") == tenantId).ToListAsync());
    }

    /// <summary>Reads the distributions of a period.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="periodId">The period.</param>
    /// <returns>The distributions.</returns>
    public static Task<IReadOnlyList<ItalianPayrollDistribution>> DistributionsAsync(this ApiFactory factory, Guid periodId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<ItalianPayrollDistribution>>(async db =>
            await db.Set<ItalianPayrollDistribution>().IgnoreQueryFilters().Where(d => d.PayrollPeriodId == periodId).ToListAsync());
    }

    /// <summary>Reads the accounting import of a period.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="periodId">The period.</param>
    /// <returns>The import, null when there is none.</returns>
    public static Task<ItalianPayrollAccountingImport?> ImportAsync(this ApiFactory factory, Guid periodId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<ItalianPayrollAccountingImport>().IgnoreQueryFilters().SingleOrDefaultAsync(i => i.PayrollPeriodId == periodId));
    }

    /// <summary>Sets the status of a period.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="periodId">The period.</param>
    /// <param name="status">The status.</param>
    /// <returns>A task.</returns>
    public static Task SetPayrollStatusAsync(this ApiFactory factory, Guid periodId, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var period = await db.Set<ItalianPayrollPeriod>().IgnoreQueryFilters().SingleAsync(p => p.Id == periodId);
            period.Status = status;
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Reads a period.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="periodId">The period.</param>
    /// <returns>The stored period.</returns>
    public static Task<ItalianPayrollPeriod> PeriodAsync(this ApiFactory factory, Guid periodId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<ItalianPayrollPeriod>().IgnoreQueryFilters().SingleAsync(p => p.Id == periodId));
    }

    /// <summary>Records the accounting figures of a period without posting them to the ledger.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="periodId">The period.</param>
    /// <param name="tfr">The TFR accrued.</param>
    /// <param name="fund">The part of the TFR paid to a fund.</param>
    /// <returns>A task.</returns>
    public static Task SeedImportAsync(this ApiFactory factory, Guid tenantId, Guid periodId, decimal tfr = 200m, decimal fund = 50m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var figures = new ItalianPayrollAccountingImport
            {
                PayrollPeriodId = periodId,
                TotalGrossWages = 3000m,
                InpsEmployeeWithholding = 300m,
                InpsEmployerContribution = 900m,
                IrpefWithholding = 400m,
                RegionalMunicipalAddizionali = 100m,
                TfrMonthlyAccrual = tfr,
                TfrFondoTesoreriaOrPrevidenza = fund,
                InailAccrual = 20m,
                NetPayable = 2200m,
            };
            figures.AssignTenant(tenantId);
            _ = db.Set<ItalianPayrollAccountingImport>().Add(figures);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Sets the protected tax code and IBAN, the linked user and the net salary of an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="taxCode">The tax code, null to clear it.</param>
    /// <param name="iban">The IBAN, null to clear it.</param>
    /// <param name="userId">The linked user, null for none.</param>
    /// <returns>A task.</returns>
    public static Task SetIdentityAsync(this ApiFactory factory, Guid employeeId, string? taxCode, string? iban, Guid? userId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SetIdentityCoreAsync(factory, employeeId, taxCode, iban, userId);
    }

    /// <summary>Adds a daily time record.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="userId">The user.</param>
    /// <param name="day">The day.</param>
    /// <param name="minutes">The worked minutes.</param>
    /// <param name="open">True for an entry that was started and never closed.</param>
    /// <returns>A task.</returns>
    public static Task SeedTimeAsync(this ApiFactory factory, Guid tenantId, Guid userId, DateOnly day, int minutes, bool open = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var start = day.ToDateTime(new TimeOnly(8, 0), DateTimeKind.Utc);
            var record = new DailyTimeRecord { UserId = userId, WorkDate = day, WorkedMinutes = minutes, StartTime = start, EndTime = open ? null : start.AddMinutes(minutes) };
            record.AssignTenant(tenantId);
            _ = db.Set<DailyTimeRecord>().Add(record);
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Sets the net salary of the distribution of an employee.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="periodId">The period.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="net">The net salary.</param>
    /// <returns>A task.</returns>
    public static Task SetNetAsync(this ApiFactory factory, Guid periodId, Guid employeeId, decimal net)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<ItalianPayrollDistribution>().IgnoreQueryFilters().SingleAsync(d => d.PayrollPeriodId == periodId && d.EmployeeId == employeeId);
            row.NetAmount = net;
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Adds an approved leave request of a category.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="category">The category of the leave type, like "vacation".</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="hoursPerDay">The hours of each day of the request (zero leaves the days and the hours of the request empty).</param>
    /// <returns>A task.</returns>
    public static Task SeedLeaveAsync(this ApiFactory factory, Guid tenantId, Guid employeeId, string category, DateOnly from, DateOnly to, decimal hoursPerDay)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var type = new LeaveType { Code = category[..3].ToUpperInvariant() + Guid.NewGuid().ToString("N")[..4], Name = category, Category = category };
            type.AssignTenant(tenantId);
            _ = db.Set<LeaveType>().Add(type);
            var request = new LeaveRequest
            {
                EmployeeId = employeeId,
                LeaveTypeId = type.Id,
                RequestNumber = "LR" + Guid.NewGuid().ToString("N")[..8],
                StartDate = from,
                EndDate = to,
                TotalDays = hoursPerDay > 0m ? 1m : 0m,
                TotalHours = hoursPerDay,
                Status = LeaveRequestStatuses.Approved,
            };
            request.AssignTenant(tenantId);
            _ = db.Set<LeaveRequest>().Add(request);
            return await db.SaveChangesAsync();
        });
    }

    private static async Task<Guid> SeedDistributionCoreAsync(ApiFactory factory, Guid tenantId, Guid periodId, Guid employeeId, string? cedolino, string? cu, decimal net)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var vault = scope.ServiceProvider.GetRequiredService<IDmsVault>();
        var cedolinoPath = await StoreAsync(vault, tenantId, cedolino);
        var cuPath = await StoreAsync(vault, tenantId, cu);
        return await factory.InGlobalScopeAsync(async db =>
        {
            var distribution = new ItalianPayrollDistribution { PayrollPeriodId = periodId, EmployeeId = employeeId, NetAmount = net };
            distribution.AssignTenant(tenantId);
            distribution.CedolinoPdfDocumentId = Document(db, tenantId, ItalianPayrollDocumentKinds.Cedolino, cedolinoPath);
            distribution.CuPdfDocumentId = Document(db, tenantId, ItalianPayrollDocumentKinds.Cu, cuPath);
            _ = db.Set<ItalianPayrollDistribution>().Add(distribution);
            _ = await db.SaveChangesAsync();
            return distribution.Id;
        });
    }

    private static async Task<string?> StoreAsync(IDmsVault vault, Guid tenantId, string? content) =>
        content switch
        {
            null => null,
            LostFile => "missing/payslip.bin",
            _ => (await vault.StoreAsync(tenantId, Encoding.UTF8.GetBytes(content), CancellationToken.None)).StoragePath,
        };

    private static Guid? Document(DbContext db, Guid tenantId, string kind, string? path)
    {
        if (path is null)
        {
            return null;
        }

        var document = new ItalianPayrollDocument { Kind = kind, Path = path, Sha256 = new string('0', 64), SizeBytes = 1 };
        document.AssignTenant(tenantId);
        _ = db.Set<ItalianPayrollDocument>().Add(document);
        return document.Id;
    }

    private static async Task SetIdentityCoreAsync(ApiFactory factory, Guid employeeId, string? taxCode, string? iban, Guid? userId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            var employee = await db.Set<Employee>().IgnoreQueryFilters().SingleAsync(e => e.Id == employeeId);
            employee.ItalianCodiceFiscale = taxCode is null ? null : protector.Protect(taxCode);
            employee.Iban = iban is null ? null : protector.Protect(iban);
            employee.UserId = userId;
            return await db.SaveChangesAsync();
        });
    }
}
