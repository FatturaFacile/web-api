// <copyright file="AnalyticalSchedulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The step-down schedules of the analytical accounting: the CRUD, the rules of the form and the protection of the module.</summary>
/// <param name="factory">The API host.</param>
public sealed class AnalyticalSchedulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytical/schedules";
    private const string Centers = "/api/v1/analytical/centers";
    private const string Drivers = "/api/v1/analytical/drivers";

    [Fact]
    public async Task Schedule_IsCreatedShownListedChangedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnSched");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var aux = await Center(client, "AUX");
        var a = await Center(client, "A");
        var b = await Center(client, "B");
        var driver = await Driver(client, "AREA_SQM");

        using var created = await client.PostAsJsonAsync(Root, new
        {
            name = "Monthly",
            description = "Facility first",
            steps = new object[]
            {
                new { step_order = 1, source_center_id = aux, driver_type = "AREA_SQM", allocation_driver_id = driver, include_descendants = true, target_filter_json = new { categories = new[] { "STRUCTURAL" } } },
                new { step_order = 2, source_center_id = a, driver_type = "FIXED_PERCENTAGE", fixed_weights_json = new Dictionary<string, decimal> { [b] = 100m } },
            },
        });
        var schedule = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{schedule.Id()}";
        using var shown = await reader.GetAtAsync(path);
        using var listed = await reader.GetAtAsync(Root);
        using var values = await reader.GetAtAsync($"{Root}?grid_values=name");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("Monthly", true, 2), (schedule.GetProperty("name").GetString(), schedule.GetProperty("is_active").GetBoolean(), schedule.GetProperty("steps").GetArrayLength()));
        var first = schedule.GetProperty("steps")[0];
        Assert.Equal((1, aux, driver, true), (first.GetProperty("step_order").GetInt32(), first.GetProperty("source_center_id").GetString(), first.GetProperty("allocation_driver_id").GetString(), first.GetProperty("include_descendants").GetBoolean()));
        Assert.Equal("STRUCTURAL", first.GetProperty("target_filter_json").GetProperty("categories")[0].GetString());
        Assert.Equal(100m, schedule.GetProperty("steps")[1].GetProperty("fixed_weights_json").GetProperty(b).GetDecimal());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("steps").GetArrayLength());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);

        using var inUse = await client.DeleteAtAsync($"{Centers}/{aux}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inUse.StatusCode);
        Assert.Equal("analytical_center_in_use", (await inUse.ReadJsonAsync()).RuleCode());

        using var changed = await client.PutAsJsonAsync(path, new { name = "Monthly", is_active = false, steps = new object[] { new { step_order = 3, source_center_id = b, driver_type = "CUSTOM" } } });
        var after = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal((false, 1, 3), (after.GetProperty("is_active").GetBoolean(), after.GetProperty("steps").GetArrayLength(), after.GetProperty("steps")[0].GetProperty("step_order").GetInt32()));
        Assert.Equal("Facility first", after.GetProperty("description").GetString());

        using var deleted = await client.DeleteAtAsync(path);
        using var gone = await client.GetAtAsync(path);
        using var deletedTwice = await client.DeleteAtAsync(path);
        using var changeGone = await client.PutAsJsonAsync(path, new { name = "X", steps = new object[] { new { step_order = 1, source_center_id = a, driver_type = "CUSTOM" } } });
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedTwice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, changeGone.StatusCode);
    }

    [Fact]
    public async Task Schedule_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnSchedForm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var a = await Center(client, "A");
        var b = await Center(client, "B");
        var unknown = Guid.NewGuid();
        using var first = await client.PostAsJsonAsync(Root, new { name = "Taken", steps = new object[] { new { step_order = 1, source_center_id = a, driver_type = "CUSTOM" } } });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var noSteps = await client.PostAsJsonAsync(Root, new { name = "N", steps = Array.Empty<object>() });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { name = 5, steps = new object[] { new { step_order = "x", source_center_id = "nope", driver_type = 3, include_descendants = "maybe", fixed_weights_json = 4 } } });
        using var notArray = await client.PostAsJsonAsync(Root, new { name = "N", steps = new { step_order = 1 } });
        using var invalid = await client.PostAsJsonAsync(Root, new
        {
            name = "Taken",
            description = new string('d', 2001),
            steps = new object[]
            {
                new { step_order = 0, source_center_id = unknown, driver_type = "OTHER", allocation_driver_id = unknown },
                new { step_order = 1, source_center_id = a, driver_type = "CUSTOM" },
                new { step_order = 1, source_center_id = a, driver_type = "CUSTOM" },
            },
        });
        using var weights = await client.PostAsJsonAsync(Root, new
        {
            name = "Weights",
            steps = new object[]
            {
                new { step_order = 1, source_center_id = a, driver_type = "FIXED_PERCENTAGE", fixed_weights_json = new Dictionary<string, object> { [a] = 60, [b] = 30, ["not-a-center"] = 10 } },
                new { step_order = 2, source_center_id = b, driver_type = "CUSTOM", fixed_weights_json = new Dictionary<string, object> { [a] = 0, [b] = 101, ["x"] = "text" } },
                new { step_order = 3, source_center_id = Guid.NewGuid(), driver_type = "FIXED_PERCENTAGE", fixed_weights_json = Array.Empty<int>() },
            },
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("name", "steps");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSteps.StatusCode);
        (await noSteps.ReadJsonAsync()).AssertErrors("steps");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("name", "steps.0.step_order", "steps.0.source_center_id", "steps.0.driver_type", "steps.0.include_descendants", "steps.0.fixed_weights_json");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notArray.StatusCode);
        (await notArray.ReadJsonAsync()).AssertErrors("steps");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "description", "steps.0.step_order", "steps.0.source_center_id", "steps.0.driver_type", "steps.0.allocation_driver_id", "steps.2.step_order", "steps.2.source_center_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, weights.StatusCode);
        (await weights.ReadJsonAsync()).AssertErrors("steps.0.fixed_weights_json", $"steps.1.fixed_weights_json.{a}", $"steps.1.fixed_weights_json.{b}", "steps.1.fixed_weights_json.x", "steps.2.source_center_id", "steps.2.fixed_weights_json");
    }

    [Fact]
    public async Task Schedules_AreProtectedByModuleAccessAndTenant()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnSchedAcl");
        var other = await factory.SeedPurchasesWorldAsync("AnSchedAclOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var a = await Center(client, "A");
        using var created = await client.PostAsJsonAsync(Root, new { name = "Acl", steps = new object[] { new { step_order = 1, source_center_id = a, driver_type = "CUSTOM" } } });
        var path = $"{Root}/{(await created.ReadJsonAsync()).GetProperty("data").Id()}";
        var body = new { name = "Acl2", steps = new object[] { new { step_order = 1, source_center_id = a, driver_type = "CUSTOM" } } };

        using var readerPosts = await reader.PostAsJsonAsync(Root, body);
        using var readerPuts = await reader.PutAsJsonAsync(path, body);
        using var readerDeletes = await reader.DeleteAtAsync(path);
        using var memberReads = await member.GetAtAsync(Root);
        using var strangerList = await stranger.GetAtAsync(Root);
        using var strangerShow = await stranger.GetAtAsync(path);
        using var foreignCenter = await stranger.PostAsJsonAsync(Root, body);

        Assert.Equal(HttpStatusCode.Forbidden, readerPosts.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPuts.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDeletes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
        Assert.Empty((await strangerList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, strangerShow.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignCenter.StatusCode);
        (await foreignCenter.ReadJsonAsync()).AssertErrors("steps.0.source_center_id");
    }

    private static async Task<string> Center(HttpClient client, string code)
    {
        using var response = await client.PostAsJsonAsync(Centers, AnalyticalCentersTests.Body(code));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string> Driver(HttpClient client, string code)
    {
        using var response = await client.GetAtAsync(Drivers);
        return (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().First(d => string.Equals(d.GetProperty("code").GetString(), code, StringComparison.Ordinal)).Id();
    }
}
