// <copyright file="ItalianTaxTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Routes and seed of the CU, F24 and tax HTTP tests.
/// </summary>
public static class ItalianTaxTestSupport
{
    /// <summary>The CU route.</summary>
    public const string CuRoot = "/api/v1/italian-vat/cu";

    /// <summary>The F24 route.</summary>
    public const string F24Root = "/api/v1/italian-vat/f24";

    /// <summary>The tax route.</summary>
    public const string TaxRoot = "/api/v1/tax";

    /// <summary>Seeds the world: a paid withholding settlement of March 2025, supplier invoices and a sales invoice.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="label">The label of the tenant.</param>
    /// <returns>The world.</returns>
    public static Task<ItalianTaxWorld> SeedItalianTaxWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory, label);
    }

    private static async Task<ItalianTaxWorld> SeedCoreAsync(ApiFactory factory, string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var (tenant, contact, owner, reader, denied) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var created = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var stored = await ctx.Set<Tenant>().SingleAsync(t => t.Id == created.Id);
            stored.SetFiscalIdentifiers("12345678903", "IT12345678903", uidNumber: null);
            var ownerUser = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: created.Id);
            var readerUser = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: created.Id);
            var deniedUser = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: created.Id);
            _ = await TestData.AddMembershipAsync(ctx, created.Id, ownerUser.Id, TenantRoles.Owner);
            _ = await TestData.AddMembershipAsync(ctx, created.Id, readerUser.Id, TenantRoles.AccountantReadonly);
            _ = await TestData.AddMembershipAsync(ctx, created.Id, deniedUser.Id, TenantRoles.Accountant, "deny:italian_vat", "deny:invoicing");
            var person = AddActivity(ctx, created.Id);
            _ = await ctx.SaveChangesAsync();
            return (created.Id, person, ownerUser.Email!, readerUser.Email!, deniedUser.Email!);
        });
        var client = await factory.CreateBearerClientAsync(owner);
        return new ItalianTaxWorld(tenant, contact, reader, denied, client);
    }

    private static Guid AddActivity(ApplicationDbContext ctx, Guid tenant)
    {
        var person = new Contact(ContactTypes.Supplier, "IT");
        person.SetLegalProfile(legalType: null, companyName: null, "Mario", "Rossi");
        person.SetFiscalIdentifiers(vatNumber: null, "RSSMRA80A01H501U", uidNumber: null, eoriNumber: null);
        person.AssignTenant(tenant);
        _ = ctx.Add(person);

        var settlement = new WithholdingSettlement(2025, 3, "EUR");
        settlement.AssignTenant(tenant);
        settlement.ApplyCalculation(240m, 240m, by: null);
        _ = ctx.Add(settlement);

        var invoice = new PassiveInvoice(person.Id, "P-1", new DateOnly(2025, 2, 1));
        invoice.AssignTenant(tenant);
        invoice.SetAmounts(1220m, 1000m, 220m, 0m, 0m, 200m);
        invoice.MarkPaid();
        _ = ctx.Add(invoice);

        var payment = new SupplierPayment(invoice.Id, 1020m, new DateOnly(2025, 3, 10), SupplierPayment.PaymentType);
        payment.AssignTenant(tenant);
        _ = ctx.Add(payment);

        var withholding = new PassiveInvoiceWithholding(invoice.Id, person.Id, "RT01", 20m, 200m);
        withholding.AssignTenant(tenant);
        withholding.SetDetails("A", 1000m, withheldYear: null);
        _ = ctx.Add(withholding);

        foreach (var (type, code, amount) in new[] { ("RT01", "1040", 200m), ("RT03", "1713", 40m) })
        {
            var line = new WithholdingSettlementLine(
                settlement.Id,
                invoice.Id,
                payment.Id,
                person.Id,
                "P-1",
                new DateOnly(2025, 3, 10),
                type,
                new WithholdingLineAmounts("A", code, 1220m, 1000m, 20m, amount, DetailAssumed: false));
            line.AssignTenant(tenant);
            _ = ctx.Add(line);
        }

        var sale = new Invoice(person.Id, "S-1", InvoiceTypes.Standard, new DateOnly(2025, 2, 5), "EUR");
        sale.AssignTenant(tenant);
        sale.RecordFiscalCharges(new InvoiceFiscalCharges(StampDutyApplied: true, StampDutyAmount: null, 1000m, 87.50m));
        _ = ctx.Add(sale);
        return person.Id;
    }
}
