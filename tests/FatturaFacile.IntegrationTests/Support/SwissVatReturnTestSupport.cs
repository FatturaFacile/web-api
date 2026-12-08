// <copyright file="SwissVatReturnTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Routes and seed data of the Swiss VAT returns, reverse-charge entries and exports.
/// </summary>
public static class SwissVatReturnTestSupport
{
    /// <summary>The returns route.</summary>
    public const string ReturnsRoot = SwissVatTestSupport.Root + "/returns";

    /// <summary>The reverse-charge route.</summary>
    public const string BezugsteuerRoot = SwissVatTestSupport.Root + "/bezugsteuer";

    /// <summary>The exports route.</summary>
    public const string ExportsRoot = SwissVatTestSupport.Root + "/exports";

    /// <summary>A UID-MWST with a valid check digit.</summary>
    public const string ValidUid = "CHE-116.281.710 MWST";

    /// <summary>
    /// Gives the body of the first quarter of 2026.
    /// </summary>
    /// <returns>The body.</returns>
    public static object FirstQuarter() => new { fiscal_year = 2026, period_number = 1 };

    /// <summary>
    /// Gives the body of a manual reverse-charge entry of 1000 CHF.
    /// </summary>
    /// <param name="date">The invoice date.</param>
    /// <returns>The body.</returns>
    public static object EntryBody(string date = "2026-02-05") => new
    {
        supplier_name = "ACME GmbH",
        supplier_country = "DE",
        invoice_date = date,
        description = "Cloud hosting",
        original_net_amount = 1000,
    };

    /// <summary>
    /// Saves a configuration with a valid UID-MWST.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <returns>A task.</returns>
    public static Task ConfigureUidAsync(this HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PutUidAsync(client);
    }

    /// <summary>
    /// Posts a body and returns the data of a successful answer.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <returns>The data.</returns>
    public static Task<JsonElement> PostForDataAsync(this HttpClient client, string path, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostDataAsync(client, path, body);
    }

    /// <summary>
    /// Seeds an invoice of 1000 CHF at 8.1% and a supplier invoice of 500 CHF with 40.50 VAT in February 2026.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>A task.</returns>
    public static Task SeedSwissDocumentsAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Supplier, "CH");
            contact.SetLegalProfile(null, "Lokal AG", null, null);
            contact.AssignTenant(tenant);
            _ = ctx.Set<Contact>().Add(contact);

            var invoice = new Invoice(contact.Id, "SV-" + Guid.NewGuid().ToString("N")[..8], InvoiceTypes.Standard, new DateOnly(2026, 2, 10), "CHF");
            invoice.AssignTenant(tenant);
            invoice.SetTotals(1000m, 0m, 1000m, 81m, 1081m);
            _ = ctx.Set<Invoice>().Add(invoice);

            var item = new InvoiceItem(invoice.Id, "Service", 1m, 1000m, 8.1m);
            item.AssignTenant(tenant);
            item.SetAmounts(0m, 1000m);
            _ = ctx.Set<InvoiceItem>().Add(item);

            var purchase = new PassiveInvoice(contact.Id, "P-" + Guid.NewGuid().ToString("N")[..8], new DateOnly(2026, 2, 12));
            purchase.AssignTenant(tenant);
            purchase.SetKind(PassiveInvoiceStatuses.InvoiceDocumentType, "CHF");
            purchase.SetAmounts(540.5m, 500m, 40.5m, 0m, 0m, 0m);
            _ = ctx.Set<PassiveInvoice>().Add(purchase);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Seeds a German supplier with an invoice of 200 CHF without VAT in February 2026.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The supplier invoice.</returns>
    public static Task<Guid> SeedForeignSupplierInvoiceAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var supplier = new Contact(ContactTypes.Supplier, "DE");
            supplier.SetLegalProfile(null, "Beratung GmbH", null, null);
            supplier.AssignTenant(tenant);
            _ = ctx.Set<Contact>().Add(supplier);

            var purchase = new PassiveInvoice(supplier.Id, "DE-" + Guid.NewGuid().ToString("N")[..8], new DateOnly(2026, 2, 20));
            purchase.AssignTenant(tenant);
            purchase.SetKind(PassiveInvoiceStatuses.InvoiceDocumentType, "CHF");
            purchase.SetAmounts(200m, 200m, 0m, 0m, 0m, 0m);
            _ = ctx.Set<PassiveInvoice>().Add(purchase);
            _ = await ctx.SaveChangesAsync();
            return purchase.Id;
        });
    }

    private static async Task PutUidAsync(HttpClient client)
    {
        using var response = await client.PutAsJsonAsync(SwissVatTestSupport.ConfigRoot, new { accounting_method = "effective", consideration_basis = "agreed", reporting_frequency = "quarterly", uid_mwst = ValidUid });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<JsonElement> PostDataAsync(HttpClient client, string path, object body)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        Assert.True(response.IsSuccessStatusCode, $"{path}: {response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        return (await response.ReadJsonAsync()).GetProperty("data");
    }
}
