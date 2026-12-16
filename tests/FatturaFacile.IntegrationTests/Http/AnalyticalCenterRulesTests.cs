// <copyright file="AnalyticalCenterRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The form and hierarchy rules of the cost and profit centers.</summary>
/// <param name="factory">The API host.</param>
public sealed class AnalyticalCenterRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytical/centers";

    [Fact]
    public async Task Form_IsRefused_WhenFieldsAreMissingOrWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnCenterForm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var existing = await Create(client, "TAKEN");
        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, new { code = new string('c', 41), name = new string('n', 161), center_type = "TEAM", category = "OTHER", manager_name = new string('m', 161), valid_from = "2027-05-01", valid_to = "2027-04-01", default_cost_element_type = "MISC", name_translations = new { it = new string('t', 161), de = (string?)null } });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { code = 5, name = true, parent_id = "nope", manager_user_id = 12, is_active = "perhaps", valid_from = "01/05/2027", metadata = "text", name_translations = new { it = 5 } });
        using var unknown = await client.PostAsJsonAsync(Root, new { code = "NEW", name = "New", center_type = "COST_CENTER", category = "AUXILIARY", parent_id = Guid.NewGuid(), default_profit_center_id = Guid.NewGuid() });
        using var duplicate = await client.PostAsJsonAsync(Root, AnalyticalCentersTests.Body("TAKEN"));
        using var blankChange = await client.PutAsJsonAsync($"{Root}/{existing}", new { code = (string?)null, name = (string?)null });
        using var ownParent = await client.PutAsJsonAsync($"{Root}/{existing}", new { parent_id = existing });
        using var sameCode = await client.PutAsJsonAsync($"{Root}/{existing}", new { code = "TAKEN", name = "Renamed" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "center_type", "category");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "center_type", "category", "manager_name", "valid_to", "default_cost_element_type", "name_translations.it", "name_translations.de");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("code", "name", "parent_id", "manager_user_id", "is_active", "valid_from", "metadata", "name_translations.it");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("parent_id", "default_profit_center_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blankChange.StatusCode);
        (await blankChange.ReadJsonAsync()).AssertErrors("code", "name");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ownParent.StatusCode);
        (await ownParent.ReadJsonAsync()).AssertErrors("parent_id");
        Assert.Equal(HttpStatusCode.OK, sameCode.StatusCode);
    }

    [Fact]
    public async Task Tree_RefusesACycle_AProfitCenterUnderACostCenter_AndAnOutsizedValidity()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnCenterTree");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var root = await Create(client, "ROOT");
        var child = await Create(client, "CHILD", parent: root);
        var profit = await Create(client, "PROFIT", type: "PROFIT_CENTER", category: "PROFIT");
        using var cycle = await client.PutAsJsonAsync($"{Root}/{root}", new { parent_id = child });
        using var profitUnderCost = await client.PostAsJsonAsync(Root, AnalyticalCentersTests.Body("P2", root, "PROFIT_CENTER", "PROFIT"));
        using var costUnderProfit = await client.PostAsJsonAsync(Root, AnalyticalCentersTests.Body("C2", profit));
        using var movedUnderCost = await client.PutAsJsonAsync($"{Root}/{profit}", new { parent_id = root });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, cycle.StatusCode);
        Assert.Equal("analytical_center_cycle", (await cycle.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, profitUnderCost.StatusCode);
        Assert.Equal("analytical_center_profit_under_cost", (await profitUnderCost.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Created, costUnderProfit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, movedUnderCost.StatusCode);
    }

    [Fact]
    public async Task Validity_OfAChild_StaysInsideTheValidityOfItsParent()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnCenterValidity");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var parent = await client.PostAsJsonAsync(Root, new { code = "P", name = "P", center_type = "COST_CENTER", category = "STRUCTURAL", valid_from = "2027-03-01", valid_to = "2027-06-30" });
        var id = (await parent.ReadJsonAsync()).GetProperty("data").Id();
        using var before = await client.PostAsJsonAsync(Root, new { code = "C1", name = "C1", center_type = "COST_CENTER", category = "STRUCTURAL", parent_id = id, valid_from = "2027-02-01", valid_to = "2027-04-01" });
        using var after = await client.PostAsJsonAsync(Root, new { code = "C2", name = "C2", center_type = "COST_CENTER", category = "STRUCTURAL", parent_id = id, valid_from = "2027-04-01", valid_to = "2027-07-01" });
        using var open = await client.PostAsJsonAsync(Root, new { code = "C3", name = "C3", center_type = "COST_CENTER", category = "STRUCTURAL", parent_id = id, valid_from = "2027-04-01" });
        using var inside = await client.PostAsJsonAsync(Root, new { code = "C4", name = "C4", center_type = "COST_CENTER", category = "STRUCTURAL", parent_id = id, valid_from = "2027-04-01", valid_to = "2027-05-01" });

        Assert.Equal("analytical_center_valid_before_parent", (await before.ReadJsonAsync()).RuleCode());
        Assert.Equal("analytical_center_valid_after_parent", (await after.ReadJsonAsync()).RuleCode());
        Assert.Equal("analytical_center_valid_after_parent", (await open.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Created, inside.StatusCode);
    }

    [Fact]
    public async Task Tree_IsLimitedToTenLevelsBelowTheRoot()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnCenterDepth");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        string? parent = null;
        for (var level = 0; level <= 10; level++)
        {
            parent = await Create(client, "L" + level.ToString(System.Globalization.CultureInfo.InvariantCulture), parent);
        }

        using var tooDeep = await client.PostAsJsonAsync(Root, AnalyticalCentersTests.Body("L11", parent));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooDeep.StatusCode);
        Assert.Equal("analytical_center_too_deep", (await tooDeep.ReadJsonAsync()).RuleCode());
    }

    private static async Task<string> Create(HttpClient client, string code, string? parent = null, string type = "COST_CENTER", string category = "STRUCTURAL")
    {
        using var response = await client.PostAsJsonAsync(Root, AnalyticalCentersTests.Body(code, parent, type, category));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }
}
