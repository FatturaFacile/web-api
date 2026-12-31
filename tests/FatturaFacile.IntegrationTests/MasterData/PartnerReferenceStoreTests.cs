// <copyright file="PartnerReferenceStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterData;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Infrastructure.MasterData;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.MasterData;

/// <summary>
/// The partner columns of the whole model: counting them and moving them to the survivor of a merge.
/// </summary>
public sealed class PartnerReferenceStoreTests
{
    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly Guid Absorbed = Guid.NewGuid();

    private static readonly Guid Survivor = Guid.NewGuid();

    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public async Task Rows_AreCountedMovedAndKeptWhenTheyCollideOrAreHistory()
    {
        await using var db = await DatabaseAsync();
        var company = Guid.NewGuid();
        await db.InTenantAsync(Tenant, async (context, _) =>
        {
            var subledger = new CustomerSubledgerItem(Absorbed, Guid.NewGuid(), Day, Day, 10m);
            context.AddRange(
                new CustomerCollectionRating { CustomerId = Absorbed },
                new CustomerCollectionRating { CustomerId = Survivor },
                new ContactChannelPreference { ContactId = Absorbed, Channel = "email" },
                new ContactChannelPreference { ContactId = Absorbed, Channel = "sms" },
                new ContactChannelPreference { ContactId = Survivor, Channel = "email" },
                new PortalActivityLog(Absorbed, Guid.NewGuid(), "login", "192.0.2.1"),
                subledger);
            context.Entry(subledger).Property(s => s.CompanyId).CurrentValue = company;
            return await context.SaveChangesAsync();
        });

        var counts = await db.InTenantAsync(Tenant, (context, _) => new EfPartnerReferenceStore(context).CountAsync([Absorbed, Guid.NewGuid()], default));

        Assert.All(counts, c => Assert.Equal(Absorbed, c.PartnerId));
        Assert.Equal(5, counts.Sum(c => c.Count));

        var refused = await Assert.ThrowsAsync<ForbiddenAccessException>(() => db.InTenantAsync(Tenant, (context, _) =>
            new EfPartnerReferenceStore(context).RepointAsync(Request(allowed: [Guid.NewGuid()]), default)));
        Assert.Equal("mdm_merge_outside_company_scope", refused.Code);

        var result = await db.InTenantAsync(Tenant, async (context, _) =>
        {
            var repointed = await new EfPartnerReferenceStore(context).RepointAsync(Request(allowed: [company]), default);
            await context.SaveChangesAsync();
            return repointed;
        });

        // The SMS preference and the open item move; the rating and the e-mail preference collide; the log is history.
        Assert.Equal(2, result.Moved.Sum(c => c.Count));
        Assert.Equal(3, result.Retained.Sum(c => c.Count));
        var left = await db.InTenantAsync(Tenant, (context, _) => new EfPartnerReferenceStore(context).CountAsync([Absorbed], default));
        Assert.Equal(3, left.Sum(c => c.Count));
        Assert.Equal(1, await db.InTenantAsync(Tenant, (context, _) => context.Set<CustomerSubledgerItem>().CountAsync(s => s.CustomerId == Survivor)));
    }

    [Theory]
    [InlineData(false, false, false, 1)]
    [InlineData(true, true, false, 1)]
    [InlineData(false, true, true, 0)]
    [InlineData(true, false, false, 1)]
    public async Task SupplierColumns_FollowTheSupplierProfileOfTheSurvivor(bool survivorHasProfile, bool absorbedHasProfile, bool profileIsTheContact, int moved)
    {
        await using var db = await DatabaseAsync();
        var survivorSupplier = survivorHasProfile ? Guid.NewGuid() : (Guid?)null;
        Guid? absorbedSupplier = null;
        if (absorbedHasProfile)
        {
            absorbedSupplier = profileIsTheContact ? Absorbed : Guid.NewGuid();
        }

        await db.InTenantAsync(Tenant, async (context, _) =>
        {
            context.Add(new ManagedAsset { SupplierId = Absorbed, AssetNumber = "A-1", CategoryId = Guid.NewGuid() });
            return await context.SaveChangesAsync();
        });

        var result = await db.InTenantAsync(Tenant, async (context, _) =>
        {
            var request = new PartnerRepointRequest(Survivor, Absorbed, survivorSupplier, absorbedSupplier, AllowedCompanyIds: null);
            var repointed = await new EfPartnerReferenceStore(context).RepointAsync(request, default);
            await context.SaveChangesAsync();
            return repointed;
        });

        Assert.Equal(moved, result.Moved.Sum(c => c.Count));
        var target = survivorSupplier ?? Survivor;
        var holder = moved == 0 ? Absorbed : target;
        Assert.Equal(holder, await db.InTenantAsync(Tenant, (context, _) => context.Set<ManagedAsset>().Select(a => a.SupplierId).SingleAsync()));
    }

    [Fact]
    public async Task ASupplierWithItsOwnProfiles_IsMovedInBothIdentifiers()
    {
        await using var db = await DatabaseAsync();
        var survivorSupplier = Guid.NewGuid();
        var absorbedSupplier = Guid.NewGuid();
        await db.InTenantAsync(Tenant, async (context, _) =>
        {
            context.Add(new ManagedAsset { SupplierId = absorbedSupplier, AssetNumber = "A-2", CategoryId = Guid.NewGuid() });
            return await context.SaveChangesAsync();
        });

        var result = await db.InTenantAsync(Tenant, (context, _) =>
            new EfPartnerReferenceStore(context).RepointAsync(new PartnerRepointRequest(Survivor, Absorbed, survivorSupplier, absorbedSupplier, null), default));

        Assert.Equal(1, result.Moved.Sum(c => c.Count));
        Assert.Empty(result.Retained);
    }

    [Fact]
    public async Task Arguments_AreRequired()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);

        await db.InTenantAsync(Tenant, async (context, _) =>
        {
            var store = new EfPartnerReferenceStore(context);
            await Assert.ThrowsAsync<ArgumentNullException>(() => store.CountAsync(null!, default));
            await Assert.ThrowsAsync<ArgumentNullException>(() => store.RepointAsync(null!, default));
            return true;
        });
    }

    private static PartnerRepointRequest Request(IReadOnlyList<Guid> allowed) => new(Survivor, Absorbed, null, null, allowed);

    private static async Task<SqliteTestDatabase> DatabaseAsync()
    {
        var db = await SqliteTestDatabase.CreateAsync();

        // The rows stand alone here: their partners, journals and categories are not needed.
        await db.InGlobalScopeAsync(async context => _ = await context.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = OFF;"));
        return db;
    }
}
