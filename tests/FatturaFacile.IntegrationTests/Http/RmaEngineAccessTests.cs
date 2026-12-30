// <copyright file="RmaEngineAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.RmaEngineSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Who may read, request, approve and book labels of the RMA engine, the isolation of companies and the replay of requests.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RmaEngineAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Engine_ReadsAndWritesOnlyWithTheModuleAccess()
    {
        var world = await factory.SeedReturnsWorldAsync("EngAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(await factory.AddEngineDeniedAsync(world));
        var id = (await owner.RequestEngineRmaAsync(world, await owner.SellAsync(world, 4))).Id();
        var sale = await owner.SellAsync(world, 4);
        var body = new { customer_id = world.Customer, return_channel = "portal", source_type = "invoice", source_id = sale.Invoice, lines = new[] { new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "defective" } } };

        async Task<HttpStatusCode[]> TryAsync(HttpClient client)
        {
            using var summary = await client.GetAtAsync(EngineRoot + "/summary");
            using var sources = await client.GetAtAsync($"{EngineRoot}/sources?customer_id={world.Customer}");
            using var carriers = await client.GetAtAsync(EngineRoot + "/carriers");
            using var scan = await client.GetAtAsync($"{EngineRoot}/scan/{EngineNumber(1)}");
            using var policies = await client.GetAtAsync(EngineRoot + "/policies");
            using var list = await client.GetAtAsync(EngineRmas);
            using var show = await client.GetAtAsync($"{EngineRmas}/{id}");
            using var store = await client.PostAsJsonAsync(EngineRmas, body);
            using var policy = await client.PutAsJsonAsync(EngineRoot + "/policies", new { fiscal_country = "CH", return_window_days = 30, warranty_months = 24, restocking_fee_percent = 0 });
            using var approve = await client.PostAsJsonAsync($"{EngineRmas}/{id}/approve", new { generate_label = false });
            using var label = await client.PostAsJsonAsync($"{EngineRmas}/{id}/label", new { carrier_code = "dhl" });
            using var printed = await client.GetAtAsync($"{EngineRmas}/{id}/label");
            return [summary.StatusCode, sources.StatusCode, carriers.StatusCode, scan.StatusCode, policies.StatusCode, list.StatusCode, show.StatusCode, store.StatusCode, policy.StatusCode, approve.StatusCode, label.StatusCode, printed.StatusCode];
        }

        const HttpStatusCode ok = HttpStatusCode.OK;
        const HttpStatusCode forbidden = HttpStatusCode.Forbidden;
        Assert.Equal([ok, ok, ok, ok, ok, ok, ok, forbidden, forbidden, forbidden, forbidden, HttpStatusCode.UnprocessableEntity], await TryAsync(reader));
        Assert.Equal(Enumerable.Repeat(forbidden, 12), await TryAsync(denied));
    }

    [Fact]
    public async Task Approval_NeedsAnOwnerAnAdministratorOrThePermission()
    {
        var world = await factory.SeedReturnsWorldAsync("EngApprover");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var writer = await factory.CreateBearerClientAsync(await factory.AddEngineWriterAsync(world));
        using var approver = await factory.CreateBearerClientAsync(await factory.AddEngineApproverAsync(world));

        var requested = await writer.RequestEngineRmaAsync(world, await owner.SellAsync(world, 3));
        using var writerApproves = await writer.PostAsJsonAsync($"{EngineRmas}/{requested.Id()}/approve", new { });
        using var writerRejects = await writer.PostAsJsonAsync($"{EngineRmas}/{requested.Id()}/approve", new { rejection_reason = "No" });
        using var writerPolicy = await writer.PutAsJsonAsync(EngineRoot + "/policies", new { fiscal_country = "CH", return_window_days = 30, warranty_months = 24, restocking_fee_percent = 0 });
        var approved = await approver.DoEngineAsync(requested.Id(), "approve", new { generate_label = false });
        using var approverLabel = await approver.PostAsJsonAsync($"{EngineRmas}/{requested.Id()}/label", new { carrier_code = "gls" });
        var other = await writer.RequestEngineRmaAsync(world, await owner.SellAsync(world, 3));
        var byOwner = await owner.DoEngineAsync(other.Id(), "approve", new { carrier_code = "gls" });

        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (writerApproves.StatusCode, writerRejects.StatusCode, writerPolicy.StatusCode));
        Assert.Equal("approved", approved.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, approverLabel.StatusCode);
        Assert.Equal("in_transit", byOwner.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Rma_OfAnotherCompanyIsInvisible()
    {
        var world = await factory.SeedReturnsWorldAsync("EngTenantA");
        var other = await factory.SeedReturnsWorldAsync("EngTenantB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var rma = await client.RequestEngineRmaAsync(world, await client.SellAsync(world, 3));
        var traveling = await client.DoEngineAsync(rma.Id(), "approve", new { });
        var tracking = traveling.GetProperty("tracking_number").GetString()!;
        var sale = await client.SellAsync(world, 3);

        using var show = await foreign.GetAtAsync($"{EngineRmas}/{rma.Id()}");
        using var list = await foreign.GetAtAsync(EngineRmas);
        using var scan = await foreign.GetAtAsync($"{EngineRoot}/scan/{tracking}");
        using var approve = await foreign.PostAsJsonAsync($"{EngineRmas}/{rma.Id()}/approve", new { });
        using var label = await foreign.PostAsJsonAsync($"{EngineRmas}/{rma.Id()}/label", new { carrier_code = "dhl" });
        using var printed = await foreign.GetAtAsync($"{EngineRmas}/{rma.Id()}/label");
        using var steal = await foreign.PostAsJsonAsync(EngineRmas, new { customer_id = other.Customer, return_channel = "portal", source_type = "invoice", source_id = sale.Invoice, lines = new[] { new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "defective" } } });

        Assert.Equal((HttpStatusCode.NotFound, 0, HttpStatusCode.NotFound), (show.StatusCode, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength(), scan.StatusCode));
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound), (approve.StatusCode, label.StatusCode, printed.StatusCode));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "source_id"), (steal.StatusCode, string.Join(',', await steal.ErrorKeysAsync())));
    }

    [Fact]
    public async Task Request_RepeatedWithTheSameKeyCreatesOneReturn()
    {
        var world = await factory.SeedReturnsWorldAsync("EngIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 3);
        var body = new { customer_id = world.Customer, return_channel = "portal", source_type = "invoice", source_id = sale.Invoice, lines = new[] { new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "defective" } } };
        var key = Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(EngineRmas, body, key);
        using var replay = await client.PostIdempotentAsync(EngineRmas, body, key);
        using var list = await client.GetAtAsync(EngineRmas);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
    }
}
