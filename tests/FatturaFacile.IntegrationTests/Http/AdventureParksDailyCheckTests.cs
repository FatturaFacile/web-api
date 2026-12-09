// <copyright file="AdventureParksDailyCheckTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksDailyCheckTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = AdventureParksTestSupport.Root + "/courses/daily-opening-check";

    [Fact]
    public async Task TheCheckOfADayIsEmptyUntilRecorded_AndFailsWhenAPointIsNotOk()
    {
        var world = await factory.SeedAdventureParksWorldAsync("DailyCheck");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var day = AdventureParksTestSupport.Today().AddDays(-3).Iso();

        var none = await (await reader.GetAtAsync($"{Path}?date={day}")).ReadJsonAsync();
        var noneToday = await (await reader.GetAtAsync(Path)).ReadJsonAsync();
        using var recorded = await op.PostAsJsonAsync(Path, new
        {
            check_date = day,
            checked_by_name = "Luca Guida",
            signature = "data:image/png;base64,AAAA",
            notes = "Windy",
            items = new object[] { new { key = "cables_tension", ok = true }, new { key = "safety_nets", ok = false, notes = "Net 3 torn" } },
        });
        var shown = (await (await reader.GetAtAsync($"{Path}?date={day}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(JsonValueKind.Null, none.GetProperty("data").ValueKind);
        Assert.Equal(JsonValueKind.Null, noneToday.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        Assert.Equal("FAIL", shown.GetProperty("outcome").GetString());
        Assert.Equal(day, shown.GetProperty("check_date").GetString());
        Assert.Equal("Luca Guida", shown.GetProperty("checked_by_name").GetString());
        Assert.Equal("Windy", shown.GetProperty("notes").GetString());
        Assert.Equal("Net 3 torn", shown.GetProperty("items")[1].GetProperty("notes").GetString());
        Assert.False(shown.GetProperty("items")[1].GetProperty("ok").GetBoolean());
        Assert.Equal("data:image/png;base64,AAAA", shown.GetProperty("signature").GetString());
        Assert.NotEqual(JsonValueKind.Null, shown.GetProperty("created_at").ValueKind);
    }

    [Fact]
    public async Task ALaterCheckOfTheSameDayReplacesTheEarlierOne()
    {
        var world = await factory.SeedAdventureParksWorldAsync("DailyCheckLatest");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        var day = AdventureParksTestSupport.Today().Iso();
        var failing = new { check_date = day, checked_by_name = "Luca", signature = "s", items = new[] { new { key = "signage", ok = false } } };
        var passing = new { check_date = day, checked_by_name = "Anna", signature = "s", items = new[] { new { key = "signage", ok = true } } };

        using var first = await op.PostAsJsonAsync(Path, failing);
        await Task.Delay(20);
        using var second = await op.PostAsJsonAsync(Path, passing);
        var latest = (await (await op.GetAtAsync($"{Path}?date={day}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal("PASS", latest.GetProperty("outcome").GetString());
        Assert.Equal("Anna", latest.GetProperty("checked_by_name").GetString());
    }

    [Fact]
    public async Task Requests_AreValidated()
    {
        var world = await factory.SeedAdventureParksWorldAsync("DailyCheckInvalid");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);

        using var badDate = await op.GetAtAsync(Path + "?date=15-06-2026");
        using var empty = await op.PostAsJsonAsync(Path, new { });
        using var invalid = await op.PostAsJsonAsync(Path, new
        {
            check_date = "bad",
            checked_by_name = new string('n', 151),
            signature = "s",
            notes = new string('x', 2001),
            items = new object[] { new { key = "unknown", ok = true }, new { key = "signage" }, new { key = "signage", ok = "maybe", notes = new string('n', 501) } },
        });
        using var noItems = await op.PostAsJsonAsync(Path, new { check_date = "2026-06-15", checked_by_name = "L", signature = "s", items = Array.Empty<object>() });
        using var tooMany = await op.PostAsJsonAsync(Path, new
        {
            check_date = "2026-06-15",
            checked_by_name = "L",
            signature = "s",
            items = Enumerable.Range(0, 51).Select(_ => new { key = "signage", ok = true }).ToArray(),
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.True((await badDate.ReadJsonAsync()).HasError("date"));
        var emptyBody = await empty.ReadJsonAsync();
        Assert.All(new[] { "check_date", "checked_by_name", "items", "signature" }, field => Assert.True(emptyBody.HasError(field), field));
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.All(
            new[] { "check_date", "checked_by_name", "notes", "items.0.key", "items.1.ok", "items.2.ok", "items.2.notes" },
            field => Assert.True(invalidBody.HasError(field), field));
        Assert.True((await noItems.ReadJsonAsync()).HasError("items"));
        Assert.True((await tooMany.ReadJsonAsync()).HasError("items"));
    }

    [Fact]
    public async Task Checks_AreInvisibleToOtherTenants()
    {
        var world = await factory.SeedAdventureParksWorldAsync("DailyCheckIsolation");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var day = AdventureParksTestSupport.Today().Iso();
        using var recorded = await op.PostAsJsonAsync(Path, new { check_date = day, checked_by_name = "L", signature = "s", items = new[] { new { key = "signage", ok = true } } });

        var theirs = await (await foreign.GetAtAsync($"{Path}?date={day}")).ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        Assert.Equal(JsonValueKind.Null, theirs.GetProperty("data").ValueKind);
    }
}
