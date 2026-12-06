// <copyright file="EfPassiveInvoiceHashLookupTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Purchases;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class EfPassiveInvoiceHashLookupTests
{
    [Fact]
    public async Task FindAsync_FindsLiveAndDeletedDocumentsOfTheTenantOnly()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB) = await SeedAsync(db);

        var live = await db.InTenantAsync(tenantA, (ctx, _) => new EfPassiveInvoiceHashLookup(ctx).FindAsync("hash-live", CancellationToken.None));
        var deleted = await db.InTenantAsync(tenantA, (ctx, _) => new EfPassiveInvoiceHashLookup(ctx).FindAsync("hash-deleted", CancellationToken.None));
        var unknown = await db.InTenantAsync(tenantA, (ctx, _) => new EfPassiveInvoiceHashLookup(ctx).FindAsync("hash-unknown", CancellationToken.None));
        var otherTenant = await db.InTenantAsync(tenantB, (ctx, _) => new EfPassiveInvoiceHashLookup(ctx).FindAsync("hash-live", CancellationToken.None));

        Assert.NotNull(live);
        Assert.False(live.IsDeleted);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDeleted);
        Assert.Null(unknown);
        Assert.Null(otherTenant);
    }

    [Fact]
    public async Task FindAsync_RejectsANullHash()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InTenantAsync(tenantId: null, async (ctx, _) =>
        {
            var error = await Assert.ThrowsAsync<ArgumentNullException>(() => new EfPassiveInvoiceHashLookup(ctx).FindAsync(null!, CancellationToken.None));
            Assert.Equal("documentHash", error.ParamName);
            return 0;
        });
    }

    private static async Task<(Guid TenantA, Guid TenantB)> SeedAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            var supplier = new Contact(ContactTypes.Supplier, "IT");
            supplier.SetLegalProfile(LegalTypes.Company, "Supplier", null, null);
            supplier.AssignTenant(tenantA);
            ctx.Contacts.Add(supplier);
            await ctx.SaveChangesAsync();
            foreach (var (number, hash, deleted) in new[] { ("1", "hash-live", false), ("2", "hash-deleted", true) })
            {
                var invoice = new PassiveInvoice(supplier.Id, "INV-" + number, new DateOnly(2026, 3, 5));
                invoice.AssignTenant(tenantA);
                invoice.SetSource(hash, null, null, null);
                if (deleted)
                {
                    invoice.MarkDeleted(DateTime.UtcNow, null);
                }

                ctx.PassiveInvoices.Add(invoice);
            }

            await ctx.SaveChangesAsync();
        });
        return (tenantA, tenantB);
    }
}
