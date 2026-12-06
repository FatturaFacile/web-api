// <copyright file="InvoicePersistenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Settings.DocumentQuota;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class InvoicePersistenceTests
{
    [Fact]
    public async Task Entities_MapToTheExpectedTablesAndColumns()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            var invoices = ctx.Model.FindEntityType(typeof(Invoice))!;
            Assert.Equal("invoices", invoices.GetTableName());
            Assert.Equal("invoice_number", invoices.FindProperty(nameof(Invoice.InvoiceNumber))!.GetColumnName());
            Assert.Equal("payment_status", invoices.FindProperty(nameof(Invoice.PaymentStatus))!.GetColumnName());
            Assert.Equal("proforma_id", invoices.FindProperty(nameof(Invoice.ProformaId))!.GetColumnName());
            Assert.Equal("is_deposit", invoices.FindProperty(nameof(Invoice.IsDeposit))!.GetColumnName());
            Assert.Equal("pa_cig", invoices.FindProperty(nameof(Invoice.PaCig))!.GetColumnName());
            var items = ctx.Model.FindEntityType(typeof(InvoiceItem))!;
            Assert.Equal("invoice_items", items.GetTableName());
            Assert.Equal("deducted_invoice_item_id", items.FindProperty(nameof(InvoiceItem.DeductedInvoiceItemId))!.GetColumnName());
            var payments = ctx.Model.FindEntityType(typeof(InvoicePayment))!;
            Assert.Equal("payments", payments.GetTableName());
            Assert.Equal("paid_at", payments.FindProperty(nameof(InvoicePayment.PaidAt))!.GetColumnName());
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task InvoicesLinesAndPayments_AreStoredPerTenantAndSoftDeleted()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB, invoiceId) = await SeedAsync(db);

        var visible = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.Invoices.CountAsync());
        var hidden = await db.InTenantAsync(tenantB, async (ctx, _) => await ctx.Invoices.CountAsync() + await ctx.InvoiceItems.CountAsync() + await ctx.InvoicePayments.CountAsync());
        var reloaded = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.Invoices.SingleAsync(i => i.Id == invoiceId));
        var line = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.InvoiceItems.SingleAsync(i => i.InvoiceId == invoiceId));
        var payment = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.InvoicePayments.SingleAsync(p => p.InvoiceId == invoiceId));
        var deleted = await db.InTenantAsync(tenantA, async (ctx, _) =>
        {
            ctx.Invoices.Remove(await ctx.Invoices.SingleAsync());
            var saved = await ctx.SaveChangesAsync();
            return (saved, await ctx.Invoices.CountAsync());
        });

        Assert.Equal(1, visible);
        Assert.Equal(0, hidden);
        Assert.Equal((InvoiceStatuses.Posted, InvoiceStatuses.Unpaid, 122m, 100m, 22m), (reloaded.Status, reloaded.PaymentStatus, reloaded.TotalGross, reloaded.TotalNet, reloaded.TotalTax));
        Assert.Equal((1.234567m, "document", "DAP"), (reloaded.ExchangeRate, reloaded.ExchangeRateSource, reloaded.Incoterm));
        Assert.Equal((10.5m, "PCE", 22m), (line.UnitPrice, line.Uom, line.TaxRate));
        Assert.Equal((50m, "MP05", "TRK-1"), (payment.Amount, payment.PaymentMethod, payment.Reference));
        Assert.Equal((1, 0), deleted);
    }

    [Fact]
    public async Task DocumentUsageCounter_CountsTheInvoicesOfTheYearOfTheTenantWithoutProformas()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, tenantB, _) = await SeedAsync(db);
        await db.InGlobalScopeAsync(async ctx =>
        {
            var contact = await ctx.Contacts.IgnoreQueryFilters().FirstAsync();
            foreach (var (number, type, date) in new[]
            {
                ("INV-2", InvoiceTypes.Standard, new DateOnly(2026, 12, 31)),
                ("PF-1", InvoiceTypes.Proforma, new DateOnly(2026, 2, 1)),
                ("INV-OLD", InvoiceTypes.Standard, new DateOnly(2025, 12, 31)),
                ("INV-NEW", InvoiceTypes.CreditNote, new DateOnly(2027, 1, 1)),
            })
            {
                var invoice = new Invoice(contact.Id, number, type, date, "EUR");
                invoice.AssignTenant(tenantA);
                ctx.Invoices.Add(invoice);
            }

            _ = await ctx.SaveChangesAsync();
        });

        var counted = await db.InTenantAsync(tenantA, (_, sp) => sp.GetRequiredService<IDocumentUsageCounter>().CountInvoicesAsync(2026, CancellationToken.None));
        var other = await db.InTenantAsync(tenantB, (_, sp) => sp.GetRequiredService<IDocumentUsageCounter>().CountInvoicesAsync(2026, CancellationToken.None));
        var commercial = await db.InTenantAsync(tenantA, (_, sp) => sp.GetRequiredService<IDocumentUsageCounter>().CountCommercialDocumentsAsync(2026, CancellationToken.None));

        Assert.Equal(2, counted);
        Assert.Equal(0, other);
        Assert.Equal(0, commercial);
    }

    [Fact]
    public async Task OrderBilling_StatusFollowsTheInvoicedQuantities()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenantA, _, _) = await SeedAsync(db);
        var order = await db.InTenantAsync(tenantA, async (ctx, sp) =>
        {
            var contact = await ctx.Contacts.FirstAsync();
            var created = new SalesOrder(contact.Id, "SO-B", new DateOnly(2026, 1, 1), "EUR");
            created.AssignTenant(tenantA);
            var line = new SalesOrderItem(created.Id, "Widget", 2m, 10m, 22m);
            line.AssignTenant(tenantA);
            line.SetFulfillment(0m, 0m, 2m);
            created.RecordBilling([line]);
            ctx.SalesOrders.Add(created);
            ctx.SalesOrderItems.Add(line);
            Assert.True(await ctx.SaveChangesAsync() > 0);
            Assert.NotNull(sp);
            return created;
        });

        var reloaded = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.SalesOrders.SingleAsync(o => o.Id == order.Id));

        Assert.Equal(SalesOrder.BillingBilled, reloaded.BillingStatus);
    }

    private static async Task<(Guid TenantA, Guid TenantB, Guid Invoice)> SeedAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        var invoiceId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(LegalTypes.Company, "Acme", null, null);
            contact.AssignTenant(tenantA);
            ctx.Contacts.Add(contact);
            var invoice = new Invoice(contact.Id, "INV-2026-0001", InvoiceTypes.Standard, new DateOnly(2026, 1, 1), "EUR");
            invoice.AssignTenant(tenantA);
            invoice.SetExchangeRate(1.234567m, InvoiceExchangeRateSources.Document);
            invoice.SetForeignTrade("DAP", "Zurich", 5m, 1m, null, "Origin", dutyExemptionEligible: true);
            invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
            invoice.Issue(new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc), by: null);
            var item = new InvoiceItem(invoice.Id, "Widget", 2m, 10.5m, 22m);
            item.AssignTenant(tenantA);
            item.SetUom("PCE");
            var payment = new InvoicePayment(invoice.Id, 50m, new DateOnly(2026, 1, 5));
            payment.AssignTenant(tenantA);
            payment.SetDetails("MP05", "TRK-1", null);
            ctx.Invoices.Add(invoice);
            ctx.InvoiceItems.Add(item);
            ctx.InvoicePayments.Add(payment);
            _ = await ctx.SaveChangesAsync();
            invoiceId = invoice.Id;
        });
        return (tenantA, tenantB, invoiceId);
    }
}
