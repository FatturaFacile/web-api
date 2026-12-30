// <copyright file="BeekeepingRegisterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the veterinary register, the movements and the agricultural tax.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BeekeepingRegisterTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/beekeeping";

    /// <summary>A registered treatment locks the treated hives and appears in the register.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Varroa_RegisterLocksAndCounts()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeVarroaA");
        var other = await factory.SeedInvoicingWorldAsync("BeeVarroaB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var apiaryId = await CreateApiaryAsync(client, "AP1");
        var elsewhere = await CreateApiaryAsync(client, "AP2");
        var first = await CreateHiveAsync(client, apiaryId, "H1");
        var second = await CreateHiveAsync(client, apiaryId, "H2");
        var outside = await CreateHiveAsync(client, elsewhere, "H9");
        var today = Day(0);

        using var noHives = await client.PostJsonAsync($"{Root}/varroa/treatments", new { apiary_id = apiaryId, treatment_date = today, product = "amitraz", whole_apiary = false });
        using var outsideHive = await client.PostJsonAsync($"{Root}/varroa/treatments", new { apiary_id = apiaryId, treatment_date = today, product = "amitraz", whole_apiary = false, hive_ids = new[] { outside } });
        using var unknownHive = await client.PostJsonAsync($"{Root}/varroa/treatments", new { apiary_id = apiaryId, treatment_date = today, product = "amitraz", whole_apiary = false, hive_ids = new[] { Guid.NewGuid() } });
        using var invalid = await client.PostJsonAsync($"{Root}/varroa/treatments", new { product = "sugar" });
        using var foreign = await otherClient.PostJsonAsync($"{Root}/varroa/treatments", new { apiary_id = apiaryId, treatment_date = today, product = "amitraz" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noHives.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outsideHive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownHive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);

        using var registered = await client.PostJsonAsync($"{Root}/varroa/treatments", new { apiary_id = apiaryId, treatment_date = today, product = "amitraz", whole_apiary = false, hive_ids = new[] { first } });
        var treatment = (await registered.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal(30, treatment.GetProperty("withdrawal_days").GetInt32());
        Assert.Equal(Day(30), treatment.GetProperty("withdrawal_end_date").GetString());
        Assert.Equal("amitraz", treatment.GetProperty("active_substance").GetString());
        Assert.True(treatment.GetProperty("withdrawal_active").GetBoolean());

        var locks = await DataAsync(client, $"{Root}/apiaries/{apiaryId}/locks");
        Assert.Equal("H1", Assert.Single(locks.EnumerateArray()).GetProperty("hive_code").GetString());
        using var blocked = await client.PostJsonAsync($"{Root}/hives/{first}/inspections", new { supers_added = 1 });
        using var free = await client.PostJsonAsync($"{Root}/hives/{second}/inspections", new { supers_added = 1 });
        using var foreignLocks = await otherClient.GetAtAsync($"{Root}/apiaries/{apiaryId}/locks");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.Created, free.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignLocks.StatusCode);

        var year = DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture);
        var lastYear = (DateTime.UtcNow.Year - 1).ToString(CultureInfo.InvariantCulture);
        Assert.Equal(1, (await DataAsync(client, $"{Root}/varroa/treatments?apiary_id={apiaryId}&year={year}")).GetArrayLength());
        Assert.Equal(0, (await DataAsync(client, $"{Root}/varroa/treatments?year={lastYear}")).GetArrayLength());
        Assert.Equal(0, (await DataAsync(otherClient, $"{Root}/varroa/treatments")).GetArrayLength());
    }

    /// <summary>Mite drop counts are recorded per hive, rejected in the future and isolated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Varroa_CountsPerHive()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeCountA");
        var other = await factory.SeedInvoicingWorldAsync("BeeCountB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var hive = await CreateHiveAsync(client, await CreateApiaryAsync(client, "AP1"), "H1");

        using var counted = await client.PostJsonAsync($"{Root}/varroa/counts", new { hive_id = hive, counted_on = Day(0), count_type = "natural", mites_per_day = 7.5 });
        using var future = await client.PostJsonAsync($"{Root}/varroa/counts", new { hive_id = hive, counted_on = Day(1), count_type = "natural", mites_per_day = 1 });
        using var unknownTreatment = await client.PostJsonAsync($"{Root}/varroa/counts", new { hive_id = hive, treatment_id = Guid.NewGuid(), counted_on = Day(0), count_type = "natural", mites_per_day = 1 });
        using var foreign = await otherClient.PostJsonAsync($"{Root}/varroa/counts", new { hive_id = hive, counted_on = Day(0), count_type = "natural", mites_per_day = 1 });
        Assert.Equal(HttpStatusCode.Created, counted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownTreatment.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(7.5m, Assert.Single((await DataAsync(client, $"{Root}/varroa/counts?hive_id={hive}")).EnumerateArray()).GetProperty("mites_per_day").GetDecimal());
        Assert.Equal(0, (await DataAsync(otherClient, $"{Root}/varroa/counts")).GetArrayLength());
    }

    /// <summary>Movements are numbered, validated, moved through their statuses and isolated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Movements_PlanTransitionAndIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeMoveA");
        var other = await factory.SeedInvoicingWorldAsync("BeeMoveB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var origin = await CreateApiaryAsync(client, "AP1");
        var pasture = await CreateApiaryAsync(client, "AP2");
        _ = await CreateHiveAsync(client, origin, "H1");

        using var planned = await client.PostJsonAsync($"{Root}/movements", new { kind = "nomadism", origin_apiary_id = origin, destination_apiary_id = pasture, target_flora = "acacia", quantity = 1, vehicle_plate = "ab123cd", departure_date = "2026-04-20" });
        var movement = (await planned.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal("MOV-2026-0001", movement.GetProperty("document_number").GetString());
        Assert.Equal("AB123CD", movement.GetProperty("vehicle_plate").GetString());
        Assert.Equal("planned", movement.GetProperty("status").GetString());

        object[] refused =
        [
            new { kind = "nomadism", origin_apiary_id = origin, target_flora = "acacia", quantity = 1, departure_date = "2026-04-20" },
            new { kind = "nomadism", origin_apiary_id = origin, destination_label = "Valley", quantity = 1, departure_date = "2026-04-20" },
            new { kind = "sale", origin_apiary_id = origin, quantity = 1, departure_date = "2026-04-20" },
            new { kind = "nomadism", origin_apiary_id = origin, destination_apiary_id = origin, target_flora = "acacia", quantity = 1, departure_date = "2026-04-20" },
            new { kind = "sale", origin_apiary_id = origin, counterpart = "Verdi", quantity = 9, departure_date = "2026-04-20" },
            new { kind = "sale", origin_apiary_id = Guid.NewGuid(), counterpart = "Verdi", quantity = 1, departure_date = "2026-04-20" },
            new { kind = "gift", quantity = 0 },
        ];
        foreach (var body in refused)
        {
            using var response = await client.PostJsonAsync($"{Root}/movements", body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var id = movement.Id();
        using var jump = await client.PostJsonAsync($"{Root}/movements/{id}/status", new { status = "completed" });
        using var transit = await client.PostJsonAsync($"{Root}/movements/{id}/status", new { status = "in_transit" });
        using var done = await client.PostJsonAsync($"{Root}/movements/{id}/status", new { status = "completed" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, jump.StatusCode);
        Assert.Equal(HttpStatusCode.OK, transit.StatusCode);
        Assert.Equal(Day(0), (await done.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("arrival_date").GetString());

        Assert.Equal(1, (await DataAsync(client, $"{Root}/movements")).GetArrayLength());
        Assert.Equal("completed", (await DataAsync(client, $"{Root}/movements/{id}")).GetProperty("status").GetString());
        Assert.Equal(0, (await DataAsync(otherClient, $"{Root}/movements")).GetArrayLength());
        using var foreignShow = await otherClient.GetAtAsync($"{Root}/movements/{id}");
        using var foreignStatus = await otherClient.PostJsonAsync($"{Root}/movements/{id}/status", new { status = "cancelled" });
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignStatus.StatusCode);
    }

    /// <summary>The tax profile is saved by accountants only; members and read-only accountants can still quote.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tax_ProfileQuoteAndRoles()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeTaxA");
        var other = await factory.SeedInvoicingWorldAsync("BeeTaxB");
        var member = await AddUserAsync(world.Tenant, TenantRoles.Member);
        var reader = await AddUserAsync(world.Tenant, TenantRoles.AccountantReadonly);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var memberClient = await factory.CreateBearerClientAsync(member);
        using var readerClient = await factory.CreateBearerClientAsync(reader);
        using var anonymous = factory.CreateClient();
        var quote = new { country = "IT", product_kind = "honey", net_amount = 1000 };

        Assert.Equal("special_agricultural", (await DataAsync(client, $"{Root}/tax/profile")).GetProperty("regime").GetString());
        Assert.Equal("standard", (await DataAsync(client, $"{Root}/tax/profile?country=CH")).GetProperty("regime").GetString());

        using var saved = await client.PutJsonAsync($"{Root}/tax/profile", new { country = "IT", regime = "ordinary", annual_turnover = 100 });
        using var resaved = await client.PutJsonAsync($"{Root}/tax/profile", new { country = "IT", regime = "special_agricultural", compensation_overrides = new { honey = 7.3 } });
        using var wrongRegime = await client.PutJsonAsync($"{Root}/tax/profile", new { country = "CH", regime = "exemption" });
        using var outOfRange = await client.PutJsonAsync($"{Root}/tax/profile", new { country = "IT", regime = "ordinary", compensation_overrides = new { honey = 40 } });
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resaved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongRegime.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outOfRange.StatusCode);

        using var quoted = await client.PostJsonAsync($"{Root}/tax/quote", quote);
        Assert.Equal(73m, (await quoted.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("vat").GetDecimal());
        Assert.Equal("special_agricultural", (await DataAsync(otherClient, $"{Root}/tax/profile")).GetProperty("regime").GetString());

        using var memberSave = await memberClient.PutJsonAsync($"{Root}/tax/profile", new { country = "IT", regime = "ordinary" });
        using var memberQuote = await memberClient.PostJsonAsync($"{Root}/tax/quote", quote);
        using var readerQuote = await readerClient.PostJsonAsync($"{Root}/tax/quote", quote);
        using var readerWrite = await readerClient.PostJsonAsync($"{Root}/movements", new { });
        using var unauthenticated = await anonymous.GetAsync(new Uri($"{Root}/tax/profile", UriKind.Relative));
        using var invalidQuote = await client.PostJsonAsync($"{Root}/tax/quote", new { country = "FR" });
        Assert.Equal(HttpStatusCode.Forbidden, memberSave.StatusCode);
        Assert.Equal(HttpStatusCode.OK, memberQuote.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerQuote.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidQuote.StatusCode);
    }

    private static string Day(int offset) => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<JsonElement> DataAsync(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
    }

    private static async Task<string> CreateApiaryAsync(HttpClient client, string code)
    {
        using var response = await client.PostJsonAsync($"{Root}/apiaries", new { code, name = code, country = "IT" });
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
