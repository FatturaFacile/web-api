// <copyright file="PayrollReferenceSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>The shared reference rows of the payroll module.</summary>
public sealed class PayrollReferenceSeederTests
{
    /// <summary>The rows are seeded once, with the figures of the source, and every company sees them.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task SharedRows_AreSeededOnce_AndVisibleToACompany()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(SeedAsync);
        await db.InGlobalScopeAsync(SeedAsync);

        var (annual, rates, legal) = await db.InTenantAsync(Guid.CreateVersion7(), async (context, _) => (
            await context.Set<PayrollAnnualParameter>().IgnoreQueryFilters().OrderBy(p => p.Country).ToListAsync(),
            await context.Set<PayrollFamilyAllowanceRate>().IgnoreQueryFilters().ToListAsync(),
            await context.Set<PayrollLegalParameter>().IgnoreQueryFilters().OrderBy(p => p.Topic).ToListAsync()));

        Assert.Equal(["CH", "IT"], annual.Select(p => p.Country));
        Assert.All(annual, p => Assert.Equal(2026, p.Year));
        Assert.Equal(11, PayrollAnnualParameterJson.Read(annual[0].Parameters).Count);
        Assert.Equal(0.053m, PayrollAnnualParameterJson.Read(annual[0].Parameters)["ahv_employee_rate"]);
        Assert.Equal(31, PayrollAnnualParameterJson.Read(annual[1].Parameters).Count);
        Assert.Equal(56_224m, PayrollAnnualParameterJson.Read(annual[1].Parameters)["inps_first_bracket"]);
        Assert.Equal(26, rates.Select(r => r.Canton).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(26, rates.Count);
        Assert.All(rates, r => Assert.Equal((new DateOnly(2025, 1, 1), 215m, 268m), (r.ValidFrom, r.ChildAllowance, r.EducationAllowance)));
        Assert.Equal(["bad_weather", "short_time_work"], legal.Select(p => p.Topic));
        Assert.Equal(6, PayrollAnnualParameterJson.Read(legal[0].Parameters).Count);
        Assert.Equal(12_350m, PayrollAnnualParameterJson.Read(legal[1].Parameters)["maximum_insured_monthly_salary"]);
    }

    /// <summary>A changed or deleted shared row is left as it is by a new run.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task SharedRows_ThatExist_AreNotOverwrittenOrRestored()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(async context =>
        {
            await SeedAsync(context);
            var annual = await context.Set<PayrollAnnualParameter>().IgnoreQueryFilters().SingleAsync(p => p.Country == "CH");
            annual.Parameters = "{}";
            var rate = await context.Set<PayrollFamilyAllowanceRate>().IgnoreQueryFilters().SingleAsync(r => r.Canton == "TI");
            rate.ChildAllowance = 1m;
            var legal = await context.Set<PayrollLegalParameter>().IgnoreQueryFilters().SingleAsync(p => p.Topic == "bad_weather");
            legal.MarkDeleted(DateTime.UtcNow, by: null);
            _ = await context.SaveChangesAsync();
            await SeedAsync(context);
        });

        await db.InGlobalScopeAsync(async context =>
        {
            Assert.Equal("{}", (await context.Set<PayrollAnnualParameter>().SingleAsync(p => p.Country == "CH")).Parameters);
            Assert.Equal(1m, (await context.Set<PayrollFamilyAllowanceRate>().IgnoreQueryFilters().SingleAsync(r => r.Canton == "TI")).ChildAllowance);
            Assert.Equal(1, await context.Set<PayrollLegalParameter>().IgnoreQueryFilters().CountAsync(p => p.Topic == "bad_weather"));
        });
    }

    private static Task SeedAsync(ApplicationDbContext context) => new PayrollReferenceSeeder(context).SeedAsync(CancellationToken.None);
}
