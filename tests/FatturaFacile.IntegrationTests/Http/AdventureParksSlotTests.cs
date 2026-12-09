// <copyright file="AdventureParksSlotTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksSlotTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Slots = AdventureParksTestSupport.Root + "/slots";

    [Fact]
    public async Task Create_StoresTheSlotWithItsDefaultsAndPicksTheNextFreeColour()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotCreate");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);

        var first = await manager.CreateSlotAsync("09:30", "11:30");
        var second = await manager.CreateSlotAsync("12:00", "13:00");
        var explicitGreen = await manager.CreateSlotAsync("14:00", "15:30", ("wristband_color", "GREEN"), ("weekdays", new[] { 6, 7 }), ("is_active", false));
        var fourth = await manager.CreateSlotAsync("16:00", "17:00");

        Assert.Equal(("09:30", "11:30", 120, "RED", true), (first.GetProperty("start_time").GetString(), first.GetProperty("end_time").GetString(), first.GetProperty("duration_minutes").GetInt32(), first.GetProperty("wristband_color").GetString(), first.GetProperty("is_active").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, first.GetProperty("weekdays").ValueKind);
        Assert.Equal("BLUE", second.GetProperty("wristband_color").GetString());
        Assert.Equal(("GREEN", 90, false), (explicitGreen.GetProperty("wristband_color").GetString(), explicitGreen.GetProperty("duration_minutes").GetInt32(), explicitGreen.GetProperty("is_active").GetBoolean()));
        Assert.Equal([6, 7], explicitGreen.GetProperty("weekdays").EnumerateArray().Select(d => d.GetInt32()));
        Assert.Equal("YELLOW", fourth.GetProperty("wristband_color").GetString());
    }

    [Fact]
    public async Task Create_ByTheOwnerWithoutColourAfterEveryColourIsTakenStartsAgain()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotWrap");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var colours = new List<string>();

        for (var i = 0; i < 9; i++)
        {
            var slot = await owner.CreateSlotAsync("08:00", "08:30");
            colours.Add(slot.GetProperty("wristband_color").GetString()!);
        }

        Assert.Equal(8, colours.Take(8).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(colours[0], colours[8]);
    }

    [Theory]
    [InlineData("{}", new[] { "start_time", "end_time" })]
    [InlineData(/*lang=json,strict*/ """{"start_time":"9:30","end_time":"11:30"}""", new[] { "start_time" })]
    [InlineData(/*lang=json,strict*/ """{"start_time":"11:30","end_time":"09:30"}""", new[] { "end_time" })]
    [InlineData(/*lang=json,strict*/ """{"start_time":"09:30","end_time":"09:30"}""", new[] { "end_time" })]
    [InlineData(/*lang=json,strict*/ """{"start_time":"09:30","end_time":"11:30","wristband_color":"BLACK"}""", new[] { "wristband_color" })]
    [InlineData(/*lang=json,strict*/ """{"start_time":"09:30","end_time":"11:30","weekdays":[0,8]}""", new[] { "weekdays.0", "weekdays.1" })]
    [InlineData(/*lang=json,strict*/ """{"start_time":"09:30","end_time":"11:30","weekdays":[3,3]}""", new[] { "weekdays.1" })]
    [InlineData(/*lang=json,strict*/ """{"start_time":"09:30","end_time":"11:30","weekdays":[1,2,3,4,5,6,7,1]}""", new[] { "weekdays", "weekdays.7" })]
    [InlineData(/*lang=json,strict*/ """{"start_time":"09:30","end_time":"11:30","is_active":null}""", new[] { "is_active" })]
    public async Task Create_RejectsInvalidInput(string json, string[] fields)
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotInvalid");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        using var response = await manager.PostAsync(new Uri(Slots, UriKind.Relative), content);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        Assert.All(fields, field => Assert.True(errors.TryGetProperty(field, out _), field));
    }

    [Fact]
    public async Task List_ReturnsTheSlotsInOrderOfStartAndOnlyThoseOfTheTenant()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotList");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await manager.CreateSlotAsync("12:00", "13:00");
        _ = await manager.CreateSlotAsync("09:30", "11:30");
        _ = await foreign.CreateSlotAsync("07:00", "08:00");

        using var own = await reader.GetAtAsync(Slots);
        using var other = await foreign.GetAtAsync(Slots);

        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        Assert.Equal(["09:30", "12:00"], (await own.ReadJsonAsync()).Strings("start_time"));
        Assert.Equal(["07:00"], (await other.ReadJsonAsync()).Strings("start_time"));
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatWereSent()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotUpdate");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var slot = await manager.CreateSlotAsync("09:30", "11:30", ("weekdays", new[] { 1, 2 }));

        using var shorter = await manager.PutAsJsonAsync($"{Slots}/{slot.Id()}", new { end_time = "11:00", wristband_color = "PINK" });
        using var untouched = await manager.PutAsJsonAsync($"{Slots}/{slot.Id()}", new { wristband_color = (string?)null, is_active = false });
        using var cleared = await manager.PutAsJsonAsync($"{Slots}/{slot.Id()}", new { weekdays = Array.Empty<int>(), start_time = "10:00" });

        var afterShorter = (await shorter.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("09:30", "11:00", 90, "PINK"), (afterShorter.GetProperty("start_time").GetString(), afterShorter.GetProperty("end_time").GetString(), afterShorter.GetProperty("duration_minutes").GetInt32(), afterShorter.GetProperty("wristband_color").GetString()));
        Assert.Equal([1, 2], afterShorter.GetProperty("weekdays").EnumerateArray().Select(d => d.GetInt32()));
        var afterUntouched = (await untouched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("PINK", false), (afterUntouched.GetProperty("wristband_color").GetString(), afterUntouched.GetProperty("is_active").GetBoolean()));
        var afterCleared = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("10:00", 60), (afterCleared.GetProperty("start_time").GetString(), afterCleared.GetProperty("duration_minutes").GetInt32()));
        Assert.Equal(JsonValueKind.Null, afterCleared.GetProperty("weekdays").ValueKind);
    }

    [Fact]
    public async Task Update_RefusesWhatIsInvalidOrUnknown()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotUpdateErrors");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var slot = await manager.CreateSlotAsync("09:30", "11:30");

        using var inverted = await manager.PutAsJsonAsync($"{Slots}/{slot.Id()}", new { end_time = "09:00" });
        using var invalid = await manager.PutAsJsonAsync($"{Slots}/{slot.Id()}", new { start_time = (string?)null, wristband_color = "X", is_active = (bool?)null });
        using var missing = await manager.PutAsJsonAsync($"{Slots}/{Guid.CreateVersion7()}", new { is_active = true });
        using var otherTenant = await foreign.PutAsJsonAsync($"{Slots}/{slot.Id()}", new { is_active = false });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, inverted.StatusCode);
        Assert.Equal("slot_invalid", await inverted.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.Equal("validation_failed", invalidBody.GetProperty("code").GetString());
        Assert.All(new[] { "start_time", "wristband_color", "is_active" }, key => Assert.True(invalidBody.HasError(key), key));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("adventure_parks_slot_not_found", await missing.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, otherTenant.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesASlotWithoutOpenBookings_AndRefusesOneThatHasThem()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotDelete");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await manager.StockHarnessesAsync("ADULT", 2, "AD");
        var free = await manager.CreateSlotAsync("09:30", "11:30");
        var busy = await manager.CreateSlotAsync("12:00", "13:00");
        var ticket = await manager.BookAsync(busy.Id(), AdventureParksDeskSupport.Tomorrow(), ("ADULT", 1));

        using var foreignDelete = await foreign.DeleteAtAsync($"{Slots}/{free.Id()}");
        using var removed = await manager.DeleteAtAsync($"{Slots}/{free.Id()}");
        using var again = await manager.DeleteAtAsync($"{Slots}/{free.Id()}");
        using var refused = await manager.DeleteAtAsync($"{Slots}/{busy.Id()}");
        using var noShow = await manager.DeskAsync(ticket.Id(), "no-show");
        using var afterNoShow = await manager.DeleteAtAsync($"{Slots}/{busy.Id()}");
        using var list = await manager.GetAtAsync(Slots);

        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("slot_has_tickets", await refused.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.OK, noShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, afterNoShow.StatusCode);
        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Availability_CountsTheHarnessesOfEverySizeAndTheVisitorsOnTheCourse()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotAvailability");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var day = AdventureParksDeskSupport.Tomorrow();
        _ = await manager.StockHarnessesAsync("ADULT", 3, "AD");
        _ = await manager.StockHarnessesAsync("JUNIOR", 1, "JR");
        var morning = await manager.CreateSlotAsync("09:30", "11:30");
        var afternoon = await manager.CreateSlotAsync("14:00", "15:00");
        var closed = await manager.CreateSlotAsync("17:00", "18:00", ("is_active", false));
        var overlapping = await manager.CreateSlotAsync("10:00", "11:00");
        _ = await manager.BookAsync(morning.Id(), day, ("ADULT", 2));

        using var response = await reader.GetAtAsync($"{Slots}/availability?date={day.Iso()}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(day.Iso(), data.GetProperty("date").GetString());
        var rows = data.GetProperty("slots").EnumerateArray().ToDictionary(s => s.Id(), StringComparer.Ordinal);
        Assert.Equal(4, rows.Count);
        Assert.Equal((3, 2, 1), Stock(rows[morning.Id()], "ADULT"));
        Assert.Equal((3, 2, 1), Stock(rows[overlapping.Id()], "ADULT"));
        Assert.Equal((3, 0, 3), Stock(rows[afternoon.Id()], "ADULT"));
        Assert.Equal((1, 0, 1), Stock(rows[afternoon.Id()], "JUNIOR"));
        Assert.Equal((0, 0, 0), Stock(rows[afternoon.Id()], "BABY"));
        Assert.True(rows[afternoon.Id()].GetProperty("is_open").GetBoolean());
        Assert.False(rows[closed.Id()].GetProperty("is_open").GetBoolean());
        Assert.Equal(0, rows[morning.Id()].GetProperty("active_visitors").GetInt32());
    }

    [Fact]
    public async Task Availability_ShowsTheVisitorsOnTheCourse_AndDefaultsToToday()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotActive");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var today = AdventureParksTestSupport.Today();
        _ = await manager.StockHarnessesAsync("ADULT", 2, "AD");
        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var ticket = await manager.BookAsync(slot.Id(), today, ("ADULT", 2));
        var visitors = await factory.SeedVisitorsAsync(world, ticket.Id(), ["ADULT", "ADULT"]);
        _ = await manager.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = visitors[0], barcode = "AD-000001" });
        _ = await manager.DeskAsync(ticket.Id(), "assign-ppe", new { participant_id = visitors[1], barcode = "AD-000002" });
        _ = await manager.DeskAsync(ticket.Id(), "start-course");

        using var response = await manager.GetAtAsync($"{Slots}/availability");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(today.Iso(), data.GetProperty("date").GetString());
        var row = data.GetProperty("slots").EnumerateArray().Single();
        Assert.Equal(2, row.GetProperty("active_visitors").GetInt32());
        Assert.Equal((2, 2, 0), Stock(row, "ADULT"));
    }

    [Theory]
    [InlineData("2026/01/01")]
    [InlineData("tomorrow")]
    [InlineData("2026-13-40")]
    public async Task Availability_RejectsAMalformedDate(string date)
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotAvailabilityDate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAtAsync($"{Slots}/availability?date={Uri.EscapeDataString(date)}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("date"));
    }

    [Fact]
    public async Task Availability_IsPerTenant()
    {
        var world = await factory.SeedAdventureParksWorldAsync("SlotAvailabilityTenant");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await manager.StockHarnessesAsync("ADULT", 2, "AD");
        _ = await manager.CreateSlotAsync("09:30", "11:30");

        using var response = await foreign.GetAtAsync($"{Slots}/availability");

        Assert.Empty((await response.ReadJsonAsync()).GetProperty("data").GetProperty("slots").EnumerateArray());
    }

    private static (int Total, int Booked, int Remaining) Stock(JsonElement slot, string size)
    {
        var stock = slot.GetProperty("stock").GetProperty(size);
        return (stock.GetProperty("total").GetInt32(), stock.GetProperty("booked").GetInt32(), stock.GetProperty("remaining").GetInt32());
    }
}
