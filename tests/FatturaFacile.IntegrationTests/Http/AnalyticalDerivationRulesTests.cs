// <copyright file="AnalyticalDerivationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The derivation rules of the analytical accounting.</summary>
/// <param name="factory">The API host.</param>
public sealed class AnalyticalDerivationRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytical/derivation-rules";
    private const string Centers = "/api/v1/analytical/centers";

    [Fact]
    public async Task Rule_IsCreatedListedChangedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var cost = await CreateCenter(client, "CC");
        var profit = await CreateCenter(client, "PC");
        var cause = Guid.NewGuid();
        using var empty = await reader.GetAtAsync(Root);
        using var rent = await client.PostAsJsonAsync(Root, new { name = "Rent", priority = 20, journal_type = "GL", accounting_cause_id = cause, counterparty_type = "supplier", cost_center_id = cost, profit_center_id = profit, cost_element_type = "FIXED_DIRECT", valid_from = "2027-01-01", valid_to = "2027-12-31" });
        using var sales = await client.PostAsJsonAsync(Root, new { name = "Sales", priority = 10, is_active = false, product_id = Guid.NewGuid(), profit_center_id = profit });
        var project = await client.CreateProjectAsync(world, "AN-RULE-P1");
        using var tie = await client.PostAsJsonAsync(Root, new { name = "Another", priority = 10, account_id = Guid.NewGuid(), project_id = project });
        using var unknownProject = await client.PostAsJsonAsync(Root, new { name = "Ghost", priority = 11, account_id = Guid.NewGuid(), project_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownProject.StatusCode);
        (await unknownProject.ReadJsonAsync()).AssertErrors("project_id");
        var item = (await rent.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{item.Id()}";
        using var shown = await reader.GetAtAsync(path);
        using var changed = await client.PutAsJsonAsync(path, new { name = "Rent 2", priority = 30, product_category_id = Guid.NewGuid(), counterparty_id = Guid.NewGuid(), product_line_id = Guid.NewGuid(), cost_center_id = (Guid?)null });
        using var listed = await reader.GetAtAsync(Root);
        using var deleted = await client.DeleteAtAsync(path);
        using var afterDelete = await reader.GetAtAsync(Root);
        using var deletedAgain = await client.DeleteAtAsync(path);
        using var missingShow = await reader.GetAtAsync(path);
        using var missingChange = await client.PutAsJsonAsync(path, new { name = "Gone", priority = 1, journal_type = "GL", project_id = project });

        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, rent.StatusCode);
        Assert.Equal(("Rent", 20, true, "GL", "supplier", "FIXED_DIRECT", "2027-01-01", "2027-12-31"), (Text(item, "name"), item.GetProperty("priority").GetInt32(), item.GetProperty("is_active").GetBoolean(), Text(item, "journal_type"), Text(item, "counterparty_type"), Text(item, "cost_element_type"), Text(item, "valid_from"), Text(item, "valid_to")));
        Assert.Equal((cause.ToString(), cost, profit), (Text(item, "accounting_cause_id"), Text(item, "cost_center_id"), Text(item, "profit_center_id")));
        Assert.Equal(HttpStatusCode.Created, sales.StatusCode);
        Assert.Equal(HttpStatusCode.Created, tie.StatusCode);
        Assert.Equal("Rent", Text((await shown.ReadJsonAsync()).GetProperty("data"), "name"));
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["Another", "Sales", "Rent 2"], rows.Select(r => Text(r, "name")));
        Assert.Equal((30, JsonValueKind.Null, "supplier"), (rows[2].GetProperty("priority").GetInt32(), rows[2].GetProperty("cost_center_id").ValueKind, Text(rows[2], "counterparty_type")));
        Assert.False(rows[1].GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(2, (await afterDelete.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingChange.StatusCode);
    }

    [Fact]
    public async Task Rule_OfAnotherTenant_StaysInvisible()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnRulesTenant");
        var other = await factory.SeedPurchasesWorldAsync("AnRulesOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, RuleBody());
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        var centerId = await CreateCenter(client, "MINE");
        using var strangerList = await stranger.GetAtAsync(Root);
        using var strangerShow = await stranger.GetAtAsync($"{Root}/{id}");
        using var strangerDelete = await stranger.DeleteAtAsync($"{Root}/{id}");
        using var foreignCenter = await stranger.PostAsJsonAsync(Root, new { name = "X", priority = 1, journal_type = "GL", cost_center_id = centerId });

        Assert.Empty((await strangerList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, strangerShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignCenter.StatusCode);
        (await foreignCenter.ReadJsonAsync()).AssertErrors("cost_center_id");
    }

    [Fact]
    public async Task Rule_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnRuleForm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var noMatch = await client.PostAsJsonAsync(Root, new { name = "N", priority = 1 });
        using var invalid = await client.PostAsJsonAsync(Root, new { name = new string('n', 161), priority = 100_001, journal_type = new string('j', 41), counterparty_type = "partner", cost_element_type = "MISC", valid_from = "2027-05-01", valid_to = "2027-04-01" });
        using var negative = await client.PostAsJsonAsync(Root, new { name = "N", priority = -1, journal_type = "GL", project_id = await client.CreateProjectAsync(world, "AN-RULE-P2") });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { name = 5, priority = "high", is_active = "perhaps", product_id = "nope", valid_from = "01/05/2027" });
        using var unknownCenters = await client.PostAsJsonAsync(Root, new { name = "N", priority = 1, journal_type = "GL", cost_center_id = Guid.NewGuid(), profit_center_id = Guid.NewGuid() });
        using var readerWrites = await reader.PostAsJsonAsync(Root, RuleBody());
        using var readerDeletes = await reader.DeleteAtAsync($"{Root}/{Guid.NewGuid()}");
        using var memberReads = await member.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("name", "priority", "criteria", "targets");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noMatch.StatusCode);
        (await noMatch.ReadJsonAsync()).AssertErrors("criteria", "targets");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "priority", "journal_type", "counterparty_type", "cost_element_type", "valid_to");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        (await negative.ReadJsonAsync()).AssertErrors("priority");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("name", "priority", "is_active", "product_id", "valid_from");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownCenters.StatusCode);
        (await unknownCenters.ReadJsonAsync()).AssertErrors("cost_center_id", "profit_center_id");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDeletes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
    }

    private static object RuleBody() => new { name = "Tax", priority = 5, journal_type = "GL", cost_element_type = "NON_OPERATING" };

    private static async Task<string> CreateCenter(HttpClient client, string code)
    {
        using var response = await client.PostAsJsonAsync(Centers, AnalyticalCentersTests.Body(code));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
