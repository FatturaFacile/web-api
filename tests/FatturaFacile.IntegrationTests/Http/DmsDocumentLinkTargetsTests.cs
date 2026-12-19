// <copyright file="DmsDocumentLinkTargetsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>A document is linked to the contacts, invoices and requests for quotation of the company.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsDocumentLinkTargetsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDocumentTestSupport.Documents;

    /// <summary>Each type names its records.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Links_NameTheLinkedRecords()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsLinkTargets");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var id = await member.UploadedAsync("Contract", "targets-one");
        var (contact, invoice, rfq) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var customer = new Contact(ContactTypes.Customer, "IT");
            customer.AssignTenant(world.Tenant);
            customer.SetLegalProfile(null, "Linked Customer", null, null);
            _ = ctx.Contacts.Add(customer);
            var bill = new Invoice(customer.Id, "LINK-001", InvoiceTypes.Standard, new DateOnly(2026, 1, 15), "CHF");
            bill.AssignTenant(world.Tenant);
            _ = ctx.Invoices.Add(bill);
            var quotation = new Rfq("RFQ-LINK-1", "Paper");
            quotation.AssignTenant(world.Tenant);
            _ = ctx.Set<Rfq>().Add(quotation);
            _ = await ctx.SaveChangesAsync();
            return (customer.Id, bill.Id, quotation.Id);
        });

        using var asContact = await member.PostAsJsonAsync($"{Route}/{id}/links", new { linkable_type = "contact", linkable_id = contact });
        using var asInvoice = await member.PostAsJsonAsync($"{Route}/{id}/links", new { linkable_type = "invoice", linkable_id = invoice });
        using var asRfq = await member.PostAsJsonAsync($"{Route}/{id}/links", new { linkable_type = "rfq", linkable_id = rfq });
        using var listed = await member.GetAsync($"{Route}/{id}/links");
        var labels = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(l => l.GetProperty("label").GetString()).ToList();

        Assert.Equal(HttpStatusCode.Created, asContact.StatusCode);
        Assert.Equal(HttpStatusCode.Created, asInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.Created, asRfq.StatusCode);
        Assert.Equal(["Linked Customer", "LINK-001", "RFQ-LINK-1"], labels);
    }
}
