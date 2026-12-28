// <copyright file="BeekeepingHoneyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the honey room, the traceability, the dashboard and the map.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BeekeepingHoneyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/beekeeping";

    /// <summary>A withdrawal period blocks the harvest and the extraction; input is validated and tenants are isolated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Intake_WithdrawalValidationAndIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeIntakeA");
        var other = await factory.SeedInvoicingWorldAsync("BeeIntakeB");
        var reader = await AddUserAsync(world.Tenant, TenantRoles.AccountantReadonly);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var readerClient = await factory.CreateBearerClientAsync(reader);
        using var anonymous = factory.CreateClient();
        var apiaryId = await CreateApiaryAsync(client, "AP1");
        _ = await CreateHiveAsync(client, apiaryId, "H1");

        using var future = await client.PostJsonAsync($"{Root}/intakes", Intake(apiaryId, Day(1)));
        using var heavier = await client.PostJsonAsync($"{Root}/intakes", new { apiary_id = apiaryId, harvested_on = Day(0), botanical_origin = "acacia", supers_count = 1, gross_weight_kg = 5, net_weight_kg = 6 });
        using var empty = await client.PostJsonAsync($"{Root}/intakes", new { });
        using var foreign = await otherClient.PostJsonAsync($"{Root}/intakes", Intake(apiaryId, Day(0)));
        using var readOnly = await readerClient.PostJsonAsync($"{Root}/intakes", Intake(apiaryId, Day(0)));
        using var unauthenticated = await anonymous.GetAsync(new Uri($"{Root}/intakes", UriKind.Relative));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, heavier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);

        var earlier = await CreateIntakeAsync(client, apiaryId, Day(-10));
        using var treated = await client.PostJsonAsync($"{Root}/varroa/treatments", new { apiary_id = apiaryId, treatment_date = Day(-5), product = "amitraz" });
        Assert.Equal(HttpStatusCode.Created, treated.StatusCode);

        using var blocked = await client.PostJsonAsync($"{Root}/intakes", Intake(apiaryId, Day(0)));
        using var blockedBatch = await client.PostJsonAsync($"{Root}/batches", new { intake_ids = new[] { earlier }, extracted_on = Day(0) });
        using var before = await client.PostJsonAsync($"{Root}/intakes", Intake(apiaryId, Day(-6)));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Contains("harvest_blocked_by_withdrawal", await blocked.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blockedBatch.StatusCode);
        Assert.Equal(HttpStatusCode.Created, before.StatusCode);
        Assert.Equal(2, (await DataAsync(client, $"{Root}/intakes?pending=1")).GetArrayLength());
        Assert.Equal(0, (await DataAsync(otherClient, $"{Root}/intakes")).GetArrayLength());
    }

    /// <summary>Supers are extracted into a lot, analysed, jarred with stock deduction and traced both ways.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Batch_AnalysisJarringAndTraceability()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeBatchA");
        var other = await factory.SeedInvoicingWorldAsync("BeeBatchB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var jar = await factory.AddProductAsync(world.Tenant, "JAR-500", "Jar");
        var cap = await factory.AddProductAsync(world.Tenant, "CAP-500", "Cap");
        var warehouse = await factory.AddStockAsync(world.Tenant, jar, 30m);
        var apiaryId = await CreateApiaryAsync(client, "AP1");
        _ = await CreateHiveAsync(client, apiaryId, "H1");
        _ = await CreateHiveAsync(client, apiaryId, "H2");
        var acacia = await CreateIntakeAsync(client, apiaryId, Day(-2));
        var chestnut = await CreateIntakeAsync(client, apiaryId, Day(-1), "chestnut");

        using var mixed = await client.PostJsonAsync($"{Root}/batches", new { intake_ids = new[] { acacia, chestnut }, extracted_on = Day(0) });
        using var unknown = await client.PostJsonAsync($"{Root}/batches", new { intake_ids = new[] { Guid.NewGuid() }, extracted_on = Day(0) });
        using var foreignBatch = await otherClient.PostJsonAsync($"{Root}/batches", new { intake_ids = new[] { acacia }, extracted_on = Day(0) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mixed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignBatch.StatusCode);

        using var created = await client.PostJsonAsync($"{Root}/batches", new { intake_ids = new[] { acacia, chestnut }, extracted_on = Day(0), botanical_origin = "wildflower" });
        var batch = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        var id = batch.Id();
        var lot = batch.GetProperty("lot_code").GetString();
        Assert.EndsWith("-WIL-001", lot, StringComparison.Ordinal);
        Assert.Equal(20m, batch.GetProperty("extracted_kg").GetDecimal());
        Assert.Equal(2, batch.GetProperty("hives_harvested").GetInt32());
        Assert.Equal(10m, batch.GetProperty("yield_per_hive_kg").GetDecimal());
        Assert.Equal(2, batch.GetProperty("intakes").GetArrayLength());
        using var again = await client.PostJsonAsync($"{Root}/batches", new { intake_ids = new[] { acacia }, extracted_on = Day(0) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);

        using var wet = await client.PutJsonAsync($"{Root}/batches/{id}/analysis", new { moisture_pct = 22, tank_code = "T1" });
        using var refused = await client.PostJsonAsync($"{Root}/batches/{id}/jarring", new { jarred_on = Day(0), jar_format_g = 500, jars_count = 1 });
        using var outOfRange = await client.PutJsonAsync($"{Root}/batches/{id}/analysis", new { moisture_pct = 90 });
        Assert.False((await wet.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("is_marketable").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outOfRange.StatusCode);
        using var dry = await client.PutJsonAsync($"{Root}/batches/{id}/analysis", new { moisture_pct = 17.5, hmf_mg_kg = 31 });
        var analysed = (await dry.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("T1", analysed.GetProperty("tank_code").GetString());
        Assert.Equal("hmf_warning", Assert.Single(analysed.GetProperty("quality_warnings").EnumerateArray()).GetString());

        using var exhausted = await client.PostJsonAsync($"{Root}/batches/{id}/jarring", new { jarred_on = Day(0), jar_format_g = 1000, jars_count = 21 });
        using var noJar = await client.PostJsonAsync($"{Root}/batches/{id}/jarring", new { jarred_on = Day(0), jar_format_g = 500, jars_count = 1, warehouse_id = warehouse });
        using var noCaps = await client.PostJsonAsync($"{Root}/batches/{id}/jarring", new { jarred_on = Day(0), jar_format_g = 500, jars_count = 10, warehouse_id = warehouse, jar_product_id = jar, cap_product_id = cap });
        using var badFormat = await client.PostJsonAsync($"{Root}/batches/{id}/jarring", new { jarred_on = Day(0), jar_format_g = 300, jars_count = 1 });
        using var missing = await client.PostJsonAsync($"{Root}/batches/{Guid.NewGuid()}/jarring", new { jarred_on = Day(0), jar_format_g = 500, jars_count = 1 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exhausted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noJar.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCaps.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var jarred = await client.PostJsonAsync($"{Root}/batches/{id}/jarring", new { jarred_on = Day(0), jar_format_g = 500, jars_count = 10, warehouse_id = warehouse, jar_product_id = jar });
        var run = (await jarred.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        var jarLot = run.GetProperty("jar_lot_code").GetString();
        Assert.Equal(lot + "-500-01", jarLot);
        Assert.Equal(5m, run.GetProperty("net_kg").GetDecimal());
        Assert.Equal("IT", run.GetProperty("origin_country").GetString());
        Assert.Single(run.GetProperty("stock_movements").EnumerateArray());

        Assert.Equal(5m, (await DataAsync(client, $"{Root}/batches/{id}")).GetProperty("jarred_kg").GetDecimal());
        Assert.False(Assert.Single((await DataAsync(client, $"{Root}/batches")).EnumerateArray()).TryGetProperty("intakes", out _));

        var back = await DataAsync(client, $"{Root}/traceability/backward/{jarLot}");
        Assert.Equal(lot, back.GetProperty("batch").GetProperty("lot_code").GetString());
        Assert.Equal(2, back.GetProperty("batch").GetProperty("intakes").GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Root}/traceability/forward?id={apiaryId}")).GetProperty("batches").GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Root}/traceability/forward?type=batch&id={id}")).GetProperty("batches").GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Root}/traceability/forward?type=intake&id={acacia}")).GetProperty("batches").GetArrayLength());

        using var noReference = await client.GetAtAsync($"{Root}/traceability/forward?type=hive&id={id}");
        using var foreignBack = await otherClient.GetAtAsync($"{Root}/traceability/backward/{jarLot}");
        using var foreignForward = await otherClient.GetAtAsync($"{Root}/traceability/forward?id={apiaryId}");
        using var foreignShow = await otherClient.GetAtAsync($"{Root}/batches/{id}");
        using var foreignAnalysis = await otherClient.PutJsonAsync($"{Root}/batches/{id}/analysis", new { moisture_pct = 17 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReference.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignBack.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignForward.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignAnalysis.StatusCode);
        Assert.Equal(0, (await DataAsync(otherClient, $"{Root}/batches")).GetArrayLength());
    }

    /// <summary>The dashboard counts the colonies and the map reports the overlapping foraging circles.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dashboard_AndMap()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeMapA");
        var other = await factory.SeedInvoicingWorldAsync("BeeMapB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateClient();
        var first = await CreateApiaryAsync(client, "AP1", 46.0000m, 9.0000m);
        _ = await CreateApiaryAsync(client, "AP2", 46.0100m, 9.0000m);
        _ = await CreateApiaryAsync(client, "AP3", 47.0000m, 9.0000m);
        _ = await CreateHiveAsync(client, first, "H1");
        using var treated = await client.PostJsonAsync($"{Root}/varroa/treatments", new { apiary_id = first, treatment_date = Day(0), product = "amitraz" });
        Assert.Equal(HttpStatusCode.Created, treated.StatusCode);

        var dashboard = await DataAsync(client, $"{Root}/dashboard");
        Assert.Equal(3, dashboard.GetProperty("apiaries").GetInt32());
        Assert.Equal(1, dashboard.GetProperty("hives").GetInt32());
        Assert.Equal(1, dashboard.GetProperty("active_withdrawals").GetInt32());

        var map = await DataAsync(client, $"{Root}/map");
        var pin = map.GetProperty("apiaries")[0];
        Assert.Equal(1, pin.GetProperty("locked_hives").GetInt32());
        Assert.Equal(1, pin.GetProperty("overlap_count").GetInt32());
        Assert.Single(map.GetProperty("overlaps").EnumerateArray());
        Assert.Equal(0, (await DataAsync(otherClient, $"{Root}/map")).GetProperty("apiaries").GetArrayLength());
        Assert.Equal(0, (await DataAsync(otherClient, $"{Root}/dashboard")).GetProperty("hives").GetInt32());
        using var unauthenticated = await anonymous.GetAsync(new Uri($"{Root}/dashboard", UriKind.Relative));
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static string Day(int offset) => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static object Intake(string apiaryId, string day, string origin = "acacia") =>
        new { apiary_id = apiaryId, harvested_on = day, botanical_origin = origin, supers_count = 2, gross_weight_kg = 12, net_weight_kg = 10 };

    private static async Task<string> CreateIntakeAsync(HttpClient client, string apiaryId, string day, string origin = "acacia")
    {
        using var response = await client.PostJsonAsync($"{Root}/intakes", Intake(apiaryId, day, origin));
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
    }

    private static async Task<JsonElement> DataAsync(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
    }

    private static async Task<string> CreateApiaryAsync(HttpClient client, string code, decimal? latitude = null, decimal? longitude = null)
    {
        using var response = await client.PostJsonAsync($"{Root}/apiaries", new { code, name = code, country = "IT", latitude, longitude });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
    }

    private static async Task<string> CreateHiveAsync(HttpClient client, string apiaryId, string code)
    {
        using var response = await client.PostJsonAsync($"{Root}/hives", new { apiary_id = apiaryId, code, hive_type = "langstroth" });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
    }

    private Task<string> AddUserAsync(Guid tenantId, string role) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var user = await TestData.AddUserAsync(context, $"{role}-{Guid.NewGuid():N}@bee.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(context, tenantId, user.Id, role);
            return user.Email!;
        });
}
