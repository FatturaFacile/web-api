// <copyright file="AdventureParksDashboardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksDashboardTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Dashboard = AdventureParksTestSupport.Root + "/dashboard";

    [Fact]
    public async Task TheDashboard_SummarisesTheSlotsTheTicketsAndTheAlertsOfTheDay()
    {
        var world = await factory.SeedAdventureParksWorldAsync("Dashboard");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        _ = await manager.StockHarnessesAsync("ADULT", 3, "AD");
        _ = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("SOON-1", ("manufacturer_max_lifespan_date", AdventureParksTestSupport.Today().AddDays(10).Iso())));
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        _ = await manager.BookAsync(slot.Id(), day, ("ADULT", 2));

        using var response = await op.GetAtAsync($"{Dashboard}?date={day.Iso()}");
        using var today = await op.GetAtAsync(Dashboard);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(day.Iso(), data.GetProperty("date").GetString());
        Assert.Equal(1, data.GetProperty("tickets_today").GetInt32());
        Assert.Equal(0, data.GetProperty("on_course_count").GetInt32());
        var slotRow = Assert.Single(data.GetProperty("slots").EnumerateArray());
        Assert.Equal(slot.Id(), slotRow.Id());
        Assert.Equal(2, slotRow.GetProperty("stock").GetProperty("ADULT").GetProperty("booked").GetInt32());
        var alerts = data.GetProperty("alerts");
        Assert.Equal(1, alerts.GetProperty("expiring_soon").GetInt32());
        Assert.Equal(0, alerts.GetProperty("expired_blocked").GetInt32());
        Assert.Equal(0, alerts.GetProperty("inspection_overdue").GetInt32());
        Assert.False(alerts.GetProperty("daily_check_done").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("daily_check").ValueKind);
        Assert.Equal(AdventureParksTestSupport.Today().Iso(), (await today.ReadJsonAsync()).GetProperty("data").GetProperty("date").GetString());
    }

    [Fact]
    public async Task TheDashboard_KnowsTheDailyCheckAndTheVisitorsOnTheCourse()
    {
        var world = await factory.SeedAdventureParksWorldAsync("DashboardCheck");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var today = AdventureParksTestSupport.Today();
        _ = await manager.StockHarnessesAsync("ADULT", 2, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var ticket = await manager.BookAsync(slot.Id(), today, ("ADULT", 2));
        var visitors = await factory.SeedVisitorsAsync(world, ticket.Id(), ["ADULT", "ADULT"]);
        _ = await manager.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = visitors[0], barcode = "AD-000001" });
        _ = await manager.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = visitors[1], barcode = "AD-000002" });
        _ = await manager.DeskAsync(ticket.Id(), "start-course");
        using var check = await manager.PostAsJsonAsync(AdventureParksTestSupport.Root + "/courses/daily-opening-check", new { check_date = today.Iso(), checked_by_name = "Anna", signature = "s", items = new[] { new { key = "signage", ok = true } } });

        using var response = await manager.GetAtAsync(Dashboard);

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, check.StatusCode);
        Assert.Equal(2, data.GetProperty("on_course_count").GetInt32());
        Assert.Equal(1, data.GetProperty("tickets_today").GetInt32());
        Assert.True(data.GetProperty("alerts").GetProperty("daily_check_done").GetBoolean());
        Assert.Equal("Anna", data.GetProperty("daily_check").GetProperty("checked_by_name").GetString());
    }

    [Fact]
    public async Task TheDashboard_RefusesAMalformedDate_AndIsClosedToPeopleWithoutAccess()
    {
        var world = await factory.SeedAdventureParksWorldAsync("DashboardInvalid");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var malformed = await op.GetAtAsync(Dashboard + "?date=2026/01/01");
        using var denied = await member.GetAtAsync(Dashboard);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.True((await malformed.ReadJsonAsync()).GetProperty("errors").TryGetProperty("date", out _));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }
}
