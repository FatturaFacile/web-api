// <copyright file="ProcurementDropshipmentsAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementDropshipmentsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementDropshipmentsAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var statuses = await SendAllAsync(anonymous, Guid.NewGuid());

        Assert.Equal(7, statuses.Length);
        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpDenied");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var statuses = await SendAllAsync(denied, id);

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Forbidden, status));
        var (status, ddt, _, source) = await factory.DropshipmentStateAsync(id);
        Assert.Equal(("pending", null, "auto"), (status, ddt, source));
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpReader");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var statuses = await SendAllAsync(reader, id);

        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], statuses);
        var (status, ddt, _, source) = await factory.DropshipmentStateAsync(id);
        Assert.Equal(("pending", null, "auto"), (status, ddt, source));
    }

    [Fact]
    public async Task VatDecisions_AreRefusedWith403ToARoleThatDoesNotDecideOnTaxes()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpVatRole");
        var (id, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        var member = await factory.AddDropshipRoleUserAsync(world.Tenant, TenantRoles.Member);
        var admin = await factory.AddDropshipRoleUserAsync(world.Tenant, TenantRoles.Admin);
        using var memberClient = await factory.CreateBearerClientAsync(member);
        using var adminClient = await factory.CreateBearerClientAsync(admin);

        using var overridden = await memberClient.PutAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme", new { vat_scheme = "export", reason = "Agreed with me" });
        using var recomputed = await memberClient.PostAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme/recompute", new { });
        using var allowed = await adminClient.PutAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme", new { vat_scheme = "export", reason = "Agreed with me" });

        Assert.Equal(HttpStatusCode.Forbidden, overridden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, recomputed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal("manual", (await factory.DropshipmentStateAsync(id)).VatSource);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.NewGuid();

        var writes = await SendWritesAsync(client, id);

        Assert.Equal(5, writes.Length);
        Assert.All(writes, status => Assert.Equal(419, (int)status));
    }

    [Fact]
    public async Task DropshipmentsOfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("DrpForeign");
        var (foreign, _, foreignSalesOrder) = await factory.AddDropshipmentAsync(foreignWorld.Tenant);
        var (own, _, _) = await factory.AddDropshipmentAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var statuses = await SendAllAsync(http, foreign, skipList: true, skipCreate: true);
        var list = await http.ReadDataAsync(DropshipmentsRoot);
        var filtered = await http.ReadDataAsync($"{DropshipmentsRoot}?sales_order_id={foreignSalesOrder}");

        Assert.Equal(5, statuses.Length);
        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.NotFound, status));
        Assert.Equal([own.ToString()], list.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(0, filtered.GetArrayLength());
        var (status, ddt, _, source) = await factory.DropshipmentStateAsync(foreign);
        Assert.Equal(("pending", null, "auto"), (status, ddt, source));
    }

    [Fact]
    public async Task Create_WithTheSalesOrderOrSupplierOfAnotherTenantIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("DrpCreateTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("DrpCreateForeign");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var (foreignSalesOrder, foreignItems) = await factory.AddDropshipSalesOrderAsync(foreignWorld.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(DropshipmentsRoot, CreateBody(foreignSalesOrder, supplier, foreignItems));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["sales_order_id"], await response.ErrorKeysAsync());
        Assert.Equal(0, await factory.DropshipmentCountAsync(foreignSalesOrder));
    }

    private static async Task<HttpStatusCode[]> SendAllAsync(HttpClient client, Guid id, bool skipList = false, bool skipCreate = false)
    {
        var responses = new List<HttpResponseMessage>();
        if (!skipList)
        {
            responses.Add(await client.GetAtAsync(DropshipmentsRoot));
        }

        if (!skipCreate)
        {
            responses.Add(await client.PostAsJsonAsync(DropshipmentsRoot, CreateBody(Guid.NewGuid(), Guid.NewGuid(), [Guid.NewGuid()])));
        }

        responses.Add(await client.GetAtAsync($"{DropshipmentsRoot}/{id}"));
        responses.AddRange(await SendWriteResponsesAsync(client, id));
        return Statuses(responses);
    }

    private static async Task<HttpStatusCode[]> SendWritesAsync(HttpClient client, Guid id)
    {
        List<HttpResponseMessage> responses =
        [
            await client.PostAsJsonAsync(
                DropshipmentsRoot,
                CreateBody(Guid.NewGuid(), Guid.NewGuid(), [Guid.NewGuid()])),
            ..await SendWriteResponsesAsync(client, id),
        ];
        return Statuses(responses);
    }

    private static async Task<HttpResponseMessage[]> SendWriteResponsesAsync(HttpClient client, Guid id) =>
    [
        await client.PostAsJsonAsync($"{DropshipmentsRoot}/{id}/ddt", new { }),
        await client.PostAsJsonAsync($"{DropshipmentsRoot}/{id}/deliveries", new { }),
        await client.PutAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme", new { vat_scheme = "export", reason = "Agreed with the accountant" }),
        await client.PostAsJsonAsync($"{DropshipmentsRoot}/{id}/vat-scheme/recompute", new { }),
    ];

    private static HttpStatusCode[] Statuses(List<HttpResponseMessage> responses)
    {
        var statuses = responses.Select(response => response.StatusCode).ToArray();
        foreach (var response in responses)
        {
            response.Dispose();
        }

        return statuses;
    }
}
