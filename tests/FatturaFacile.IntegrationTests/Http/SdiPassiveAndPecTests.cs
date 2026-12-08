// <copyright file="SdiPassiveAndPecTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SdiPassiveAndPecTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Import = SdiTestSupport.SdiRoot + "/passive/import";

    [Fact]
    public async Task PassiveImport_PreviewsThenReceivesTheInvoices_AndRecordsTheEnvelope()
    {
        var world = await factory.SeedPurchasesWorldAsync("SdiPassive");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 5), 1m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "SDI-1" });

        using var previewForm = Form(xml, "supplier.xml", "1");
        using var preview = await client.PostAsync(new Uri(Import, UriKind.Relative), previewForm);
        using var before = await client.GetAtAsync(SdiTestSupport.EnvelopesRoot + "?direction=inbound");
        using var received = await client.UploadFileAsync(Import, "file", xml, "supplier.xml", "sdi-passive-1");
        using var after = await client.GetAtAsync(SdiTestSupport.EnvelopesRoot + "?direction=inbound");

        var previewed = (await preview.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(JsonValueKind.Null, previewed.GetProperty("signature_verified").ValueKind);
        Assert.StartsWith("<!DOCTYPE html>", previewed.GetProperty("preview_html").GetString(), StringComparison.Ordinal);
        Assert.False(previewed.TryGetProperty("invoices", out _));
        Assert.Equal(0, (await before.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.Created, received.StatusCode);
        var entry = Assert.Single((await received.ReadJsonAsync()).GetProperty("data").GetProperty("invoices").EnumerateArray());
        Assert.Equal("SDI-1", entry.GetProperty("invoice").GetProperty("invoice_number").GetString());
        var envelope = Assert.Single((await after.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal("inbound_processed", envelope.GetProperty("status").GetString());
        Assert.Equal("supplier.xml", envelope.GetProperty("file_name").GetString());
    }

    [Fact]
    public async Task PassiveImport_ValidatesTheUpload()
    {
        var world = await factory.SeedPurchasesWorldAsync("SdiPassiveInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedProcurementEmail);

        using var extension = await client.UploadFileAsync(Import, "file", "<x/>", "supplier.pdf");
        using var missing = await client.UploadFileAsync(Import, "other", "<x/>");
        using var broken = await client.UploadFileAsync(Import, "file", "not a file", "supplier.xml.p7m");
        using var forbidden = await denied.UploadFileAsync(Import, "file", "<x/>");

        Assert.True((await extension.ReadJsonAsync()).HasError("file"));
        Assert.True((await missing.ReadJsonAsync()).HasError("file"));
        Assert.Equal("invalid_fatturapa", (await broken.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Integration_IssuesTheSelfInvoiceOfAForeignSupplier()
    {
        var world = await factory.SeedPurchasesWorldAsync("SdiIntegration");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 5), 1m);
        var received = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "SDI-INT" });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{SdiTestSupport.SdiRoot}/supplier-invoices/{received.Id}/generate-integration";

        using var notDue = await client.PostAsJsonAsync(path, new { });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var supplier = await ctx.Contacts.IgnoreQueryFilters().SingleAsync(c => c.Id == world.Supplier);
            supplier.ChangeCountry("DE");
            return await ctx.SaveChangesAsync();
        });
        using var undecided = await client.PostAsJsonAsync(path, new { });
        using var invalid = await client.PostAsJsonAsync(path, new { supply_kind = "both" });
        using var created = await client.PostAsJsonAsync(path, new { supply_kind = "services", date = "2026-03-05" });
        using var unknown = await client.PostAsJsonAsync($"{SdiTestSupport.SdiRoot}/supplier-invoices/{Guid.CreateVersion7()}/generate-integration", new { });

        Assert.True((await notDue.ReadJsonAsync()).HasError("supply_kind"));
        Assert.True((await undecided.ReadJsonAsync()).HasError("supply_kind"));
        Assert.True((await invalid.ReadJsonAsync()).HasError("supply_kind"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.StartsWith("AF-2026-", (await created.ReadJsonAsync()).GetProperty("data").GetProperty("invoice_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task PecTest_ReportsBothServers_AndIsForOwnersAndAdministrators()
    {
        var world = await factory.SeedSdiWorldAsync("SdiPec");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var unconfigured = await owner.PostAsJsonAsync(SdiTestSupport.PecTestPath, new { });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == world.Tenant);
            tenant.ConfigureSdiPecServers("localhost", 465, "localhost", 993);
            tenant.SetSdiPecLogin("user@pec.test", "unreadable");
            return await ctx.SaveChangesAsync();
        });
        using var unreachable = await owner.PostAsJsonAsync(SdiTestSupport.PecTestPath, new { });
        using var forbidden = await reader.PostAsJsonAsync(SdiTestSupport.PecTestPath, new { });
        using var unauthenticated = await anonymous.PostAsJsonAsync(SdiTestSupport.PecTestPath, new { });

        var first = (await unconfigured.ReadJsonAsync()).GetProperty("data");
        var second = (await unreachable.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, unconfigured.StatusCode);
        Assert.False(first.GetProperty("ok").GetBoolean());
        Assert.Contains("not fully configured", first.GetProperty("smtp").GetProperty("error").GetString(), StringComparison.Ordinal);
        Assert.Contains("SMTP server", second.GetProperty("smtp").GetProperty("error").GetString(), StringComparison.Ordinal);
        Assert.Contains("IMAP server", second.GetProperty("imap").GetProperty("error").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static MultipartFormDataContent Form(string content, string fileName, string previewOnly) => new()
    {
        { new StringContent(content), "file", fileName },
        { new StringContent(previewOnly), "preview_only" },
    };
}
