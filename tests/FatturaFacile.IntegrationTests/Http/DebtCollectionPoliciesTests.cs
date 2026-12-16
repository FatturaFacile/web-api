// <copyright file="DebtCollectionPoliciesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The dunning policies and their levels: the standard ones, the saving, the single default and the refusals.</summary>
/// <param name="factory">The API host.</param>
public sealed class DebtCollectionPoliciesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/debt-collection/policies";

    [Fact]
    public async Task Policies_StartWithTheTwoStandardOnes()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcPolicyDefaults");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var listed = await reader.GetAtAsync(Root);
        using var again = await reader.GetAtAsync(Root);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var swiss = rows.Single(r => string.Equals(Text(r, "jurisdiction"), "CH", StringComparison.Ordinal));
        var italian = rows.Single(r => string.Equals(Text(r, "jurisdiction"), "IT", StringComparison.Ordinal));
        using var shown = await client.GetAtAsync($"{Root}/{italian.Id()}");

        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(2, rows.Count);
        Assert.Equal(2, (await again.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.All(rows, r => Assert.True(r.GetProperty("is_default").GetBoolean()));
        Assert.Equal(4, swiss.GetProperty("levels").GetArrayLength());
        var finalLevel = italian.GetProperty("levels")[3];
        Assert.Equal((3, 45, 40m, true, true), (finalLevel.GetProperty("level").GetInt32(), finalLevel.GetProperty("min_days_overdue").GetInt32(), finalLevel.GetProperty("fee_amount").AsDecimal(), finalLevel.GetProperty("charge_interest").GetBoolean(), finalLevel.GetProperty("legal_warning").GetBoolean()));
        Assert.Equal(["pec", "registered_mail"], finalLevel.GetProperty("channels").EnumerateArray().Select(c => c.GetString()!));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(4, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("levels").GetArrayLength());
    }

    [Fact]
    public async Task Policy_IsCreatedChangedAndDeleted_WithASingleDefaultPerJurisdiction()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcPolicyCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var seeded = await client.GetAtAsync(Root);
        var standardItalian = (await seeded.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => string.Equals(Text(r, "jurisdiction"), "IT", StringComparison.Ordinal));

        using var created = await client.PostAsJsonAsync(Root, Body(name: "Italy strict", isDefault: true, currency: "eur", contractual: 12m));
        var policy = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{policy.Id()}";
        using var standard = await client.GetAtAsync($"{Root}/{standardItalian.Id()}");
        using var changed = await client.PutAsJsonAsync(path, Body(name: "Italy relaxed", isDefault: false, levels: [Level(0, 5, channels: ["email"]), Level(1, 20, fee: 15m, interest: true)]));
        using var replacedLevels = await client.GetAtAsync(path);
        using var deleted = await client.DeleteAtAsync(path);
        using var gone = await client.GetAtAsync(path);
        using var deletedAgain = await client.DeleteAtAsync(path);
        using var changeGone = await client.PutAsJsonAsync(path, Body());

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("Italy strict", "IT", "EUR", true, 12m), (Text(policy, "name"), Text(policy, "jurisdiction"), Text(policy, "currency"), policy.GetProperty("is_default").GetBoolean(), policy.GetProperty("contractual_rate_percent").AsDecimal()));
        Assert.Equal(2, policy.GetProperty("levels").GetArrayLength());
        Assert.False((await standard.ReadJsonAsync()).GetProperty("data").GetProperty("is_default").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var replaced = (await replacedLevels.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("Italy relaxed", false, 2), (Text(replaced, "name"), replaced.GetProperty("is_default").GetBoolean(), replaced.GetProperty("levels").GetArrayLength()));
        Assert.Equal(15m, replaced.GetProperty("levels")[1].GetProperty("fee_amount").AsDecimal());
        Assert.Equal(["email"], replaced.GetProperty("levels")[0].GetProperty("channels").EnumerateArray().Select(c => c.GetString()!));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, changeGone.StatusCode);
    }

    [Fact]
    public async Task Policy_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcPolicyRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var emptyLevels = await client.PostAsJsonAsync(Root, new { name = "x", jurisdiction = "IT", levels = Array.Empty<object>() });
        using var invalid = await client.PostAsJsonAsync(Root, new
        {
            name = new string('n', 151),
            jurisdiction = "FR",
            currency = "EURO",
            min_overdue_amount = -1,
            interest_basis = "monthly",
            contractual_rate_percent = 101,
            levels = new object[]
            {
                new { level = 4, min_days_overdue = 4000, wait_days = 400, deadline_days = -1, fee_amount = -2, channels = new[] { "fax" } },
                new { level = 4, min_days_overdue = 1 },
                new { },
                new { level = 1, min_days_overdue = 1 },
                new { level = 2, min_days_overdue = 1 },
            },
        });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { name = 5, jurisdiction = "IT", customer_id = "nope", is_default = "maybe", levels = new object[] { 7, new { level = "a", channels = new object[] { 1 } } } });
        using var notAscending = await client.PostAsJsonAsync(Root, Body(levels: [Level(0, 30), Level(1, 10)]));
        using var notArray = await client.PostAsJsonAsync(Root, new { name = "x", jurisdiction = "IT", levels = "all" });
        using var readerWrites = await reader.PostAsJsonAsync(Root, Body());
        using var memberReads = await member.GetAtAsync(Root);
        using var missing = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        (await empty.ReadJsonAsync()).AssertErrors("name", "jurisdiction", "levels");
        (await emptyLevels.ReadJsonAsync()).AssertErrors("levels");
        (await invalid.ReadJsonAsync()).AssertErrors(
            "name",
            "jurisdiction",
            "currency",
            "min_overdue_amount",
            "interest_basis",
            "contractual_rate_percent",
            "levels",
            "levels.0.level",
            "levels.0.min_days_overdue",
            "levels.0.wait_days",
            "levels.0.deadline_days",
            "levels.0.fee_amount",
            "levels.0.channels.0",
            "levels.1.level",
            "levels.2.level",
            "levels.2.min_days_overdue");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("name", "customer_id", "is_default", "levels.0.level", "levels.1.level");
        Assert.Equal("debt_collection_levels_not_ascending", (await notAscending.ReadJsonAsync()).RuleCode());
        (await notArray.ReadJsonAsync()).AssertErrors("levels");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static object Level(int number, int days, decimal fee = 0m, bool interest = false, string[]? channels = null) =>
        new { level = number, min_days_overdue = days, wait_days = 5, deadline_days = 8, fee_amount = fee, charge_interest = interest, channels = channels ?? ["email", "pec"], legal_warning = false, is_active = true };

    private static object Body(string name = "Policy", bool isDefault = false, string? currency = null, decimal? contractual = null, object[]? levels = null) =>
        new
        {
            name,
            jurisdiction = "IT",
            currency,
            is_default = isDefault,
            is_active = true,
            min_overdue_amount = 10m,
            interest_basis = "actual_360",
            contractual_rate_percent = contractual,
            levels = levels ?? [Level(0, 1), Level(3, 45, fee: 40m, interest: true)],
        };
}
