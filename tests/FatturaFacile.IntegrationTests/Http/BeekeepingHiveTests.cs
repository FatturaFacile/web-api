// <copyright file="BeekeepingHiveTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of hives, inspections and the withdrawal lock.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BeekeepingHiveTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/beekeeping";

    /// <summary>Hives are created with queen marking and QR token, filtered, updated, resolved by QR and isolated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Hives_CrudQrAndIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeHiveA");
        var other = await factory.SeedInvoicingWorldAsync("BeeHiveB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var apiaryId = await CreateApiaryAsync(client, "AP1");

        var nucleus = await CreateHiveAsync(client, new { apiary_id = apiaryId, code = "N1", hive_type = "nucleus", queen_year = 2024 });
        var id = nucleus.Id();
        Assert.True(nucleus.GetProperty("is_nucleus").GetBoolean());
        Assert.Equal("green", nucleus.GetProperty("queen_marking_color").GetString());
        Assert.Equal(24, nucleus.GetProperty("qr_token").GetString()!.Length);
        Assert.Equal("AP1", nucleus.GetProperty("apiary").GetProperty("code").GetString());

        using var duplicate = await client.PostJsonAsync($"{Root}/hives", new { apiary_id = apiaryId, code = "N1", hive_type = "top_bar" });
        using var unknownApiary = await client.PostJsonAsync($"{Root}/hives", new { apiary_id = Guid.NewGuid(), code = "N2", hive_type = "top_bar" });
        using var invalid = await client.PostJsonAsync($"{Root}/hives", new { code = "N3", hive_type = "box" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownApiary.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        using var updated = await client.PutJsonAsync($"{Root}/hives/{id}", new { hive_type = "langstroth", status = "sold" });
        var changed = (await updated.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.False(changed.GetProperty("is_nucleus").GetBoolean());

        using var sold = await client.GetAtAsync($"{Root}/hives?apiary_id={apiaryId}&status=sold");
        using var active = await client.GetAtAsync($"{Root}/hives?status=active");
        Assert.Equal(1, (await sold.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await active.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());

        var token = changed.GetProperty("qr_token").GetString();
        using var byQr = await client.GetAtAsync($"{Root}/hives/by-qr/{token}");
        using var foreignQr = await otherClient.GetAtAsync($"{Root}/hives/by-qr/{token}");
        using var foreignShow = await otherClient.GetAtAsync($"{Root}/hives/{id}");
        using var foreignHistory = await otherClient.GetAtAsync($"{Root}/hives/{id}/inspections");
        using var foreignUpdate = await otherClient.PutJsonAsync($"{Root}/hives/{id}", new { notes = "x" });
        Assert.Equal(HttpStatusCode.OK, byQr.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignQr.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignHistory.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
    }

    /// <summary>An inspection updates the colony, raises alerts and orphans a queenless hive until the queen is seen again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inspections_UpdateColonyAndRaiseAlerts()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeInspect");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var apiaryId = await CreateApiaryAsync(client, "AP1");
        var id = (await CreateHiveAsync(client, new { apiary_id = apiaryId, code = "H1", hive_type = "dadant_blatt" })).Id();

        using var first = await client.PostJsonAsync($"{Root}/hives/{id}/inspections", new { strength_score = 1, supers_added = 2, brood_frames = 5 });
        var inspection = (await first.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        Assert.Contains("queenless", Alerts(inspection));
        Assert.Contains("weak_colony", Alerts(inspection));

        var orphaned = await HiveAsync(client, id);
        Assert.Equal("orphaned", orphaned.GetProperty("status").GetString());
        Assert.Equal(2, orphaned.GetProperty("supers_count").GetInt32());

        using var second = await client.PostJsonAsync($"{Root}/hives/{id}/inspections", new { queen_seen = true, supers_removed = 1 });
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        var recovered = await HiveAsync(client, id);
        Assert.Equal("active", recovered.GetProperty("status").GetString());
        Assert.Equal(1, recovered.GetProperty("supers_count").GetInt32());

        using var history = await client.GetAtAsync($"{Root}/hives/{id}/inspections");
        Assert.Equal(2, (await history.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());

        using var invalid = await client.PostJsonAsync($"{Root}/hives/{id}/inspections", new { swarm_cells_destroyed = 2, feeding_type = "syrup", inspected_at = "2999-01-01" });
        using var missing = await client.PostJsonAsync($"{Root}/hives/{Guid.NewGuid()}/inspections", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A batch inspection covers the chosen hives of the apiary and rejects incomplete or foreign requests.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BatchInspection_RecordsSelectedHives()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeBatch");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var apiaryId = await CreateApiaryAsync(client, "AP1");
        var first = (await CreateHiveAsync(client, new { apiary_id = apiaryId, code = "H1", hive_type = "langstroth" })).Id();
        var second = (await CreateHiveAsync(client, new { apiary_id = apiaryId, code = "H2", hive_type = "langstroth" })).Id();

        using var batch = await client.PostJsonAsync($"{Root}/inspections/batch", new { apiary_id = apiaryId, hive_ids = new[] { first, second }, queen_seen = true });
        Assert.Equal(2, (await batch.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetArrayLength());

        using var incomplete = await client.PostJsonAsync($"{Root}/inspections/batch", new { queen_seen = true });
        using var unknown = await client.PostJsonAsync($"{Root}/inspections/batch", new { apiary_id = apiaryId, hive_ids = new[] { Guid.NewGuid() } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    /// <summary>A running withdrawal period locks the hive and refuses new honey supers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Withdrawal_BlocksSupers()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeLock");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var apiaryId = await CreateApiaryAsync(client, "AP1");
        var id = (await CreateHiveAsync(client, new { apiary_id = apiaryId, code = "H1", hive_type = "langstroth" })).Id();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var treatment = new VarroaTreatment
            {
                ApiaryId = Guid.Parse(apiaryId),
                TreatmentDate = today.AddDays(-1),
                WithdrawalDays = 30,
                WithdrawalEndDate = today.AddDays(29),
                Product = "amitraz",
                ActiveSubstance = "amitraz",
            };
            treatment.AssignTenant(world.Tenant);
            _ = ctx.Set<VarroaTreatment>().Add(treatment);
            return await ctx.SaveChangesAsync();
        });

        var locked = await HiveAsync(client, id);
        Assert.Equal(29, locked.GetProperty("withdrawal_lock").GetProperty("days_left").GetInt32());

        using var update = await client.PutJsonAsync($"{Root}/hives/{id}", new { supers_count = 1 });
        using var inspect = await client.PostJsonAsync($"{Root}/hives/{id}/inspections", new { supers_added = 1 });
        using var create = await client.PostJsonAsync($"{Root}/hives", new { apiary_id = apiaryId, code = "H2", hive_type = "langstroth", supers_count = 1 });
        using var harmless = await client.PostJsonAsync($"{Root}/hives/{id}/inspections", new { queen_seen = true });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, update.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inspect.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, create.StatusCode);
        Assert.Equal(HttpStatusCode.Created, harmless.StatusCode);
    }

    private static List<string?> Alerts(JsonElement row) => [.. row.GetProperty("alerts").EnumerateArray().Select(a => a.GetString())];

    private static async Task<string> CreateApiaryAsync(HttpClient client, string code)
    {
        using var response = await client.PostJsonAsync($"{Root}/apiaries", new { code, name = code, country = "IT" });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
    }

    private static async Task<JsonElement> CreateHiveAsync(HttpClient client, object body)
    {
        using var response = await client.PostJsonAsync($"{Root}/hives", body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
    }

    private static async Task<JsonElement> HiveAsync(HttpClient client, string id)
    {
        using var response = await client.GetAtAsync($"{Root}/hives/{id}");
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
    }
}
