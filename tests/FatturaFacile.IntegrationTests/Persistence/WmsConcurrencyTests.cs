// <copyright file="WmsConcurrencyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The guards of concurrent WMS changes: the version token of tasks and the unique wave number.
/// </summary>
/// <param name="factory">The application.</param>
public sealed class WmsConcurrencyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Task_RefusesTheSecondOfTwoConcurrentChanges()
    {
        var world = await factory.SeedInvoicingWorldAsync("WmsRace");
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var id = await factory.AddTaskAsync(world.Tenant, floor.Warehouse, new WmsFloorTask("RACE"));

        _ = await factory.InGlobalScopeAsync(async first =>
        {
            var mine = await first.Set<WmsTask>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(t => t.Id == id);
            _ = await factory.InGlobalScopeAsync(async second =>
            {
                var theirs = await second.Set<WmsTask>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(t => t.Id == id);
                theirs.Start(Guid.NewGuid(), DateTime.UtcNow);
                return await second.SaveChangesAsync();
            });
            mine.Start(Guid.NewGuid(), DateTime.UtcNow);
            _ = await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => first.SaveChangesAsync());
            return 0;
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task WaveNumber_IsUniquePerCompanyAndWithoutCompany(bool withCompany)
    {
        var world = await factory.SeedInvoicingWorldAsync("WmsNumber" + withCompany);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        Guid? company = withCompany ? Guid.NewGuid() : null;

        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            for (var index = 0; index < 2; index++)
            {
                var wave = new WmsWave(floor.Warehouse, null, "WV-2030-0001", 0);
                wave.AssignTenant(world.Tenant);
                wave.AssignCompany(company);
                _ = ctx.Set<WmsWave>().Add(wave);
            }

            _ = await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
            return 0;
        });
    }
}
