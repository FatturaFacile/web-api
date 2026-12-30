// <copyright file="InventoryCarriersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryCarriersTests(CarrierFactory factory) : IClassFixture<CarrierFactory>
{
    private const string Root = InventoryTestSupport.Root + "/carriers";

    [Fact]
    public async Task Drivers_AreListed()
    {
        var world = await factory.SeedInventoryWorldAsync("Car");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var drivers = await client.GetAtAsync(InventoryTestSupport.Root + "/carrier-drivers");

        Assert.Equal(HttpStatusCode.OK, drivers.StatusCode);
        Assert.Contains("dhl", await drivers.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Create_List_AndUpdate_KeepTheSecretsHidden()
    {
        var world = await factory.SeedInventoryWorldAsync("Car");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, InventoryCarrierBodies.Dhl("DHL-1"));
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var updated = await client.PutAsJsonAsync($"{Root}/{data.Id()}", new { name = "DHL Express", is_active = false, credentials = new { api_key = "new" } });
        using var list = await client.GetAtAsync(Root);
        using var duplicate = await client.PostAsJsonAsync(Root, InventoryCarrierBodies.Dhl("DHL-1"));
        using var unknownDriver = await client.PostAsJsonAsync(Root, new { code = "X", name = "X", driver = "pigeon" });
        using var missing = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { name = "Nope" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        // The names of the configured credentials are listed, their values never
        Assert.DoesNotContain("\"secret\"", await created.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("DHL Express", (await updated.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownDriver.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Rates_AreQuotedThroughTheGateway_AndGuardedByTheCarrierState()
    {
        var world = await factory.SeedInventoryWorldAsync("Car");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var recipient = new { name = "Bob", address = "Rue 1", city = "Geneva", postal_code = "1200", country = "CH", phone = "1", email = "b@x.test" };

        var dhl = await client.CreateAsync(Root, InventoryCarrierBodies.Dhl("DHL-2"));
        var local = await client.CreateAsync(Root, new { code = "OWN", name = "Own", driver = "local" });
        using var quoted = await client.PostAsJsonAsync($"{Root}/{dhl.Id()}/rates", new { packages_count = 2, gross_weight_kg = 3.5, recipient });
        using var noRates = await client.PostAsJsonAsync($"{Root}/{local.Id()}/rates", new { recipient });
        using var deactivated = await client.PutAsJsonAsync($"{Root}/{dhl.Id()}", new { is_active = false });
        using var inactive = await client.PostAsJsonAsync($"{Root}/{dhl.Id()}/rates", new { recipient });
        using var missing = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/rates", new { recipient });

        Assert.Equal(HttpStatusCode.OK, quoted.StatusCode);
        Assert.Contains("EXP", await quoted.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRates.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deactivated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task TestConnection_ChecksTheCredentialsFirst()
    {
        var world = await factory.SeedInventoryWorldAsync("Car");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var dhl = await client.CreateAsync(Root, InventoryCarrierBodies.Dhl("DHL-3"));
        var local = await client.CreateAsync(Root, new { code = "OWN2", name = "Own", driver = "local" });
        var incomplete = await client.CreateAsync(Root, new { code = "UPS-1", name = "UPS", driver = "ups" });

        using var ok = await client.PostAsync($"{Root}/{dhl.Id()}/test-connection", content: null);
        using var okLocal = await client.PostAsync($"{Root}/{local.Id()}/test-connection", content: null);
        using var noCredentials = await client.PostAsync($"{Root}/{incomplete.Id()}/test-connection", content: null);

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.True((await ok.ReadJsonAsync()).GetProperty("data").GetProperty("ok").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, okLocal.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCredentials.StatusCode);
    }
}
