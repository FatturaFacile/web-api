// <copyright file="BeekeepingApiaryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the beekeeping lookups and apiaries.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BeekeepingApiaryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/beekeeping";

    /// <summary>Anonymous users get 401, denied members 403, read-only accountants read but do not write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuthAndModuleAccess_AreEnforced()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeAuth");
        var (_, denied) = await factory.AddMemberAsync(world.Tenant, "BeeDenied", TenantRoles.Member, "deny:beekeeping");
        var (_, reader) = await factory.AddMemberAsync(world.Tenant, "BeeReader", TenantRoles.AccountantReadonly);
        using var anon = factory.CreateClient();
        using var deniedClient = await factory.CreateBearerClientAsync(denied);
        using var readerClient = await factory.CreateBearerClientAsync(reader);

        using var anonResponse = await anon.GetAtAsync($"{Root}/apiaries");
        using var deniedResponse = await deniedClient.GetAtAsync($"{Root}/lookups");
        using var readResponse = await readerClient.GetAtAsync($"{Root}/apiaries");
        using var writeResponse = await readerClient.PostJsonAsync($"{Root}/apiaries", new { code = "A", name = "A", country = "CH" });

        Assert.Equal(HttpStatusCode.Unauthorized, anonResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, writeResponse.StatusCode);
    }

    /// <summary>The lookups expose the value lists and parameters.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookups_ReturnReferenceData()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeLookups");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Root}/lookups");
        var data = (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");

        Assert.Equal(8, data.GetProperty("treatment_products").GetArrayLength());
        Assert.Equal("white", data.GetProperty("queen_colors").GetProperty("1").GetString());
        Assert.Equal(3000, data.GetProperty("parameters").GetProperty("foraging_radius_m").GetInt32());
    }

    /// <summary>Apiaries are created, listed, updated, isolated by tenant and deleted only when empty.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Apiaries_CrudValidationAndIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeApiaryA");
        var other = await factory.SeedInvoicingWorldAsync("BeeApiaryB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var created = await client.PostJsonAsync($"{Root}/apiaries", new { code = "AP1", name = "Monte", country = "CH", latitude = 46.1, longitude = 8.9 });
        var apiary = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        var id = apiary.Id();
        Assert.Equal(3000, apiary.GetProperty("foraging_radius_m").GetInt32());

        using var duplicate = await client.PostJsonAsync($"{Root}/apiaries", new { code = "AP1", name = "Twin", country = "CH" });
        using var invalid = await client.PostJsonAsync($"{Root}/apiaries", new { code = "AP2", name = "Half", country = "FR", latitude = 1 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        using var updated = await client.PutJsonAsync($"{Root}/apiaries/{id}", new { name = "Monte alto", apiary_type = "nomadic" });
        var changed = (await updated.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("Monte alto", changed.GetProperty("name").GetString());
        Assert.Equal("AP1", changed.GetProperty("code").GetString());

        using var shown = await client.GetAtAsync($"{Root}/apiaries/{id}");
        Assert.Equal(0, (await shown.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("hives_count").GetInt32());

        using var foreignShow = await otherClient.GetAtAsync($"{Root}/apiaries/{id}");
        using var foreignDelete = await otherClient.DeleteAtAsync($"{Root}/apiaries/{id}");
        using var foreignList = await otherClient.GetAtAsync($"{Root}/apiaries");
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(0, (await foreignList.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());

        using var hive = await client.PostJsonAsync($"{Root}/hives", new { apiary_id = id, code = "H1", hive_type = "langstroth" });
        var hiveId = (await hive.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var blocked = await client.DeleteAtAsync($"{Root}/apiaries/{id}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);

        using var hiveDeleted = await client.DeleteAtAsync($"{Root}/hives/{hiveId}");
        using var deleted = await client.DeleteAtAsync($"{Root}/apiaries/{id}");
        using var gone = await client.GetAtAsync($"{Root}/apiaries/{id}");
        Assert.Equal(HttpStatusCode.OK, hiveDeleted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }
}
