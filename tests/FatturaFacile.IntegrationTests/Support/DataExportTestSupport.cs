// <copyright file="DataExportTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.DataExport;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and drives the data exports.</summary>
public static class DataExportTestSupport
{
    /// <summary>Adds a customer, two issued invoices, a collection and a received invoice to a tenant.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="mark">A text identifying the tenant in the data.</param>
    /// <returns>The identifiers.</returns>
    public static Task<DataExportSeed> SeedExportDataAsync(this ApiFactory factory, Guid tenant, string mark)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(LegalTypes.Company, "=" + mark + " SA", null, null);
            contact.AssignTenant(tenant);
            _ = ctx.Contacts.Add(contact);

            var sent = Issue(contact.Id, mark + "-1", tenant);
            var unsent = Issue(contact.Id, mark + "-2", tenant);
            ctx.Invoices.AddRange(sent, unsent);

            var sdi = new SdiInvoiceMetadata(sent.Id);
            sdi.AssignTenant(tenant);
            sdi.RecordGenerated("FPR12", mark + ".xml", "<mark>" + mark + "</mark>");
            _ = ctx.Set<SdiInvoiceMetadata>().Add(sdi);

            var payment = new InvoicePayment(sent.Id, 10m, new DateOnly(2026, 3, 20));
            payment.AssignTenant(tenant);
            _ = ctx.InvoicePayments.Add(payment);

            var purchase = new PassiveInvoice(contact.Id, mark + "-P1", new DateOnly(2026, 3, 2));
            purchase.AssignTenant(tenant);
            purchase.SetAmounts(122m, 100m, 22m, 0m, 0m, 0m);
            purchase.SetSource(null, mark + "_in.xml", "<in>" + mark + "</in>", null);
            _ = ctx.PassiveInvoices.Add(purchase);

            _ = await ctx.SaveChangesAsync();
            return new DataExportSeed(contact.Id, sent.Id, unsent.Id, purchase.Id);
        });
    }

    /// <summary>Runs the worker once.</summary>
    /// <param name="factory">The API factory.</param>
    /// <returns>How many exports ran.</returns>
    public static Task<int> RunDataExportsAsync(this ApiFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.Services.GetRequiredService<DataExportRunner>().RunAsync(CancellationToken.None);
    }

    /// <summary>Changes a stored export.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The export.</param>
    /// <param name="change">The change.</param>
    /// <returns>A task.</returns>
    public static Task ChangeExportJobAsync(this ApiFactory factory, Guid id, Action<DataExportJob> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var job = await ctx.DataExportJobs.IgnoreQueryFilters().SingleAsync(j => j.Id == id);
            change(job);
            return await ctx.SaveChangesAsync();
        });
    }

    private static Invoice Issue(Guid contact, string number, Guid tenant)
    {
        var invoice = new Invoice(contact, number, InvoiceTypes.Standard, new DateOnly(2026, 3, 5), "CHF");
        invoice.AssignTenant(tenant);
        invoice.SetTotals(100m, 0m, 100m, 0m, 100m);
        return invoice;
    }
}
