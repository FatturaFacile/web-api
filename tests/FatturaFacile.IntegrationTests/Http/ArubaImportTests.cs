// <copyright file="ArubaImportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The import of received invoices as supplier invoices, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaImportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Incoming = ArubaTestSupport.Root + "/invoices-in";

    /// <summary>A received invoice is read from Aruba, imported once, and returned with its notifications and answers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_CreatesTheSupplierInvoiceOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaImport");
        await factory.UseEuroBooksAsync(world.Tenant);
        var invoice = await factory.AddTransmissionAsync(world.Tenant, configure: t => t.Filename = "IT09876543210_00001.xml.p7m");
        _ = await factory.AddNotificationAsync(world.Tenant, invoice.Id);
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "ARUBA-1" });
        factory.Gateway().Publish("in", invoice.ArubaId, "xml", Encoding.UTF8.GetBytes(xml));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var imported = await client.PostJsonAsync($"{Incoming}/{invoice.Id}/import", new { });
        var data = await imported.DataAsync();
        using var again = await client.PostJsonAsync($"{Incoming}/{invoice.Id}/import", new { });
        using var listed = await client.GetAtAsync(Incoming + "?imported=1");

        Assert.Equal(JsonValueKind.String, data.GetProperty("passive_invoice_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("imported_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("import_error").ValueKind);
        Assert.True(data.GetProperty("has_xml").GetBoolean());
        var notification = Assert.Single(data.GetProperty("notifications").EnumerateArray());
        Assert.Equal("RC", notification.GetProperty("notify_type").GetString());
        Assert.Equal(JsonValueKind.Null, notification.GetProperty("xml_content").ValueKind);
        Assert.Empty(data.GetProperty("esiti").EnumerateArray());
        var repeated = await again.DataAsync();
        Assert.Equal(data.GetProperty("passive_invoice_id").GetGuid(), repeated.GetProperty("passive_invoice_id").GetGuid());
        Assert.Equal(data.GetProperty("imported_at").GetString(), repeated.GetProperty("imported_at").GetString());
        Assert.Equal(invoice.Id, Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("id").GetGuid());
    }

    /// <summary>A file that is not an invoice, or is addressed to another company, keeps the reason and can be read again from the stored copy.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_KeepsTheReasonWhenTheFileCannotBeImported()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaImportError");
        await factory.UseEuroBooksAsync(world.Tenant);
        var broken = await factory.AddTransmissionAsync(world.Tenant);
        var misaddressed = await factory.AddTransmissionAsync(world.Tenant);
        factory.Gateway().Publish("in", broken.ArubaId, "xml", "this is not an invoice"u8.ToArray());
        factory.Gateway().Publish("in", misaddressed.ArubaId, "xml", Encoding.UTF8.GetBytes(FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = "00000000000", Number = "ARUBA-2" })));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostJsonAsync($"{Incoming}/{broken.Id}/import", new { });
        using var second = await client.PostJsonAsync($"{Incoming}/{broken.Id}/import", new { });
        using var other = await client.PostJsonAsync($"{Incoming}/{misaddressed.Id}/import", new { });

        var firstData = await first.DataAsync();
        Assert.NotEqual(JsonValueKind.Null, firstData.GetProperty("import_error").ValueKind);
        Assert.Equal(JsonValueKind.Null, firstData.GetProperty("passive_invoice_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, firstData.GetProperty("imported_at").ValueKind);
        Assert.Equal(firstData.GetProperty("import_error").GetString(), (await second.DataAsync()).GetProperty("import_error").GetString());
        Assert.Equal("The invoice is addressed to a different VAT number.", (await other.DataAsync()).GetProperty("import_error").GetString());
    }

    /// <summary>An invoice whose file is neither stored nor at Aruba, an issued invoice and another company's invoice are not imported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_RejectsWhatCannotBeImported()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaImportMissing");
        var unknown = await factory.AddTransmissionAsync(world.Tenant, configure: t => t.ArubaId = null);
        var unpublished = await factory.AddTransmissionAsync(world.Tenant);
        var issued = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out);
        var foreign = await factory.AddTransmissionAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var withoutId = await client.PostJsonAsync($"{Incoming}/{unknown.Id}/import", new { });
        using var notPublished = await client.PostJsonAsync($"{Incoming}/{unpublished.Id}/import", new { });
        using var outgoing = await client.PostJsonAsync($"{Incoming}/{issued.Id}/import", new { });
        using var otherCompany = await client.PostJsonAsync($"{Incoming}/{foreign.Id}/import", new { });
        using var missing = await client.PostJsonAsync($"{Incoming}/{Guid.NewGuid()}/import", new { });

        Assert.Equal(HttpStatusCode.NotFound, withoutId.StatusCode);
        Assert.Equal("aruba_document_unavailable", (await withoutId.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("aruba_document_unavailable", (await notPublished.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("aruba_transmission_not_found", (await outgoing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, otherCompany.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>The import needs a session, the invoicing module and write access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_IsProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaImportAccess");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        var deniedEmail = await factory.AddInvoicingDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.PostJsonAsync($"{Incoming}/{invoice.Id}/import", new { });
        using var forbidden = await denied.PostJsonAsync($"{Incoming}/{invoice.Id}/import", new { });
        using var readOnly = await reader.PostJsonAsync($"{Incoming}/{invoice.Id}/import", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    /// <summary>An invoice that cannot be booked leaves no supplier and no supplier invoice behind, and imports once the books allow it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_LeavesNothingBehindWhenTheInvoiceCannotBeBooked()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaImportAtomic");
        var invoice = await factory.AddTransmissionAsync(world.Tenant, configure: t => t.Filename = "IT09876543210_00002.xml");
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "ARUBA-ATOMIC" });
        factory.Gateway().Publish("in", invoice.ArubaId, "xml", Encoding.UTF8.GetBytes(xml));
        var (invoicesBefore, contactsBefore) = await CountRowsAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var refused = await client.PostJsonAsync($"{Incoming}/{invoice.Id}/import", new { });
        var failed = await refused.DataAsync();
        var (invoicesAfter, contactsAfter) = await CountRowsAsync(world.Tenant);
        await factory.UseEuroBooksAsync(world.Tenant);
        using var retried = await client.PostJsonAsync($"{Incoming}/{invoice.Id}/import", new { });
        var imported = await retried.DataAsync();

        Assert.Contains("exchange rate", failed.GetProperty("import_error").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, failed.GetProperty("passive_invoice_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, failed.GetProperty("imported_at").ValueKind);
        Assert.Equal(invoicesBefore, invoicesAfter);
        Assert.Equal(contactsBefore, contactsAfter);
        Assert.Equal(JsonValueKind.String, imported.GetProperty("passive_invoice_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, imported.GetProperty("import_error").ValueKind);
        var (invoicesBooked, contactsBooked) = await CountRowsAsync(world.Tenant);
        Assert.Equal(invoicesBefore + 1, invoicesBooked);
        Assert.Equal(contactsBefore + 1, contactsBooked);
    }

    private Task<(int Invoices, int Contacts)> CountRowsAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async ctx => (
            await ctx.Set<PassiveInvoice>().IgnoreQueryFilters().CountAsync(p => p.TenantId == tenant),
            await ctx.Set<Contact>().IgnoreQueryFilters().CountAsync(c => c.TenantId == tenant)));
}
