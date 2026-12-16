// <copyright file="LiquidityScenariosTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The what-if scenarios of the liquidity planning.</summary>
/// <param name="factory">The API host.</param>
public sealed class LiquidityScenariosTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/liquidity-planning/scenarios";

    [Fact]
    public async Task Presets_AreTheBuiltInOnes()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpPresets");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var presets = await reader.GetAtAsync(Root + "/presets");
        using var memberReads = await member.GetAtAsync(Root + "/presets");

        Assert.Equal(HttpStatusCode.OK, presets.StatusCode);
        var rows = (await presets.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["collection_delay_20", "raw_material_spike", "capex_acceleration"], rows.Select(r => Text(r, "code")));
        Assert.Equal("lpApi.preset.collection_delay_20.name", Text(rows[0], "name_key"));
        Assert.Equal("lpApi.preset.raw_material_spike.description", Text(rows[1], "description_key"));
        var delay = rows[0].GetProperty("levers");
        Assert.Equal((30, 20, "0.00"), (delay.GetProperty("collection_delay_days").GetInt32(), delay.GetProperty("collection_delay_share_percent").GetInt32(), Text(delay, "inflow_change_percent")));
        Assert.Equal(JsonValueKind.Null, delay.GetProperty("additional_financing_date").ValueKind);
        Assert.Equal("15.00", Text(rows[1].GetProperty("levers"), "raw_material_increase_percent"));
        Assert.Equal(90, rows[2].GetProperty("levers").GetProperty("capex_acceleration_days").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
    }

    [Fact]
    public async Task Scenario_IsSavedListedChangedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpScenarios");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await reader.GetAtAsync(Root);
        using var stress = await client.PostAsJsonAsync(Root, new
        {
            name = "Stress",
            description = "Slow payers",
            levers = new { collection_delay_days = 30, collection_delay_share_percent = 20, inflow_change_percent = -10.5, outflow_change_percent = 5, raw_material_increase_percent = 15, capex_acceleration_days = 90, capex_change_percent = 10, additional_financing_amount = 25000, additional_financing_date = "2027-03-01" },
        });
        using var growth = await client.PostAsJsonAsync(Root, new { name = "Growth", levers = new { inflow_change_percent = 20 } });
        var scenario = (await stress.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{scenario.Id()}";
        using var changed = await client.PutAsJsonAsync(path, new { name = "Stress 2", levers = new { collection_delay_days = 45 } });
        using var listed = await reader.GetAtAsync(Root);
        using var deleted = await client.DeleteAtAsync(path);
        using var afterDelete = await reader.GetAtAsync(Root);
        using var deletedAgain = await client.DeleteAtAsync(path);
        using var changeMissing = await client.PutAsJsonAsync(path, new { name = "Gone", levers = new { collection_delay_days = 1 } });

        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, stress.StatusCode);
        Assert.Equal(("Stress", "Slow payers"), (Text(scenario, "name"), Text(scenario, "description")));
        var levers = scenario.GetProperty("levers");
        Assert.Equal((30, 20, "-10.50", "5.00", "15.00", 90, "10.00", "25000.00", "2027-03-01"), (levers.GetProperty("collection_delay_days").GetInt32(), levers.GetProperty("collection_delay_share_percent").GetInt32(), Text(levers, "inflow_change_percent"), Text(levers, "outflow_change_percent"), Text(levers, "raw_material_increase_percent"), levers.GetProperty("capex_acceleration_days").GetInt32(), Text(levers, "capex_change_percent"), Text(levers, "additional_financing_amount"), Text(levers, "additional_financing_date")));
        Assert.Equal(HttpStatusCode.Created, growth.StatusCode);
        var neutral = (await growth.ReadJsonAsync()).GetProperty("data").GetProperty("levers");
        Assert.Equal((0, 100, "20.00", "0.00", JsonValueKind.Null), (neutral.GetProperty("collection_delay_days").GetInt32(), neutral.GetProperty("collection_delay_share_percent").GetInt32(), Text(neutral, "inflow_change_percent"), Text(neutral, "additional_financing_amount"), neutral.GetProperty("additional_financing_date").ValueKind));
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["Growth", "Stress 2"], rows.Select(r => Text(r, "name")));
        Assert.Equal(45, rows[1].GetProperty("levers").GetProperty("collection_delay_days").GetInt32());
        Assert.Equal(JsonValueKind.Null, rows[1].GetProperty("description").ValueKind);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Single((await afterDelete.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, changeMissing.StatusCode);
    }

    [Fact]
    public async Task Scenario_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpScenarioRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var noLevers = await client.PostAsJsonAsync(Root, new { name = "Stress", levers = new { } });
        using var invalid = await client.PostAsJsonAsync(Root, new
        {
            name = new string('n', 121),
            description = new string('d', 2001),
            levers = new { collection_delay_days = 181, collection_delay_share_percent = 101, inflow_change_percent = 101, outflow_change_percent = 301, raw_material_increase_percent = -1, capex_acceleration_days = 366, capex_change_percent = -101, additional_financing_amount = -1 },
        });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { name = 5, levers = new { collection_delay_days = "soon", inflow_change_percent = "lots", additional_financing_date = "tomorrow", capex_acceleration_days = 5 } });
        using var notAnObject = await client.PostAsJsonAsync(Root, new { name = "Stress", levers = "none" });
        using var readerWrites = await reader.PostAsJsonAsync(Root, new { name = "Stress", levers = new { collection_delay_days = 1 } });
        using var memberReads = await member.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("name", "levers");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLevers.StatusCode);
        (await noLevers.ReadJsonAsync()).AssertErrors("levers");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "description", "levers.collection_delay_days", "levers.collection_delay_share_percent", "levers.inflow_change_percent", "levers.outflow_change_percent", "levers.raw_material_increase_percent", "levers.capex_acceleration_days", "levers.capex_change_percent", "levers.additional_financing_amount");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("name", "levers.collection_delay_days", "levers.inflow_change_percent", "levers.additional_financing_date");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnObject.StatusCode);
        (await notAnObject.ReadJsonAsync()).AssertErrors("levers");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
