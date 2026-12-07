// <copyright file="LedgerUsTaxNexusTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.UsTaxTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerUsTaxNexusTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Nexus_IsCreatedAndListedByStateAndStartDay()
    {
        using var world = await factory.SeedVatWorldAsync("UtNexusList");

        using var created = await world.Client.PostAsJsonAsync(UsTaxNexusRoot, NexusBody("tx", "2024-01-01"));
        var json = await created.ReadJsonAsync();
        _ = await world.Client.CreateNexusAsync(NexusBody("CA", "2022-05-01"));
        _ = await world.Client.CreateNexusAsync(NexusBody("CA", "2021-05-01", "2021-12-31"));
        var list = await world.Client.ReadDataAsync(UsTaxNexusRoot);

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Nexus created successfully", json.GetProperty("message").GetString());
        Assert.Equal(("TX", "physical", "2024-01-01", "REG-1", "100000.00", 200), (data.GetProperty("state").GetString(), data.GetProperty("nexus_type").GetString(), data.GetProperty("established_on").GetString(), data.GetProperty("registration_number").GetString(), data.GetProperty("sales_threshold").GetString(), data.GetProperty("transactions_threshold").GetInt32()));
        Assert.Equal([("CA", "2021-05-01"), ("CA", "2022-05-01"), ("TX", "2024-01-01")], list.EnumerateArray().Select(n => (n.GetProperty("state").GetString()!, n.GetProperty("established_on").GetString()!)));
        Assert.Equal("2021-12-31", list[0].GetProperty("ended_on").GetString());
    }

    [Fact]
    public async Task Nexus_IsUpdatedWithoutChangingItsState()
    {
        using var world = await factory.SeedVatWorldAsync("UtNexusUpdate");
        var nexus = await world.Client.CreateNexusAsync(NexusBody("CA"));
        var path = $"{UsTaxNexusRoot}/{nexus.Id()}";

        using var updated = await world.Client.PutAsJsonAsync(path, new { state = "NY", nexus_type = "economic", ended_on = "2025-12-31", registration_number = (string?)null, sales_threshold = (decimal?)null, transactions_threshold = 5 });
        var json = await updated.ReadJsonAsync();
        using var untouched = await world.Client.PutAsJsonAsync(path, new { });

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Nexus updated successfully", json.GetProperty("message").GetString());
        Assert.Equal(("CA", "economic", "2025-12-31", 5), (data.GetProperty("state").GetString(), data.GetProperty("nexus_type").GetString(), data.GetProperty("ended_on").GetString(), data.GetProperty("transactions_threshold").GetInt32()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("registration_number").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("sales_threshold").ValueKind);
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
    }

    [Fact]
    public async Task Nexus_IsDeleted()
    {
        using var world = await factory.SeedVatWorldAsync("UtNexusDelete");
        var nexus = await world.Client.CreateNexusAsync(NexusBody());

        using var deleted = await world.Client.DeleteAtAsync($"{UsTaxNexusRoot}/{nexus.Id()}");
        var json = await deleted.ReadJsonAsync();
        using var again = await world.Client.DeleteAtAsync($"{UsTaxNexusRoot}/{nexus.Id()}");
        var list = await world.Client.ReadDataAsync(UsTaxNexusRoot);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Nexus deleted successfully", json.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Create_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("UtNexusInvalid");

        using var empty = await world.Client.PostAsJsonAsync(UsTaxNexusRoot, new { });
        using var badValues = await world.Client.PostAsJsonAsync(UsTaxNexusRoot, new { state = "T", nexus_type = "other", established_on = "2026-01-01" });
        using var reversed = await world.Client.PostAsJsonAsync(UsTaxNexusRoot, NexusBody("CA", "2026-02-01", "2026-01-01"));
        using var negative = await world.Client.PostAsJsonAsync(UsTaxNexusRoot, new { state = "CA", nexus_type = "physical", established_on = "2026-01-01", sales_threshold = -1, transactions_threshold = -1, registration_number = new string('r', 61) });
        using var types = await world.Client.PostAsJsonAsync(UsTaxNexusRoot, new { state = 1, nexus_type = 2, established_on = "x", ended_on = "y", sales_threshold = "z", transactions_threshold = "w" });

        Assert.All(new[] { empty, badValues, reversed, negative, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["established_on", "nexus_type", "state"], await UsTaxErrorKeysAsync(empty));
        Assert.Equal(["nexus_type", "state"], await UsTaxErrorKeysAsync(badValues));
        Assert.Equal(["ended_on"], await UsTaxErrorKeysAsync(reversed));
        Assert.Equal(["registration_number", "sales_threshold", "transactions_threshold"], await UsTaxErrorKeysAsync(negative));
        Assert.Contains("state", await UsTaxErrorKeysAsync(types));
    }

    [Fact]
    public async Task Update_RejectsInvalidBodiesAndUnknownIds()
    {
        using var world = await factory.SeedVatWorldAsync("UtNexusUpdateInvalid");
        var nexus = await world.Client.CreateNexusAsync(NexusBody("CA", "2026-03-01"));
        var path = $"{UsTaxNexusRoot}/{nexus.Id()}";

        using var reversed = await world.Client.PutAsJsonAsync(path, new { ended_on = "2026-02-01" });
        using var blank = await world.Client.PutAsJsonAsync(path, new { nexus_type = string.Empty, established_on = (string?)null });
        using var badType = await world.Client.PutAsJsonAsync(path, new { nexus_type = "other", sales_threshold = -5 });
        using var missing = await world.Client.PutAsJsonAsync($"{UsTaxNexusRoot}/{Guid.NewGuid()}", new { nexus_type = "physical" });
        using var missingDelete = await world.Client.DeleteAtAsync($"{UsTaxNexusRoot}/{Guid.NewGuid()}");

        Assert.Equal(["ended_on"], await UsTaxErrorKeysAsync(reversed));
        Assert.Equal(["established_on", "nexus_type"], await UsTaxErrorKeysAsync(blank));
        Assert.Equal(["nexus_type", "sales_threshold"], await UsTaxErrorKeysAsync(badType));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingDelete.StatusCode);
    }

    [Fact]
    public async Task Nexus_OfAnotherTenantIsInvisible()
    {
        using var world = await factory.SeedVatWorldAsync("UtNexusIsolation");
        using var other = await factory.SeedVatWorldAsync("UtNexusIsolationOther");
        var theirs = await other.Client.CreateNexusAsync(NexusBody());

        var own = await world.Client.ReadDataAsync(UsTaxNexusRoot);
        using var update = await world.Client.PutAsJsonAsync($"{UsTaxNexusRoot}/{theirs.Id()}", new { nexus_type = "economic" });
        using var delete = await world.Client.DeleteAtAsync($"{UsTaxNexusRoot}/{theirs.Id()}");

        Assert.Equal(0, own.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
