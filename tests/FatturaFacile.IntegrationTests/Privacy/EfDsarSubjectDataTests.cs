// <copyright file="EfDsarSubjectDataTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Privacy;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Privacy;

/// <summary>
/// The personal data of a contact for the privacy requests: fiscal lock, preview, erasure and export.
/// </summary>
public sealed class EfDsarSubjectDataTests
{
    private const string Customer = DsarSubjectTypes.CustomerContact;

    [Fact]
    public async Task RecentInvoices_LockTheFiscalIdentity()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        await db.InTenantAsync(seeded.Tenant, async (_, services) =>
        {
            var data = Data(services);
            var locked = await data.InspectFiscalLockAsync(Customer, seeded.Billed.ToString(), default);
            var record = Assert.Single(locked.Records);
            Assert.Equal(("invoices", 2, new DateOnly(2035, 12, 31)), (record.Table, record.Rows, record.RetentionEndsAt));
            Assert.Same(FiscalLockReport.None, await data.InspectFiscalLockAsync(DsarSubjectTypes.SupplierContact, seeded.Unbilled.ToString(), default));
            Assert.Same(FiscalLockReport.None, await data.InspectFiscalLockAsync("employee", seeded.Billed.ToString(), default));
            Assert.Same(FiscalLockReport.None, await data.InspectFiscalLockAsync(Customer, "not-a-guid", default));
            return true;
        });
    }

    [Fact]
    public async Task Exports_HoldTheContactAndItsInvoices()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        await db.InTenantAsync(seeded.Tenant, async (_, services) =>
        {
            var data = Data(services);
            var full = await data.ExportAsync(Customer, seeded.Billed.ToString(), default);
            Assert.Equal("billed@dsar.test", Assert.Single(full.Tables["contacts"])["email"]);
            Assert.Equal(["OLD-1", "INV-1", "INV-2"], full.Tables["invoices"].Select(i => (string?)i["invoice_number"]));
            Assert.Equal("2015-12-31", full.Tables["invoices"][0]["date"]);

            var bare = await data.ExportAsync(Customer, seeded.Unbilled.ToString(), default);
            Assert.Equal(["contacts"], bare.Tables.Keys);
            Assert.Empty((await data.ExportAsync(Customer, Guid.NewGuid().ToString(), default)).Tables);
            Assert.Same(DsarSubjectExport.Empty, await data.ExportAsync(Customer, null, default));
            Assert.Same(DsarSubjectExport.Empty, await data.ExportAsync("lead", seeded.Billed.ToString(), default));
            return true;
        });
    }

    [Theory]
    [InlineData(true, "Ada Ltd", "CHE-1")]
    [InlineData(false, "Anonymized contact", null)]
    public async Task Erasure_KeepsTheFiscalIdentityOnlyWhileLocked(bool locked, string name, string? vatNumber)
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);
        var id = seeded.Billed.ToString();

        await db.InTenantAsync(seeded.Tenant, async (context, services) =>
        {
            var data = Data(services);
            Assert.Equal([new ErasedTable("contacts", 1)], await data.PreviewErasureAsync(Customer, id, locked, default));
            Assert.Equal([new ErasedTable("contacts", 1)], await data.EraseAsync(Customer, id, locked, default));
            _ = await context.SaveChangesAsync();
            var contact = await context.Contacts.FindAsync(seeded.Billed);
            Assert.Equal((name, vatNumber, null, null), (contact!.CompanyName, contact.VatNumber, contact.Email, contact.Iban));
            return true;
        });
    }

    [Fact]
    public async Task UnknownSubjects_HaveNothingToErase()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var seeded = await SeedAsync(db);

        await db.InTenantAsync(seeded.Tenant, async (_, services) =>
        {
            var data = Data(services);
            foreach (var (type, id) in new[] { (Customer, Guid.NewGuid().ToString()), ("employee", seeded.Billed.ToString()), (Customer, "x") })
            {
                Assert.Empty(await data.PreviewErasureAsync(type, id, fiscalLocked: false, default));
                Assert.Empty(await data.EraseAsync(type, id, fiscalLocked: false, default));
            }

            return true;
        });
    }

    private static EfDsarSubjectData Data(IServiceProvider services) => new(
        services.GetRequiredService<IRepository<Contact>>(),
        services.GetRequiredService<IRepository<Invoice>>(),
        new FixedDateTimeProvider(new DateTime(2026, 5, 6, 0, 0, 0, DateTimeKind.Utc)));

    private static async Task<Seeded> SeedAsync(SqliteTestDatabase db)
    {
        var tenant = Guid.Empty;
        await db.InGlobalScopeAsync(async context => tenant = (await TestData.AddTenantAsync(context)).Id);
        return await db.InTenantAsync(tenant, async (context, _) =>
        {
            var billed = new Contact(ContactTypes.Customer, "CH");
            billed.SetLegalProfile(LegalTypes.Company, "Ada Ltd", null, null);
            billed.SetChannels("billed@dsar.test", "+41 1");
            billed.SetFiscalIdentifiers("CHE-1", null, null, null);
            var unbilled = new Contact(ContactTypes.Supplier, "CH");
            unbilled.SetLegalProfile(LegalTypes.Company, "Quiet", null, null);
            context.AddRange(billed, unbilled);
            await context.SaveChangesAsync();
            context.AddRange(
                new Invoice(billed.Id, "INV-2", InvoiceTypes.Standard, new DateOnly(2025, 7, 1), "CHF"),
                new Invoice(billed.Id, "INV-1", InvoiceTypes.Standard, new DateOnly(2016, 1, 1), "CHF"),
                new Invoice(billed.Id, "OLD-1", InvoiceTypes.Standard, new DateOnly(2015, 12, 31), "CHF"));
            await context.SaveChangesAsync();
            return new Seeded(tenant, billed.Id, unbilled.Id);
        });
    }

    private sealed record Seeded(Guid Tenant, Guid Billed, Guid Unbilled);
}
