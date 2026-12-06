// <copyright file="EfContactLedgerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Crm;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class EfContactLedgerTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task GetTotalsAsync_WithoutContacts_ReturnsTheEmptyTotals()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        var totals = await db.InTenantAsync(null, (ctx, _) => LedgerOf(ctx).GetTotalsAsync([], CancellationToken.None));

        Assert.Same(ContactFinancialTotals.Empty, totals);
    }

    [Fact]
    public async Task GetTotalsAsync_WithoutInvoices_ReportsNoLastInvoiceDate()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        var totals = await db.InTenantAsync(seeded.TenantA, (ctx, _) => LedgerOf(ctx).GetTotalsAsync([Guid.CreateVersion7()], CancellationToken.None));

        Assert.Equal(0, totals.InvoicesCount);
        Assert.Null(totals.LastInvoiceDate);
    }

    [Fact]
    public async Task GetTotalsAsync_SumsIssuedInvoicesMinusCreditNotes()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        var totals = await db.InTenantAsync(seeded.TenantA, (ctx, _) => LedgerOf(ctx).GetTotalsAsync([seeded.Customer], CancellationToken.None));

        Assert.Equal(2, totals.InvoicesCount);
        Assert.Equal(250m, totals.TotalInvoiced);
        Assert.Equal(40m, totals.TotalPaid);
        Assert.Equal(260m, totals.TotalOutstanding);
        Assert.Equal(100m, totals.TotalOverdue);
        Assert.Equal(new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc), totals.LastInvoiceDate);
    }

    [Fact]
    public async Task GetTotalsAsync_IgnoresOtherTenants()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        var totals = await db.InTenantAsync(seeded.TenantB, (ctx, _) => LedgerOf(ctx).GetTotalsAsync([seeded.Customer], CancellationToken.None));

        Assert.Equal(0, totals.InvoicesCount);
    }

    [Fact]
    public async Task GetStatementAsync_ListsInvoicesCreditNotesAndPaymentsWithARunningBalance()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        var lines = await db.InTenantAsync(seeded.TenantA, (ctx, _) => LedgerOf(ctx).GetStatementAsync(seeded.Customer, Now, CancellationToken.None));

        Assert.Equal(["invoice", "invoice", "credit_note", "payment"], lines.Select(l => l.DocumentType));
        Assert.Equal([100m, 300m, 250m, 210m], lines.Select(l => l.Balance));
        Assert.Equal("P-1", lines[3].Reference);
        Assert.Equal(40m, lines[3].Credit);
    }

    [Fact]
    public async Task GetStatementAsync_StopsAtTheRequestedDate()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        var lines = await db.InTenantAsync(seeded.TenantA, (ctx, _) => LedgerOf(ctx).GetStatementAsync(seeded.Customer, new DateTime(2026, 4, 30, 0, 0, 0, DateTimeKind.Utc), CancellationToken.None));

        Assert.Single(lines);
        Assert.Equal("INV-1", lines[0].Reference);
    }

    private static EfContactLedger LedgerOf(ApplicationDbContext context)
    {
        var clock = new Mock<IDateTimeProvider>();
        _ = clock.SetupGet(c => c.UtcNow).Returns(Now);
        return new EfContactLedger(context, clock.Object);
    }

    private static async Task<Seeded> SeedAsync(SqliteTestDatabase db)
    {
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        var customerId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            var customer = new Contact(ContactTypes.Customer, "CH");
            customer.SetLegalProfile(LegalTypes.Company, "Acme", null, null);
            customer.AssignTenant(tenantA);
            ctx.Contacts.Add(customer);
            customerId = customer.Id;
            var first = Issued(customer.Id, tenantA, "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 4, 1), new DateOnly(2026, 5, 1), 100m);
            var second = Issued(customer.Id, tenantA, "INV-2", InvoiceTypes.Standard, new DateOnly(2026, 6, 1), new DateOnly(2026, 7, 1), 200m);
            first.ApplyCollected(0m);
            second.ApplyCollected(40m);
            var credit = Issued(customer.Id, tenantA, "CN-1", InvoiceTypes.CreditNote, new DateOnly(2026, 6, 5), null, 50m);
            var proforma = new Invoice(customer.Id, "PF-1", InvoiceTypes.Proforma, new DateOnly(2026, 6, 2), "EUR");
            proforma.AssignTenant(tenantA);
            proforma.SetTotals(999m, 0m, 999m, 0m, 999m);
            var draft = new Invoice(customer.Id, "DR-1", InvoiceTypes.Standard, new DateOnly(2026, 6, 3), "EUR");
            draft.AssignTenant(tenantA);
            draft.SetTotals(888m, 0m, 888m, 0m, 888m);
            ctx.Invoices.AddRange(first, second, credit, proforma, draft);
            var payment = new InvoicePayment(second.Id, 40m, new DateOnly(2026, 6, 10));
            payment.AssignTenant(tenantA);
            payment.SetDetails(null, "P-1", null);
            var fee = new InvoicePayment(second.Id, 5m, new DateOnly(2026, 6, 10));
            fee.AssignTenant(tenantA);
            fee.MarkAsBankFee();
            ctx.InvoicePayments.AddRange(payment, fee);
            await ctx.SaveChangesAsync();
        });
        return new Seeded(tenantA, tenantB, customerId);
    }

    private static Invoice Issued(Guid customer, Guid tenant, string number, string type, DateOnly date, DateOnly? due, decimal gross)
    {
        var invoice = new Invoice(customer, number, type, date, "EUR");
        invoice.AssignTenant(tenant);
        invoice.SetTotals(gross, 0m, gross, 0m, gross);
        invoice.SetDueDate(due);
        invoice.Issue(Now, by: null);
        return invoice;
    }

    private sealed record Seeded(Guid TenantA, Guid TenantB, Guid Customer);
}
