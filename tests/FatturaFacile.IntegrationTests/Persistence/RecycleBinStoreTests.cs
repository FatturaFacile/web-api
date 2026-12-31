// <copyright file="RecycleBinStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.RecycleBin;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The recycle bin over the database: counting, paging, restoring, reference checks and purging of each type.
/// </summary>
public sealed class RecycleBinStoreTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public async Task TrashedRecords_AreCountedPagedAndFoundWithTheirLabels()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        await db.InTenantAsync(seeded.Tenant, async (_, services) =>
        {
            var store = Store(services);
            foreach (var type in RecycleBinCatalog.Types)
            {
                Assert.Equal(string.Equals(type, RecycleBinCatalog.Contacts, StringComparison.Ordinal) ? 4 : 1, await store.CountAsync(type, default));
            }

            var contacts = await store.PageAsync(RecycleBinCatalog.Contacts, 1, 10, default);
            Assert.Equal(4, contacts.Total);
            Assert.Equal(
                new[] { "Acme", "Lovelace", "mail@bin.test", seeded.Nameless.ToString("D") }.Order(StringComparer.Ordinal),
                contacts.Items.Select(c => c.Label).Order(StringComparer.Ordinal));
            Assert.Single((await store.PageAsync(RecycleBinCatalog.Contacts, 2, 3, default)).Items);
            Assert.Equal("Widget", Assert.Single((await store.PageAsync(RecycleBinCatalog.Products, 1, 10, default)).Items).Label);
            Assert.Equal("Q-1", Assert.Single((await store.PageAsync(RecycleBinCatalog.Quotes, 1, 10, default)).Items).Label);
            Assert.Equal("INV-1", Assert.Single((await store.PageAsync(RecycleBinCatalog.Invoices, 1, 10, default)).Items).Label);

            Assert.Equal("Acme", (await store.FindAsync(RecycleBinCatalog.Contacts, seeded.Company, default))?.Label);
            Assert.Equal("Widget", (await store.FindAsync(RecycleBinCatalog.Products, seeded.Product, default))?.Label);
            Assert.Equal("Q-1", (await store.FindAsync(RecycleBinCatalog.Quotes, seeded.Quote, default))?.Label);
            Assert.Equal("INV-1", (await store.FindAsync(RecycleBinCatalog.Invoices, seeded.Invoice, default))?.Label);
            Assert.Null(await store.FindAsync(RecycleBinCatalog.Invoices, seeded.Company, default));
            return true;
        });

        // Another tenant, or none, sees nothing.
        Assert.Equal(0, await db.InTenantAsync(Guid.NewGuid(), (_, services) => Store(services).CountAsync(RecycleBinCatalog.Contacts, default)));
        Assert.Equal(0, await db.InTenantAsync(null, (_, services) => Store(services).CountAsync(RecycleBinCatalog.Contacts, default)));
    }

    [Fact]
    public async Task References_BlockOnlyRecordsThatAreUsed()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        await db.InTenantAsync(seeded.Tenant, async (_, services) =>
        {
            var store = Store(services);
            Assert.True(await store.IsReferencedAsync(RecycleBinCatalog.Contacts, seeded.Company, default));
            Assert.False(await store.IsReferencedAsync(RecycleBinCatalog.Contacts, seeded.Person, default));
            Assert.False(await store.IsReferencedAsync(RecycleBinCatalog.Products, seeded.Product, default));
            Assert.False(await store.IsReferencedAsync(RecycleBinCatalog.Quotes, seeded.Quote, default));
            Assert.True(await store.IsReferencedAsync(RecycleBinCatalog.Invoices, seeded.Invoice, default));
            return true;
        });
    }

    [Fact]
    public async Task Records_AreRestoredOrPurged()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        await db.InTenantAsync(seeded.Tenant, async (context, services) =>
        {
            var store = Store(services);
            Assert.True(await store.RestoreAsync(RecycleBinCatalog.Contacts, seeded.Person, default));
            Assert.True(await store.RestoreAsync(RecycleBinCatalog.Products, seeded.Product, default));
            Assert.True(await store.RestoreAsync(RecycleBinCatalog.Quotes, seeded.Quote, default));
            Assert.True(await store.RestoreAsync(RecycleBinCatalog.Invoices, seeded.Invoice, default));
            Assert.Null(await store.FindAsync(RecycleBinCatalog.Contacts, seeded.Person, default));

            _ = context.Remove(await context.Set<CatalogProduct>().SingleAsync(p => p.Id == seeded.Product));
            _ = context.Remove(await context.Set<Quote>().SingleAsync(q => q.Id == seeded.Quote));
            _ = await context.SaveChangesAsync();

            Assert.True(await store.PurgeAsync(RecycleBinCatalog.Products, seeded.Product, default));
            Assert.True(await store.PurgeAsync(RecycleBinCatalog.Quotes, seeded.Quote, default));
            Assert.True(await store.PurgeAsync(RecycleBinCatalog.Contacts, seeded.Nameless, default));
            Assert.False(await store.PurgeAsync(RecycleBinCatalog.Contacts, seeded.Nameless, default));
            Assert.False(await store.PurgeAsync(RecycleBinCatalog.Invoices, seeded.Invoice, default));
            return true;
        });
    }

    [Fact]
    public async Task ARefusalOfTheDatabase_IsReportedAsNotDone()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);
        await db.InGlobalScopeAsync(async context =>
        {
            _ = await context.Database.ExecuteSqlRawAsync("CREATE TRIGGER keep_contacts BEFORE DELETE ON contacts BEGIN SELECT RAISE(ABORT, 'kept'); END;");
            _ = await context.Database.ExecuteSqlRawAsync("CREATE TRIGGER freeze_contacts BEFORE UPDATE ON contacts BEGIN SELECT RAISE(ABORT, 'frozen'); END;");
        });

        var purged = await db.InTenantAsync(seeded.Tenant, (_, services) => Store(services).PurgeAsync(RecycleBinCatalog.Contacts, seeded.Person, default));
        var restored = await db.InTenantAsync(seeded.Tenant, (_, services) => Store(services).RestoreAsync(RecycleBinCatalog.Contacts, seeded.Person, default));

        Assert.False(purged);
        Assert.False(restored);
    }

    [Fact]
    public async Task UnknownTypes_AreRefused()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);

        await db.InTenantAsync(Guid.NewGuid(), async (_, services) =>
        {
            var store = Store(services);
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => store.CountAsync("orders", default));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => store.PageAsync("orders", 1, 10, default));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => store.FindAsync("orders", Guid.NewGuid(), default));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => store.RestoreAsync("orders", Guid.NewGuid(), default));
            Assert.True(await store.IsReferencedAsync("orders", Guid.NewGuid(), default));
            Assert.False(await store.PurgeAsync("orders", Guid.NewGuid(), default));
            return true;
        });
    }

    private static EfRecycleBinStore Store(IServiceProvider services) =>
        new(services.GetRequiredService<ApplicationDbContext>(), services.GetRequiredService<ITenantProvider>());

    private static Contact NewContact(string? company, string? lastName, string? email)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(LegalTypes.Company, company, null, lastName);
        contact.SetChannels(email, phone: null);
        return contact;
    }

    private static async Task<Seeded> SeedAsync(SqliteTestDatabase db)
    {
        var tenant = Guid.Empty;
        await db.InGlobalScopeAsync(async context => tenant = (await TestData.AddTenantAsync(context)).Id);
        return await db.InTenantAsync(tenant, async (context, _) =>
        {
            var company = NewContact("Acme", "Ignored", null);
            var person = NewContact(null, "Lovelace", null);
            var mail = NewContact(null, null, "mail@bin.test");
            var nameless = NewContact(null, null, null);
            var product = new CatalogProduct("SKU-1", "Widget");
            product.AssignTenant(tenant);
            context.AddRange(company, person, mail, nameless, product);
            await context.SaveChangesAsync();

            // The identifier of the company is known once it is saved.
            var quote = new Quote(company.Id, "Q-1", Day, "CHF");
            var invoice = new Invoice(company.Id, "INV-1", InvoiceTypes.Standard, Day, "CHF");
            context.AddRange(quote, invoice);
            await context.SaveChangesAsync();

            // Removing turns into a soft delete.
            context.RemoveRange(company, person, mail, nameless, product, quote, invoice);
            await context.SaveChangesAsync();
            return new Seeded(tenant, company.Id, person.Id, nameless.Id, product.Id, quote.Id, invoice.Id);
        });
    }

    private sealed record Seeded(Guid Tenant, Guid Company, Guid Person, Guid Nameless, Guid Product, Guid Quote, Guid Invoice);
}
