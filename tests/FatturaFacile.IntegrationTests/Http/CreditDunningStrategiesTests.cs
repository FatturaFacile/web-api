// <copyright file="CreditDunningStrategiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The dunning strategies: their ordered steps, the default strategy and the rules a payload follows.</summary>
/// <param name="factory">The API host.</param>
public sealed class CreditDunningStrategiesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Strategies = "/api/v1/credit-management/dunning-strategies";

    [Fact]
    public async Task Strategies_AreCreatedWithTheirStepsAndOneDefault()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDunning");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var none = await reader.GetAtAsync(Strategies);
        using var first = await owner.PostAsJsonAsync(Strategies, new
        {
            name = "Standard",
            description = "Default dunning",
            steps = new object[]
            {
                new { name = "Reminder", days_after_due = 0, channel = "email", template_key = "reminder" },
                new { name = "Call", days_after_due = 10, channel = "phone", fee_amount = 12.345m },
                new { name = "Legal", days_after_due = 10, channel = "legal", escalates = true },
            },
        });
        using var second = await owner.PostAsJsonAsync(Strategies, new { name = "Gentle", is_active = false, steps = new[] { new { name = "Letter", days_after_due = 30, channel = "letter" } } });
        using var third = await owner.PostAsJsonAsync(Strategies, new { name = "Strict", is_default = true, steps = new[] { new { name = "Registered", days_after_due = 5, channel = "registered_letter" } } });
        using var listed = await reader.GetAtAsync(Strategies);
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").Id();
        using var shown = await reader.GetAtAsync($"{Strategies}/{firstId}");

        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var standard = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("Standard", "Default dunning", true, true), (Text(standard, "name"), Text(standard, "description"), standard.GetProperty("is_default").GetBoolean(), standard.GetProperty("is_active").GetBoolean()));
        var steps = standard.GetProperty("steps").EnumerateArray().ToList();
        Assert.Equal([1, 2, 3], steps.Select(s => s.GetProperty("step_order").GetInt32()));
        Assert.Equal(["Reminder", "Call", "Legal"], steps.Select(s => Text(s, "name")));
        Assert.Equal(("email", "reminder", 0m, false), (Text(steps[0], "channel"), Text(steps[0], "template_key"), Number(steps[0], "fee_amount"), steps[0].GetProperty("escalates").GetBoolean()));
        Assert.Equal((12.35m, JsonValueKind.Null, true), (Number(steps[1], "fee_amount"), steps[1].GetProperty("template_key").ValueKind, steps[2].GetProperty("escalates").GetBoolean()));
        Assert.False((await second.ReadJsonAsync()).GetProperty("data").GetProperty("is_default").GetBoolean());
        Assert.False((await second.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.True((await third.ReadJsonAsync()).GetProperty("data").GetProperty("is_default").GetBoolean());
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["Strict", "Gentle", "Standard"], rows.Select(r => Text(r, "name")));
        Assert.Equal([true, false, false], rows.Select(r => r.GetProperty("is_default").GetBoolean()));
        Assert.Equal([1, 1, 3], rows.Select(r => r.GetProperty("steps").GetArrayLength()));
        Assert.Equal(3, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("steps").GetArrayLength());
    }

    [Fact]
    public async Task Strategy_IsChanged_WithItsStepsReplacedAndItsDefaultKept()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDunningChange");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var first = await owner.PostAsJsonAsync(Strategies, Body("Main"));
        using var second = await owner.PostAsJsonAsync(Strategies, Body("Other"));
        var mainPath = $"{Strategies}/{(await first.ReadJsonAsync()).GetProperty("data").Id()}";
        var otherPath = $"{Strategies}/{(await second.ReadJsonAsync()).GetProperty("data").Id()}";

        using var renamed = await owner.PutAsJsonAsync(mainPath, new { name = "Main renamed", description = (string?)null, is_active = false });
        using var replaced = await owner.PutAsJsonAsync(mainPath, new { steps = new[] { new { name = "Only", days_after_due = 3, channel = "phone" }, new { name = "Next", days_after_due = 9, channel = "legal" } } });
        using var backwards = await owner.PutAsJsonAsync(mainPath, new { steps = new[] { new { name = "A", days_after_due = 20, channel = "email" }, new { name = "B", days_after_due = 5, channel = "email" } } });
        using var unmark = await owner.PutAsJsonAsync(mainPath, new { is_default = false });
        using var keep = await owner.PutAsJsonAsync(mainPath, new { is_default = true });
        using var promote = await owner.PutAsJsonAsync(otherPath, new { is_default = true });
        using var demoted = await reader.GetAtAsync(mainPath);
        using var invalid = await owner.PutAsJsonAsync(mainPath, new { name = (string?)null, steps = Array.Empty<object>() });
        using var nullSteps = await owner.PutAsJsonAsync(mainPath, new { steps = (object?)null });
        using var denied = await reader.PutAsJsonAsync(mainPath, new { name = "No" });
        using var missing = await owner.PutAsJsonAsync($"{Strategies}/{Guid.NewGuid()}", new { name = "Missing" });

        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        var data = (await renamed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("Main renamed", JsonValueKind.Null, false, 1), (Text(data, "name"), data.GetProperty("description").ValueKind, data.GetProperty("is_active").GetBoolean(), data.GetProperty("steps").GetArrayLength()));
        var steps = (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("steps").EnumerateArray().ToList();
        Assert.Equal(["Only", "Next"], steps.Select(s => Text(s, "name")));
        Assert.Equal([1, 2], steps.Select(s => s.GetProperty("step_order").GetInt32()));
        var order = await backwards.ReadJsonAsync();
        Assert.Equal("credit_management_strategy_days_order", order.RuleCode());
        Assert.True(order.HasError("steps.1.days_after_due"));
        Assert.Equal("credit_management_strategy_default_required", (await unmark.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.OK, keep.StatusCode);
        Assert.Equal(HttpStatusCode.OK, promote.StatusCode);
        Assert.False((await demoted.ReadJsonAsync()).GetProperty("data").GetProperty("is_default").GetBoolean());
        (await invalid.ReadJsonAsync()).AssertErrors("name", "steps");
        (await nullSteps.ReadJsonAsync()).AssertErrors("steps");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("credit_management_strategy_not_found", (await missing.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task Strategy_IsRefused_WhenItsPayloadBreaksTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDunningRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var tooMany = Enumerable.Range(0, 21).Select(i => new { name = "S" + i.ToString(System.Globalization.CultureInfo.InvariantCulture), days_after_due = i, channel = "email" }).ToArray();

        using var empty = await owner.PostAsJsonAsync(Strategies, new { });
        using var noSteps = await owner.PostAsJsonAsync(Strategies, new { name = "X", steps = Array.Empty<object>() });
        using var many = await owner.PostAsJsonAsync(Strategies, new { name = "X", steps = tooMany });
        using var bareStep = await owner.PostAsJsonAsync(Strategies, new { name = "X", steps = new object[] { new { } } });
        using var badStep = await owner.PostAsJsonAsync(Strategies, new
        {
            name = new string('n', 121),
            description = new string('d', 2001),
            steps = new object[]
            {
                new { name = new string('s', 121), days_after_due = 4000, channel = "pigeon", template_key = new string('t', 121), fee_amount = -1m },
                new { name = "B", days_after_due = -1, channel = "email", fee_amount = 1_000_000_000m },
            },
        });
        using var wrongTypes = await owner.PostAsJsonAsync(Strategies, new
        {
            name = 5,
            description = 6,
            is_default = "yes",
            is_active = "no",
            steps = new object[] { new { name = 1, days_after_due = "soon", channel = 2, template_key = 3, fee_amount = "free", escalates = "maybe" }, "text" },
        });
        using var stepsNotList = await owner.PostAsJsonAsync(Strategies, new { name = "X", steps = "none" });
        using var backwards = await owner.PostAsJsonAsync(Strategies, new { name = "X", steps = new[] { new { name = "A", days_after_due = 9, channel = "email" }, new { name = "B", days_after_due = 8, channel = "email" } } });
        using var missing = await owner.GetAtAsync($"{Strategies}/{Guid.NewGuid()}");

        (await empty.ReadJsonAsync()).AssertErrors("name", "steps");
        (await noSteps.ReadJsonAsync()).AssertErrors("steps");
        (await many.ReadJsonAsync()).AssertErrors("steps");
        (await bareStep.ReadJsonAsync()).AssertErrors("steps.0.name", "steps.0.days_after_due", "steps.0.channel");
        (await badStep.ReadJsonAsync()).AssertErrors("name", "description", "steps.0.name", "steps.0.days_after_due", "steps.0.channel", "steps.0.template_key", "steps.0.fee_amount", "steps.1.days_after_due", "steps.1.fee_amount");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("name", "description", "is_default", "is_active", "steps.0.name", "steps.0.days_after_due", "steps.0.channel", "steps.0.template_key", "steps.0.fee_amount", "steps.0.escalates");
        (await stepsNotList.ReadJsonAsync()).AssertErrors("steps");
        Assert.Equal("credit_management_strategy_days_order", (await backwards.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Strategy_IsDeleted_WithItsSteps()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDunningDelete");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var created = await owner.PostAsJsonAsync(Strategies, Body("Temporary"));
        var path = $"{Strategies}/{(await created.ReadJsonAsync()).GetProperty("data").Id()}";

        using var denied = await reader.DeleteAtAsync(path);
        using var deleted = await owner.DeleteAtAsync(path);
        using var gone = await owner.GetAtAsync(path);
        using var again = await owner.DeleteAtAsync(path);
        using var listed = await owner.GetAtAsync(Strategies);

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Empty((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Strategies_BelongToTheirCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDunningOwn");
        var other = await factory.SeedPurchasesWorldAsync("CmDunningOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Strategies, Body("Mine"));
        var path = $"{Strategies}/{(await created.ReadJsonAsync()).GetProperty("data").Id()}";

        using var show = await stranger.GetAtAsync(path);
        using var change = await stranger.PutAsJsonAsync(path, new { name = "Stolen" });
        using var delete = await stranger.DeleteAtAsync(path);
        using var theirs = await stranger.PostAsJsonAsync(Strategies, Body("Theirs"));
        using var listed = await stranger.GetAtAsync(Strategies);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, change.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.True((await theirs.ReadJsonAsync()).GetProperty("data").GetProperty("is_default").GetBoolean());
        Assert.Equal(["Theirs"], (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => Text(r, "name")));
    }

    private static object Body(string name) => new
    {
        name,
        steps = new[] { new { name = "Reminder", days_after_due = 1, channel = "email" } },
    };

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Number(JsonElement row, string name) => row.GetProperty(name).AsDecimal();
}
