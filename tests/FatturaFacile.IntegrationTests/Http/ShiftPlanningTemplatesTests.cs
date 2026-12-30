// <copyright file="ShiftPlanningTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ShiftPlanningTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The shift templates of the roster scheduler over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ShiftPlanningTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Templates = Roster + "/templates";

    /// <summary>The templates are listed by start time and code, with their times as HH:mm.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_AreListed_ByStartTimeAndCode()
    {
        var world = await factory.SeedPurchasesWorldAsync("TemplatesList");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await owner.GetAtAsync(Templates);
        var body = await response.ReadJsonAsync();
        var rows = body.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["EARLY", "OLD", "LATE", "NIGHT"], body.Strings("code"));
        Assert.Equal(seed.Early.ToString(), rows[0].Id());
        Assert.Equal("06:00", rows[0].GetProperty("start_time").GetString());
        Assert.Equal("14:00", rows[0].GetProperty("end_time").GetString());
        Assert.Equal("06:00", rows[3].GetProperty("end_time").GetString());
        Assert.Equal(30, rows[0].GetProperty("break_minutes").GetInt32());
        Assert.Equal("#1890FF", rows[0].GetProperty("color_hex").GetString());
        Assert.Equal("EARLY it", rows[0].GetProperty("name").GetProperty("it").GetString());
        Assert.True(rows[0].GetProperty("night_surcharge_applicable").GetBoolean());
        Assert.False(rows[0].GetProperty("is_on_call").GetBoolean());
        Assert.True(rows[0].GetProperty("is_active").GetBoolean());
        Assert.False(rows[1].GetProperty("is_active").GetBoolean());

        using var byMember = await member.GetAtAsync(Templates);
        using var byReader = await reader.GetAtAsync(Templates);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
    }

    /// <summary>A template is created with defaults for the optional fields and can then be used for shifts; its code is unique in the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_StoresTheTemplate_WithDefaults_AndAUniqueCode()
    {
        var world = await factory.SeedPurchasesWorldAsync("TemplatesCreate");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var minimal = await owner.PostAsJsonAsync(Templates, Body("SPLIT", "09:00", "13:00"));
        var data = (await minimal.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, minimal.StatusCode);
        Assert.Equal("SPLIT", data.GetProperty("code").GetString());
        Assert.Equal("Split en", data.GetProperty("name").GetProperty("en").GetString());
        Assert.Equal("Geteilt", data.GetProperty("name").GetProperty("de").GetString());
        Assert.Equal(0, data.GetProperty("break_minutes").GetInt32());
        Assert.Equal("#1890FF", data.GetProperty("color_hex").GetString());
        Assert.True(data.GetProperty("night_surcharge_applicable").GetBoolean());
        Assert.False(data.GetProperty("is_on_call").GetBoolean());
        Assert.True(data.GetProperty("is_active").GetBoolean());

        using var full = await owner.PostAsJsonAsync(Templates, new
        {
            code = "ONCALL",
            name = new { it = "Reperibilita", de = "Bereitschaft", fr = "Astreinte", en = "On call" },
            start_time = "20:00",
            end_time = "08:00",
            break_minutes = 240,
            color_hex = "#aBc123",
            night_surcharge_applicable = false,
            is_on_call = true,
            is_active = false,
        });
        var fullData = (await full.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, full.StatusCode);
        Assert.Equal(240, fullData.GetProperty("break_minutes").GetInt32());
        Assert.Equal("#aBc123", fullData.GetProperty("color_hex").GetString());
        Assert.False(fullData.GetProperty("night_surcharge_applicable").GetBoolean());
        Assert.True(fullData.GetProperty("is_on_call").GetBoolean());
        Assert.False(fullData.GetProperty("is_active").GetBoolean());

        using var duplicate = await owner.PostAsJsonAsync(Templates, Body("SPLIT", "10:00", "14:00"));
        using var existing = await owner.PostAsJsonAsync(Templates, Body("EARLY", "10:00", "14:00"));
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        Assert.True((await existing.ReadJsonAsync()).HasError("code"));

        using var used = await owner.PostAsJsonAsync($"{Roster}/assignments", new { roster_schedule_period_id = seed.Draft, shift_date = "2098-03-03", shift_template_id = data.Id() });
        Assert.Equal(HttpStatusCode.Created, used.StatusCode);
        using var inactive = await owner.PostAsJsonAsync($"{Roster}/assignments", new { roster_schedule_period_id = seed.Draft, shift_date = "2098-03-03", shift_template_id = fullData.Id() });
        Assert.Equal(HttpStatusCode.NotFound, inactive.StatusCode);
    }

    /// <summary>The body of a template is validated field by field; only planners may write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Create_ValidatesTheBody_AndTheAccess()
    {
        var world = await factory.SeedPurchasesWorldAsync("TemplatesInvalid");
        _ = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await owner.PostAsJsonAsync(Templates, new { });
        using var wrongTypes = await owner.PostAsJsonAsync(Templates, new
        {
            code = 7,
            name = "Early",
            start_time = 600,
            end_time = true,
            break_minutes = "long",
            color_hex = 1,
            night_surcharge_applicable = "maybe",
            is_on_call = "maybe",
            is_active = "maybe",
        });
        using var nested = await owner.PostAsJsonAsync(Templates, new { code = "X", name = new { it = 1, de = "a", fr = "b", en = "c" }, start_time = "06:00", end_time = "14:00" });
        using var invalid = await owner.PostAsJsonAsync(Templates, new
        {
            code = new string('c', 33),
            name = new { it = new string('n', 121), de = "a", fr = " ", en = "c" },
            start_time = "6:00",
            end_time = "24:00",
            break_minutes = 241,
            color_hex = "#12345",
        });
        using var same = await owner.PostAsJsonAsync(Templates, Body("SAME", "06:00", "06:00"));
        using var negative = await owner.PostAsJsonAsync(Templates, new { code = "NEG", name = new { it = "a", de = "b", fr = "c", en = "d" }, start_time = "06:00", end_time = "14:00", break_minutes = -1 });
        using var byMember = await member.PostAsJsonAsync(Templates, Body("MEMBER", "06:00", "14:00"));

        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "start_time", "end_time" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var wrongErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "start_time", "end_time", "break_minutes", "color_hex", "night_surcharge_applicable", "is_on_call", "is_active" })
        {
            Assert.True(wrongErrors.HasError(key), key);
        }

        Assert.True((await nested.ReadJsonAsync()).HasError("name.it"));
        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "code", "name.it", "name.fr", "start_time", "end_time", "break_minutes", "color_hex" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        Assert.True((await same.ReadJsonAsync()).HasError("end_time"));
        Assert.True((await negative.ReadJsonAsync()).HasError("break_minutes"));
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
    }

    /// <summary>A template is replaced as a whole: omitted options go back to their defaults and its own code stays valid.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_ReplacesTheTemplate()
    {
        var world = await factory.SeedPurchasesWorldAsync("TemplatesUpdate");
        var seed = await factory.SeedRosterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var updated = await owner.PutAsJsonAsync($"{Templates}/{seed.Early}", new
        {
            code = "EARLY",
            name = new { it = "Mattina", de = "Frueh", fr = "Matin", en = "Morning" },
            start_time = "05:30",
            end_time = "13:30",
            break_minutes = 45,
            color_hex = "#00FF00",
            night_surcharge_applicable = false,
            is_on_call = true,
            is_active = false,
        });
        var data = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(seed.Early.ToString(), data.Id());
        Assert.Equal("05:30", data.GetProperty("start_time").GetString());
        Assert.Equal("Morning", data.GetProperty("name").GetProperty("en").GetString());
        Assert.Equal(45, data.GetProperty("break_minutes").GetInt32());
        Assert.False(data.GetProperty("is_active").GetBoolean());
        Assert.True(data.GetProperty("is_on_call").GetBoolean());

        using var reset = await owner.PutAsJsonAsync($"{Templates}/{seed.Early}", Body("EARLY2", "06:00", "14:00"));
        var resetData = (await reset.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
        Assert.Equal("EARLY2", resetData.GetProperty("code").GetString());
        Assert.Equal(0, resetData.GetProperty("break_minutes").GetInt32());
        Assert.Equal("#1890FF", resetData.GetProperty("color_hex").GetString());
        Assert.True(resetData.GetProperty("is_active").GetBoolean());
        Assert.True(resetData.GetProperty("night_surcharge_applicable").GetBoolean());
        Assert.False(resetData.GetProperty("is_on_call").GetBoolean());

        using var taken = await owner.PutAsJsonAsync($"{Templates}/{seed.Early}", Body("LATE", "06:00", "14:00"));
        using var unknown = await owner.PutAsJsonAsync($"{Templates}/{Guid.NewGuid()}", Body("NEW", "06:00", "14:00"));
        using var invalid = await owner.PutAsJsonAsync($"{Templates}/{seed.Early}", new { });
        using var byMember = await member.PutAsJsonAsync($"{Templates}/{seed.Early}", Body("EARLY2", "06:00", "14:00"));
        Assert.True((await taken.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("roster_template_not_found", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
    }

    private static object Body(string code, string start, string end) => new
    {
        code,
        name = new { it = "Diviso", de = "Geteilt", fr = "Divise", en = "Split en" },
        start_time = start,
        end_time = end,
    };
}
