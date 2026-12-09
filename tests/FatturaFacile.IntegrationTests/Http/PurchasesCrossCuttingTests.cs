// <copyright file="PurchasesCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PurchasesCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_IsUnauthorizedOnEveryEndpoint()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrossAnon");
        var endpoints = await factory.SeedEndpointsAsync(world);
        using var client = factory.CreateHttpsClient(handleCookies: false);

        foreach (var endpoint in endpoints)
        {
            using var request = endpoint.ToRequest();
            using var response = await client.SendAsync(request);
            Assert.True(response.StatusCode == HttpStatusCode.Unauthorized, endpoint.Describe(response));
        }
    }

    [Fact]
    public async Task UserWithoutTheProcurementModule_IsForbiddenOnEveryEndpoint()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrossDenied");
        var endpoints = await factory.SeedEndpointsAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.DeniedProcurementEmail);

        foreach (var endpoint in endpoints)
        {
            using var request = endpoint.ToRequest();
            using var response = await client.SendAsync(request);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, endpoint.Describe(response));
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrossReader");
        var endpoints = await factory.SeedEndpointsAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var endpoint in endpoints)
        {
            using var request = endpoint.ToRequest();
            using var response = await client.SendAsync(request);
            var expected = endpoint.Write ? HttpStatusCode.Forbidden : HttpStatusCode.OK;
            Assert.True(response.StatusCode == expected, endpoint.Describe(response));
        }
    }

    [Fact]
    public async Task PlainMember_UsesProcurementButNotTheLedgerOrTreasuryEndpoints()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrossMember");
        var endpoints = await factory.SeedEndpointsAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);
        string[] restricted =
        [
            PurchasesTestSupport.CostRulesRoot,
            "/cost-account",
            "/competence",
            "/mark-paid",
            PurchasesTestSupport.ExportRoot,
        ];

        foreach (var endpoint in endpoints.Where(e => restricted.Any(r => e.Path.Contains(r, StringComparison.Ordinal))))
        {
            using var request = endpoint.ToRequest();
            using var response = await client.SendAsync(request);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, endpoint.Describe(response));
        }

        using var orders = await client.GetAtAsync(PurchasesTestSupport.OrdersRoot);
        Assert.Equal(HttpStatusCode.OK, orders.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrossCsrf");
        var endpoints = await factory.SeedEndpointsAsync(world);
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        foreach (var endpoint in endpoints.Where(e => e.Write))
        {
            using var request = endpoint.ToRequest();
            using var response = await client.SendAsync(request);
            Assert.True((int)response.StatusCode == 419, endpoint.Describe(response));
        }
    }

    [Fact]
    public async Task PostEndpoints_WithAnIdempotencyKey_ReplayTheStoredResponse()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrossIdem");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await factory.AddOrderAsync(world.Tenant, world.Supplier, "PO-IDEM-1");
        var source = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { ExchangeRate = 1.1m });
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "IDEM-1" });
        var sdi = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "IDEM-2" });

        await AssertReplayAsync(key => client.PostIdempotentAsync(PurchasesTestSupport.OrdersRoot, PurchasesTestSupport.OrderBody(world.Supplier), key));
        var costAccount = (await factory.PostingAccountsAsync(world.Tenant))[PostingAccountRoles.PurchaseExpense];
        await AssertReplayAsync(key => client.PostIdempotentAsync(PurchasesTestSupport.CostRulesRoot, new { supplier_id = world.Supplier, keyword = "idem", cost_account_id = costAccount }, key));
        await AssertReplayAsync(key => client.PostIdempotentAsync($"{PurchasesTestSupport.OrdersRoot}/{sent.Id}/receive", new { lines = new Dictionary<string, decimal> { [sent.ItemIds[0].ToString()] = 1m } }, key));
        await AssertReplayAsync(key => client.PostIdempotentAsync($"{PurchasesTestSupport.PassiveInvoicesRoot}/scan-qr-bill", new { qr_payload = QrBillTestPayload.Build(), exchange_rate = 1m }, key));
        await AssertReplayAsync(key => client.PostIdempotentAsync($"{PurchasesTestSupport.PassiveInvoicesRoot}/{source.Id}/self-invoice", new { document_type = "TD16", date = "2026-03-20", tax_rate = 22m }, key));
        await AssertReplayAsync(key => client.UploadFileAsync(PurchasesTestSupport.PassiveInvoicesRoot + "/receive-xml", "file", xml, "invoice.xml", key));
        await AssertReplayAsync(key => client.UploadFileAsync(PurchasesTestSupport.PassiveInvoicesRoot + "/import-sdi", "xml_file", sdi, "invoice.xml", key));
    }

    private static async Task AssertReplayAsync(Func<string, Task<HttpResponseMessage>> send)
    {
        var key = "purchases-" + Guid.NewGuid().ToString("N");

        using var first = await send(key);
        using var replay = await send(key);

        Assert.True(first.IsSuccessStatusCode, "first answered " + ((int)first.StatusCode).ToString(System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(first.StatusCode, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
    }
}
