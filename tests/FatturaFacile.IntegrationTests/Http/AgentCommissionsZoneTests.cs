// <copyright file="AgentCommissionsZoneTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsZoneTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Zones = AgentCommissionsTestSupport.Root + "/zones";

    [Fact]
    public async Task AZoneIsCreatedChangedListedByCodeAndDeleted()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("ZoneFlow");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var created = await sales.PostAsJsonAsync(Zones, new { code = "CH-TI", name = "Ticino", country = "CH", regions = new[] { "TI", "GR" } });
        var zone = (await created.ReadJsonAsync()).GetProperty("data");
        var bare = await sales.CreateAsync(Zones, new { code = "ALL", name = "Everywhere" });
        var path = $"{Zones}/{zone.Id()}";
        using var renamed = await sales.PutAsJsonAsync(path, new { code = "CH-TI", name = "Ticino 2", is_active = false });
        using var moved = await sales.PutAsJsonAsync(path, new { code = "CH-GR", country = "IT", regions = new[] { "MI" } });
        using var cleared = await sales.PutAsJsonAsync(path, new { country = (string?)null, regions = (string[]?)null });
        var listed = await (await reader.GetAtAsync(Zones)).ReadJsonAsync();
        using var deleted = await sales.DeleteAtAsync(path);
        using var deletedAgain = await sales.DeleteAtAsync(path);
        using var missingUpdate = await sales.PutAsJsonAsync($"{Zones}/{Guid.CreateVersion7()}", new { name = "x" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(["TI", "GR"], zone.GetProperty("regions").EnumerateArray().Select(r => r.GetString()));
        Assert.True(zone.GetProperty("is_active").GetBoolean());
        Assert.Empty(bare.GetProperty("regions").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, bare.GetProperty("country").ValueKind);
        var renamedZone = (await renamed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Ticino 2", renamedZone.GetProperty("name").GetString());
        Assert.False(renamedZone.GetProperty("is_active").GetBoolean());
        var movedZone = (await moved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("CH-GR", movedZone.GetProperty("code").GetString());
        Assert.Equal("IT", movedZone.GetProperty("country").GetString());
        var clearedZone = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, clearedZone.GetProperty("country").ValueKind);
        Assert.Empty(clearedZone.GetProperty("regions").EnumerateArray());
        Assert.Equal(["ALL", "CH-GR"], listed.Strings("code"));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("agent_commissions_zone_not_found", await deletedAgain.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, missingUpdate.StatusCode);
    }

    [Fact]
    public async Task TheCodeOfAZoneIsUniqueInTheCompany()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("ZoneUnique");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await sales.CreateAsync(Zones, new { code = "A", name = "A" });
        var other = await sales.CreateAsync(Zones, new { code = "B", name = "B" });

        using var duplicate = await sales.PostAsJsonAsync(Zones, new { code = "A", name = "Again" });
        using var takenByUpdate = await sales.PutAsJsonAsync($"{Zones}/{other.Id()}", new { code = "A" });
        using var theirs = await foreign.PostAsJsonAsync(Zones, new { code = "A", name = "Theirs" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal("agent_commissions_zone_code_taken", await duplicate.ProblemCodeAsync());
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        Assert.Equal("agent_commissions_zone_code_taken", await takenByUpdate.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Created, theirs.StatusCode);
    }

    [Fact]
    public async Task TheZonesOfACompanyAreInvisibleToTheOthers()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("ZoneTenancy");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var zone = await sales.CreateAsync(Zones, new { code = "A", name = "A" });
        var path = $"{Zones}/{zone.Id()}";

        var theirs = await (await foreign.GetAtAsync(Zones)).ReadJsonAsync();
        using var update = await foreign.PutAsJsonAsync(path, new { name = "x" });
        using var delete = await foreign.DeleteAtAsync(path);

        Assert.Empty(theirs.Ids());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task DeletingAZone_DetachesAndDeactivatesItsRules()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("ZoneDelete");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var zone = await sales.CreateAsync(Zones, new { code = "CH", name = "Switzerland", country = "CH" });
        var linked = await sales.CreateRuleAsync("Linked", ("zone_id", zone.Id()));
        var free = await sales.CreateRuleAsync("Free");

        using var deleted = await sales.DeleteAtAsync($"{Zones}/{zone.Id()}");
        var rules = await (await sales.GetAtAsync(AgentCommissionsTestSupport.Root + "/rules")).ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        var detached = rules.GetProperty("data").EnumerateArray().Single(r => string.Equals(r.Id(), linked.Id(), StringComparison.Ordinal));
        Assert.Equal(JsonValueKind.Null, detached.GetProperty("zone_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, detached.GetProperty("zone").ValueKind);
        Assert.False(detached.GetProperty("is_active").GetBoolean());
        var untouched = rules.GetProperty("data").EnumerateArray().Single(r => string.Equals(r.Id(), free.Id(), StringComparison.Ordinal));
        Assert.True(untouched.GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Zones_AreValidated()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("ZoneInvalid");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var zone = await sales.CreateAsync(Zones, new { code = "OWN", name = "Own" });
        var path = $"{Zones}/{zone.Id()}";

        using var empty = await sales.PostAsJsonAsync(Zones, new { });
        using var invalid = await sales.PostAsJsonAsync(Zones, new
        {
            code = new string('x', 41),
            name = new string('x', 161),
            country = "CHE",
            regions = new[] { new string('x', 21) },
            is_active = (bool?)null,
        });
        using var typed = await sales.PostAsJsonAsync(Zones, new { code = "T", name = "T", regions = "TI" });
        using var nulls = await sales.PutAsJsonAsync(path, new { code = (string?)null, name = (string?)null });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("code"));
        Assert.True(emptyBody.HasError("name"));
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.All(new[] { "code", "name", "country", "regions.0", "is_active" }, field => Assert.True(invalidBody.HasError(field), field));
        Assert.True((await typed.ReadJsonAsync()).HasError("regions"));
        var nullBody = await nulls.ReadJsonAsync();
        Assert.True(nullBody.HasError("code"));
        Assert.True(nullBody.HasError("name"));
    }
}
