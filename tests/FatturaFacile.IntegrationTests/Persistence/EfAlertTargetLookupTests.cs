// <copyright file="EfAlertTargetLookupTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Operations;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class EfAlertTargetLookupTests
{
    [Fact]
    public async Task ExistsAsync_ChecksContactsInTheCurrentTenantOnly()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB, contactId) = await SeedAsync(db);

        var owner = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync(AlertTargetTypes.Contact, contactId, CancellationToken.None));
        var other = await db.InTenantAsync(tenantB, (_, sp) => Lookup(sp).ExistsAsync(AlertTargetTypes.Contact, contactId, CancellationToken.None));
        var unknown = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync(AlertTargetTypes.Contact, Guid.CreateVersion7(), CancellationToken.None));

        Assert.True(owner);
        Assert.False(other);
        Assert.False(unknown);
    }

    [Fact]
    public async Task ExistsAsync_RejectsBadInput()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, _, _) = await SeedAsync(db);

        var badAlias = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("nope", Guid.CreateVersion7(), CancellationToken.None));
        var emptyId = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("invoice", Guid.Empty, CancellationToken.None));
        var emptyContact = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync(AlertTargetTypes.Contact, Guid.Empty, CancellationToken.None));

        Assert.False(badAlias);
        Assert.False(emptyId);
        Assert.False(emptyContact);
    }

    [Fact]
    public async Task ExistsAsync_ChecksInvoicesInTheCurrentTenantOnly()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB, contactId) = await SeedAsync(db);
        var invoiceId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(contactId, "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 1, 1), "EUR");
            invoice.AssignTenant(tenantA);
            ctx.Invoices.Add(invoice);
            await ctx.SaveChangesAsync();
            invoiceId = invoice.Id;
        });

        var owner = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("invoice", invoiceId, CancellationToken.None));
        var other = await db.InTenantAsync(tenantB, (_, sp) => Lookup(sp).ExistsAsync("invoice", invoiceId, CancellationToken.None));
        var unknown = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("invoice", Guid.CreateVersion7(), CancellationToken.None));

        Assert.True(owner);
        Assert.False(other);
        Assert.False(unknown);
    }

    [Fact]
    public async Task ExistsAsync_ChecksQuotesInTheCurrentTenantOnly()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB, contactId) = await SeedAsync(db);
        var quoteId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var quote = new Quote(contactId, "QT-1", new DateOnly(2026, 1, 1), "EUR");
            quote.StartGroup();
            quote.AssignTenant(tenantA);
            ctx.Quotes.Add(quote);
            await ctx.SaveChangesAsync();
            quoteId = quote.Id;
        });

        var owner = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("quote", quoteId, CancellationToken.None));
        var other = await db.InTenantAsync(tenantB, (_, sp) => Lookup(sp).ExistsAsync("quote", quoteId, CancellationToken.None));
        var unknown = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("quote", Guid.CreateVersion7(), CancellationToken.None));
        var empty = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("quote", Guid.Empty, CancellationToken.None));

        Assert.True(owner);
        Assert.False(other);
        Assert.False(unknown);
        Assert.False(empty);
    }

    [Fact]
    public async Task ExistsAsync_ChecksSalesOrdersInTheCurrentTenantOnly()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB, contactId) = await SeedAsync(db);
        var orderId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var order = new SalesOrder(contactId, "SO-1", new DateOnly(2026, 1, 1), "EUR");
            order.AssignTenant(tenantA);
            ctx.SalesOrders.Add(order);
            await ctx.SaveChangesAsync();
            orderId = order.Id;
        });

        var owner = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("sales_order", orderId, CancellationToken.None));
        var other = await db.InTenantAsync(tenantB, (_, sp) => Lookup(sp).ExistsAsync("sales_order", orderId, CancellationToken.None));
        var unknown = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("sales_order", Guid.CreateVersion7(), CancellationToken.None));
        var empty = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("sales_order", Guid.Empty, CancellationToken.None));

        Assert.True(owner);
        Assert.False(other);
        Assert.False(unknown);
        Assert.False(empty);
    }

    [Fact]
    public async Task ExistsAsync_ChecksDeliveryNotesInTheCurrentTenantOnly()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB, contactId) = await SeedAsync(db);
        var noteId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var note = new DeliveryNote(contactId, "DDT-1", new DateOnly(2026, 1, 1));
            note.AssignTenant(tenantA);
            ctx.DeliveryNotes.Add(note);
            await ctx.SaveChangesAsync();
            noteId = note.Id;
        });

        var owner = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("delivery_note", noteId, CancellationToken.None));
        var other = await db.InTenantAsync(tenantB, (_, sp) => Lookup(sp).ExistsAsync("delivery_note", noteId, CancellationToken.None));
        var unknown = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("delivery_note", Guid.CreateVersion7(), CancellationToken.None));
        var empty = await db.InTenantAsync(tenantA, (_, sp) => Lookup(sp).ExistsAsync("delivery_note", Guid.Empty, CancellationToken.None));

        Assert.True(owner);
        Assert.False(other);
        Assert.False(unknown);
        Assert.False(empty);
    }

    private static EfAlertTargetLookup Lookup(IServiceProvider services) =>
        new(
            services.GetRequiredService<IRepository<Contact>>(),
            services.GetRequiredService<IRepository<Quote>>(),
            services.GetRequiredService<IRepository<SalesOrder>>(),
            services.GetRequiredService<IRepository<DeliveryNote>>(),
            services.GetRequiredService<IRepository<Invoice>>());

    private static async Task<(Guid TenantA, Guid TenantB, Guid Contact)> SeedAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        var contactId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(LegalTypes.Company, "Target", null, null);
            contact.AssignTenant(tenantA);
            ctx.Contacts.Add(contact);
            await ctx.SaveChangesAsync();
            contactId = contact.Id;
        });
        return (tenantA, tenantB, contactId);
    }
}
