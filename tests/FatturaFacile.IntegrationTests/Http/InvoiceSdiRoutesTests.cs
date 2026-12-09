// <copyright file="InvoiceSdiRoutesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP tests of the SDI routes of the sales invoices.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class InvoiceSdiRoutesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicesTestSupport.Root;
    private const string Bulk = Root + "/send-sdi-bulk";

    [Fact]
    public async Task GenerateThenSend_KeepsTheFileNameAndLogsTheExchange()
    {
        var (_, client, id) = await ArrangeAsync("InvSdiSend");
        using var owner = client;

        using var generated = await owner.PostAsJsonAsync($"{Root}/{id}/generate-sdi-xml", new { });
        var file = (await generated.ReadJsonAsync()).GetProperty("data");
        using var sent = await owner.PostIdempotentAsync($"{Root}/{id}/send-sdi", new { }, "send-" + id);
        using var replay = await owner.PostIdempotentAsync($"{Root}/{id}/send-sdi", new { }, "send-" + id);
        var metadata = (await sent.ReadJsonAsync()).GetProperty("data");
        using var again = await owner.PostAsJsonAsync($"{Root}/{id}/send-sdi", new { });
        using var regenerate = await owner.PostAsJsonAsync($"{Root}/{id}/generate-sdi-xml", new { });
        using var logs = await owner.GetAtAsync($"{Root}/{id}/sdi-logs");
        var data = (await logs.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, generated.StatusCode);
        Assert.Equal("draft", file.GetProperty("sdi_status").GetString());
        Assert.Contains("<p:FatturaElettronica", file.GetProperty("xml_preview").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Accepted, sent.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, replay.StatusCode);
        Assert.Equal("sending", metadata.GetProperty("sdi_status").GetString());
        Assert.Equal(file.GetProperty("file_name").GetString(), metadata.GetProperty("file_name").GetString());
        Assert.False(metadata.TryGetProperty("xml_content", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("invoice"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, regenerate.StatusCode);
        var log = Assert.Single(data.GetProperty("outbound").EnumerateArray());
        Assert.Equal("success", log.GetProperty("status").GetString());
        Assert.True(log.GetProperty("response").GetProperty("accepted").GetBoolean());
        Assert.Empty(data.GetProperty("inbound").EnumerateArray());
    }

    [Fact]
    public async Task Send_RefusedByTheChannel_IsABadGatewayAndKeepsTheNameForTheRetry()
    {
        var (world, client, id) = await ArrangeAsync("InvSdiRefused", SdiChannels.Pec);
        using var owner = client;

        using var refused = await owner.PostAsJsonAsync($"{Root}/{id}/send-sdi", new { });
        using var bulk = await owner.PostAsJsonAsync(Bulk, new { invoice_ids = new[] { id } });
        var outcome = Assert.Single((await bulk.ReadJsonAsync()).GetProperty("data").GetProperty("results").EnumerateArray());
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == world.Tenant);
            tenant.ChooseSdiChannel(SdiChannels.Manual);
            return await ctx.SaveChangesAsync();
        });
        using var retried = await owner.PostAsJsonAsync($"{Root}/{id}/send-sdi", new { });
        using var logs = await owner.GetAtAsync($"{Root}/{id}/sdi-logs");
        var outbound = (await logs.ReadJsonAsync()).GetProperty("data").GetProperty("outbound").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.BadGateway, refused.StatusCode);
        Assert.Equal("failed", outcome.GetProperty("status").GetString());
        Assert.Equal("failed", outcome.GetProperty("sdi_status").GetString());
        Assert.Equal(HttpStatusCode.Accepted, retried.StatusCode);
        Assert.Equal(3, outbound.Count);
        _ = Assert.Single(outbound.Select(l => l.GetProperty("file_name").GetString()).Distinct());
    }

    [Fact]
    public async Task Bulk_ReportsEveryInvoiceAndGoesOnAfterAFailure()
    {
        var (world, client, id) = await ArrangeAsync("InvSdiBulk");
        using var owner = client;
        var bare = await factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Customer, "IT");
            contact.SetLegalProfile(LegalTypes.Company, "No Address", null, null);
            contact.AssignTenant(world.Tenant);
            ctx.Contacts.Add(contact);
            await ctx.SaveChangesAsync();
            return contact.Id;
        });
        var incomplete = (await owner.CreateInvoiceAsync(InvoicesTestSupport.Body(bare))).Id();
        var unknown = Guid.CreateVersion7().ToString();

        using var response = await owner.PostAsJsonAsync(Bulk, new { invoice_ids = new[] { incomplete, unknown, id } });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var results = data.GetProperty("results").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, data.GetProperty("sent").GetInt32());
        Assert.Equal(2, data.GetProperty("failed").GetInt32());
        Assert.NotEmpty(results[0].GetProperty("errors").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, results[1].GetProperty("invoice_number").ValueKind);
        Assert.Equal("sent", results[2].GetProperty("status").GetString());
        Assert.Equal("sending", results[2].GetProperty("sdi_status").GetString());
    }

    [Fact]
    public async Task Bulk_ValidatesTheIdentifiers()
    {
        var (_, client, _) = await ArrangeAsync("InvSdiBulkRules");
        using var owner = client;

        using var missing = await owner.PostAsJsonAsync(Bulk, new { });
        using var type = await owner.PostAsJsonAsync(Bulk, new { invoice_ids = "x" });
        using var item = await owner.PostAsJsonAsync(Bulk, new { invoice_ids = new[] { "x" } });

        Assert.True((await missing.ReadJsonAsync()).HasError("invoice_ids"));
        Assert.True((await type.ReadJsonAsync()).HasError("invoice_ids"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, item.StatusCode);
        Assert.True((await item.ReadJsonAsync()).HasError("invoice_ids.0"));
    }

    [Fact]
    public async Task Routes_AreGuarded()
    {
        var (world, client, id) = await ArrangeAsync("InvSdiGuard");
        using var owner = client;
        var other = await factory.SeedSdiWorldAsync("InvSdiGuardOther");
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var cookie = factory.CreateHttpsClient();
        _ = await cookie.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var unauthenticated = await anonymous.GetAtAsync($"{Root}/{id}/sdi-logs");
        using var forbidden = await denied.GetAtAsync($"{Root}/{id}/sdi-logs");
        using var readOnly = await reader.PostAsJsonAsync($"{Root}/{id}/send-sdi", new { });
        using var readOnlyBulk = await reader.PostAsJsonAsync(Bulk, new { invoice_ids = new[] { id } });
        using var read = await reader.GetAtAsync($"{Root}/{id}/sdi-logs");
        using var foreignSend = await stranger.PostAsJsonAsync($"{Root}/{id}/send-sdi", new { });
        using var foreignXml = await stranger.PostAsJsonAsync($"{Root}/{id}/generate-sdi-xml", new { });
        using var foreignLogs = await stranger.GetAtAsync($"{Root}/{id}/sdi-logs");
        using var csrf = await cookie.PostAsJsonAsync($"{Root}/{id}/send-sdi", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyBulk.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignSend.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignXml.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignLogs.StatusCode);
        Assert.Equal(419, (int)csrf.StatusCode);
    }

    private async Task<(SdiWorld World, HttpClient Client, string InvoiceId)> ArrangeAsync(string label, string channel = SdiChannels.Manual)
    {
        var world = await factory.SeedSdiWorldAsync(label, channel);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer));
        return (world, client, invoice.Id());
    }
}
