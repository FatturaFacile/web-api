// <copyright file="AnalyticalDriversTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The allocation drivers of the analytical accounting and their values per center and month.</summary>
/// <param name="factory">The API host.</param>
public sealed class AnalyticalDriversTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytical/drivers";
    private const string Centers = "/api/v1/analytical/centers";

    [Fact]
    public async Task Drivers_StartWithTheSystemDriversAndAreCreatedChangedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnDrivers");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var first = await reader.GetAtAsync(Root);
        using var second = await reader.GetAtAsync(Root);
        var system = (await first.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["AREA_SQM", "FIXED_PERCENTAGE", "HEADCOUNT_FTE", "MACHINE_HOURS", "REVENUE_VOLUME"], system.Select(d => Text(d, "code")));
        Assert.All(system, d => Assert.True(d.GetProperty("is_system").GetBoolean()));
        Assert.Equal(("m2", "AREA_SQM"), (Text(system[0], "unit"), Text(system[0], "driver_type")));
        Assert.Equal(5, (await second.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var created = await client.PostAsJsonAsync(Root, new { code = "KWH", name = "Energy", driver_type = "CUSTOM", unit = "kWh" });
        using var inactive = await client.PostAsJsonAsync(Root, new { code = "OFF", name = "Off", driver_type = "CUSTOM", is_active = false });
        using var duplicate = await client.PostAsJsonAsync(Root, new { code = "KWH", name = "Again", driver_type = "CUSTOM" });
        var custom = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{custom.Id()}";
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("KWH", "Energy", "CUSTOM", "kWh", false, true), (Text(custom, "code"), Text(custom, "name"), Text(custom, "driver_type"), Text(custom, "unit"), custom.GetProperty("is_system").GetBoolean(), custom.GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.Created, inactive.StatusCode);
        Assert.False((await inactive.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");

        using var changed = await client.PutAsJsonAsync(path, new { code = "KWH", name = "Electric energy", driver_type = "MACHINE_HOURS", unit = (string?)null, is_active = false });
        using var clash = await client.PutAsJsonAsync(path, new { code = "OFF", name = "Clash", driver_type = "CUSTOM" });
        using var systemChange = await client.PutAsJsonAsync($"{Root}/{system[0].Id()}", new { code = "HACKED", name = "Area", driver_type = "CUSTOM", unit = "sqm" });
        using var missingChange = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { code = "NONE", name = "None", driver_type = "CUSTOM" });
        var after = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(("Electric energy", "MACHINE_HOURS", JsonValueKind.Null, false), (Text(after, "name"), Text(after, "driver_type"), after.GetProperty("unit").ValueKind, after.GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        (await clash.ReadJsonAsync()).AssertErrors("code");
        var kept = (await systemChange.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, systemChange.StatusCode);
        Assert.Equal(("AREA_SQM", "AREA_SQM", "sqm"), (Text(kept, "code"), Text(kept, "driver_type"), Text(kept, "unit")));
        Assert.Equal(HttpStatusCode.NotFound, missingChange.StatusCode);

        using var deleted = await client.DeleteAtAsync(path);
        using var deletedAgain = await client.DeleteAtAsync(path);
        using var systemDelete = await client.DeleteAtAsync($"{Root}/{system[1].Id()}");
        using var listed = await reader.GetAtAsync(Root);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, systemDelete.StatusCode);
        Assert.Equal("analytical_driver_system_delete", (await systemDelete.ReadJsonAsync()).RuleCode());
        Assert.Equal(6, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Values_AreSavedPerPeriodAndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnDriverValues");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var one = await Center(client, "ONE");
        var two = await Center(client, "TWO");
        var three = await Center(client, "THREE");
        using var driver = await client.PostAsJsonAsync(Root, new { code = "SQM2", name = "Area", driver_type = "AREA_SQM" });
        var path = $"{Root}/{(await driver.ReadJsonAsync()).GetProperty("data").Id()}/values";

        using var saved = await client.PutAsJsonAsync(path, new { period_key = "2027-03", values = new object[] { new { analytical_center_id = one, value = 120.5 }, new { analytical_center_id = two, value = 80 } } });
        using var again = await client.PutAsJsonAsync(path, new { period_key = "2027-03", values = new object[] { new { analytical_center_id = one, value = 130.123456 }, new { analytical_center_id = three, value = 0 }, new { analytical_center_id = three, value = 7 } } });
        using var april = await client.PutAsJsonAsync(path, new { period_key = "2027-04", values = new object[] { new { analytical_center_id = one, value = 1 } } });
        using var all = await reader.GetAtAsync(path);
        using var march = await reader.GetAtAsync(path + "?period_key=2027-03");
        using var none = await reader.GetAtAsync(path + "?period_key=2030-01");
        using var missingList = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}/values");
        using var missingSave = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}/values", new { period_key = "2027-03", values = new object[] { new { analytical_center_id = one, value = 1 } } });

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal([120.5m, 80m], (await saved.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(v => v.GetProperty("value").GetDecimal()));
        var rewritten = (await again.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal([130.1235m, 7m, 7m], rewritten.Select(v => v.GetProperty("value").GetDecimal()));
        Assert.Equal(rewritten[1].Id(), rewritten[2].Id());
        Assert.Equal(HttpStatusCode.OK, april.StatusCode);
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(4, rows.Count);
        Assert.Equal("2027-04", Text(rows[3], "period_key"));
        Assert.Equal(3, (await march.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missingList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingSave.StatusCode);
    }

    [Fact]
    public async Task Drivers_AreRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnDriverForm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var center = await Center(client, "FORM");
        using var driver = await client.PostAsJsonAsync(Root, new { code = "FORM1", name = "Form", driver_type = "CUSTOM" });
        var path = $"{Root}/{(await driver.ReadJsonAsync()).GetProperty("data").Id()}/values";

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, new { code = new string('c', 41), name = new string('n', 161), driver_type = "OTHER", unit = new string('u', 25) });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { code = 5, name = 7, driver_type = 1, is_active = "perhaps" });
        using var noValues = await client.PutAsJsonAsync(path, new { });
        using var emptyValues = await client.PutAsJsonAsync(path, new { period_key = "2027-13", values = Array.Empty<object>() });
        using var badRows = await client.PutAsJsonAsync(path, new { period_key = "March", values = new object[] { new { value = -1 }, new { analytical_center_id = Guid.NewGuid(), value = 100_000_000_000_000 }, new { analytical_center_id = center } } });
        using var wrongRowTypes = await client.PutAsJsonAsync(path, new { period_key = 5, values = new object[] { new { analytical_center_id = "nope", value = "many" } } });
        using var notArray = await client.PutAsJsonAsync(path, new { period_key = "2027-03", values = new { value = 1 } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "driver_type");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "driver_type", "unit");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("code", "name", "driver_type", "is_active");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noValues.StatusCode);
        (await noValues.ReadJsonAsync()).AssertErrors("period_key", "values");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyValues.StatusCode);
        (await emptyValues.ReadJsonAsync()).AssertErrors("period_key", "values");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRows.StatusCode);
        (await badRows.ReadJsonAsync()).AssertErrors("period_key", "values.0.analytical_center_id", "values.0.value", "values.1.value", "values.1.analytical_center_id", "values.2.value");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongRowTypes.StatusCode);
        (await wrongRowTypes.ReadJsonAsync()).AssertErrors("period_key", "values.0.analytical_center_id", "values.0.value");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notArray.StatusCode);
        (await notArray.ReadJsonAsync()).AssertErrors("values");
    }

    [Fact]
    public async Task Drivers_AreProtectedByModuleAccessAndTenant()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnDriverAcl");
        var other = await factory.SeedPurchasesWorldAsync("AnDriverAclOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var center = await Center(client, "ACL");
        using var driver = await client.PostAsJsonAsync(Root, new { code = "ACLD", name = "Acl", driver_type = "CUSTOM" });
        var id = (await driver.ReadJsonAsync()).GetProperty("data").Id();

        using var readerCreates = await reader.PostAsJsonAsync(Root, new { code = "X", name = "X", driver_type = "CUSTOM" });
        using var readerChanges = await reader.PutAsJsonAsync($"{Root}/{id}", new { code = "ACLD", name = "Y", driver_type = "CUSTOM" });
        using var readerDeletes = await reader.DeleteAtAsync($"{Root}/{id}");
        using var readerSaves = await reader.PutAsJsonAsync($"{Root}/{id}/values", new { period_key = "2027-03", values = new object[] { new { analytical_center_id = center, value = 1 } } });
        using var memberReads = await member.GetAtAsync(Root);
        using var strangerValues = await stranger.GetAtAsync($"{Root}/{id}/values");
        using var strangerChanges = await stranger.PutAsJsonAsync($"{Root}/{id}", new { code = "ACLD", name = "Y", driver_type = "CUSTOM" });
        using var strangerDeletes = await stranger.DeleteAtAsync($"{Root}/{id}");
        using var strangerSaves = await stranger.PutAsJsonAsync($"{Root}/{id}/values", new { period_key = "2027-03", values = new object[] { new { analytical_center_id = center, value = 1 } } });
        using var sameCode = await stranger.PostAsJsonAsync(Root, new { code = "ACLD", name = "Mine", driver_type = "CUSTOM" });

        Assert.Equal(HttpStatusCode.Forbidden, readerCreates.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerChanges.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDeletes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSaves.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerValues.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerChanges.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerDeletes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strangerSaves.StatusCode);
        Assert.Equal(HttpStatusCode.Created, sameCode.StatusCode);
    }

    private static async Task<string> Center(HttpClient client, string code)
    {
        using var response = await client.PostAsJsonAsync(Centers, AnalyticalCentersTests.Body(code));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
