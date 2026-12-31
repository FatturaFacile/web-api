// <copyright file="BondedWarehouseAuthorizationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BondedWarehousesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the bonded warehouse authorizations, dashboard and reference.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BondedWarehouseAuthorizationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Authorizations = Root + "/authorizations";

    /// <summary>Authorizations are registered, listed, changed and deleted inside their tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Authorizations_CrudWithRolesAndTenantIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("BondAuthA");
        var other = await factory.SeedInvoicingWorldAsync("BondAuthB");
        var (warehouse, _) = await factory.SeedBondedMasterDataAsync(world.Tenant);
        var reader = await factory.InGlobalScopeAsync(async context =>
        {
            var user = await TestData.AddUserAsync(context, $"reader-{Guid.NewGuid():N}@bond.test", activeTenantId: world.Tenant);
            _ = await TestData.AddMembershipAsync(context, world.Tenant, user.Id, TenantRoles.AccountantReadonly);
            return user.Email!;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var readerClient = await factory.CreateBearerClientAsync(reader);
        using var anonymous = factory.CreateClient();

        var created = await CreatedAsync(client, Authorizations, AuthorizationBody(warehouse, "IT-AUTH-1"));
        var id = created.Id();
        Assert.Equal("10000.00", created.GetProperty("cgu_available_amount").GetString());

        using var unauthenticated = await anonymous.GetAtAsync(Authorizations);
        using var forbidden = await readerClient.PostJsonAsync(Authorizations, AuthorizationBody(warehouse, "IT-AUTH-2"));
        using var empty = await client.PostJsonAsync(Authorizations, new { });
        using var wrongType = await client.PostJsonAsync(Authorizations, new { warehouse_id = 5 });
        using var taken = await client.PostJsonAsync(Authorizations, AuthorizationBody(warehouse, "IT-AUTH-1"));
        using var unknownWarehouse = await otherClient.PostJsonAsync(Authorizations, AuthorizationBody(warehouse, "IT-AUTH-3"));
        using var foreignShow = await otherClient.GetAtAsync($"{Authorizations}/{id}");
        using var foreignDelete = await otherClient.DeleteAsync(new Uri($"{Authorizations}/{id}", UriKind.Relative));
        using var updated = await client.PutJsonAsync($"{Authorizations}/{id}", AuthorizationBody(warehouse, "IT-AUTH-1", ceiling: 500m));
        using var missing = await client.PutJsonAsync($"{Authorizations}/{Guid.NewGuid()}", AuthorizationBody(warehouse, "IT-AUTH-9"));

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        Assert.Equal(1, (await ReadDataAsync(readerClient, $"{Authorizations}?search=auth-1&is_active=true&regime_type=CDU_Private_7100&aeo_status=None")).GetArrayLength());
        Assert.Equal(0, (await ReadDataAsync(otherClient, Authorizations)).GetArrayLength());
        var dashboard = await ReadDataAsync(readerClient, $"{Root}/dashboard");
        Assert.Equal(1, dashboard.GetProperty("authorizations").GetProperty("total").GetInt32());
        Assert.Equal("500.00", dashboard.GetProperty("cgu")[0].GetProperty("ceiling").GetString());
        Assert.Equal(100m, dashboard.GetProperty("aeo_compliance_score").GetDecimal());
        Assert.Equal(4, (await ReadDataAsync(readerClient, $"{Root}/reference")).GetProperty("regime_types").GetArrayLength());

        using var deleted = await client.DeleteAsync(new Uri($"{Authorizations}/{id}", UriKind.Relative));
        using var gone = await client.GetAtAsync($"{Authorizations}/{id}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        _ = await CreatedAsync(client, Authorizations, AuthorizationBody(warehouse, "IT-AUTH-1"));
    }
}
