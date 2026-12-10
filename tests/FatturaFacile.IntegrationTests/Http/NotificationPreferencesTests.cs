// <copyright file="NotificationPreferencesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The scheduled report preferences of a user: defaults, save, validation, audit trail and isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class NotificationPreferencesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ReportsTestSupport.PreferencesRoute;

    [Fact]
    public async Task Show_WithoutASavedPreference_ReturnsTheDefaultsAndTheChoices()
    {
        var world = await factory.SeedInvoicingWorldAsync("PrDefault");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        var preference = data.GetProperty("preference");
        Assert.Equal(JsonValueKind.Null, preference.GetProperty("id").ValueKind);
        Assert.Equal(world.Tenant, preference.GetProperty("tenant_id").GetGuid());
        Assert.Equal(world.Owner, preference.GetProperty("user_id").GetGuid());
        Assert.True(preference.GetProperty("enabled").GetBoolean());
        Assert.Equal("daily", preference.GetProperty("frequency").GetString());
        Assert.Equal("07:00", preference.GetProperty("send_time").GetString());
        Assert.Equal("it-CH", preference.GetProperty("language").GetString());
        Assert.True(preference.GetProperty("include_insights").GetBoolean());
        var settings = data.GetProperty("tenant_settings");
        Assert.Equal(JsonValueKind.Null, settings.GetProperty("id").ValueKind);
        Assert.Equal("Europe/Zurich", settings.GetProperty("timezone").GetString());
        Assert.Equal(9, data.GetProperty("available_modules").GetArrayLength());
        Assert.Equal(5, data.GetProperty("supported_languages").GetArrayLength());
        Assert.Equal(["daily", "weekly", "monthly", "custom_cron"], data.GetProperty("frequencies").EnumerateArray().Select(e => e.GetString()!));
    }

    [Fact]
    public async Task Update_CreatesThePreference_ThenReplacesIt_AndRecordsBothInTheAuditTrail()
    {
        var world = await factory.SeedInvoicingWorldAsync("PrUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PutAsJsonAsync(Root, ReportsTestSupport.PreferenceBody());
        using var replaced = await client.PutAsJsonAsync(Root, ReportsTestSupport.PreferenceBody(enabled: false, language: "de-CH"));
        using var show = await client.GetAtAsync(Root);
        using var logs = await client.GetAtAsync(ReportsTestSupport.DailySummaryRoot + "/audit-logs");

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var first = await created.ReportDataAsync();
        Assert.Equal("weekly", first.GetProperty("frequency").GetString());
        Assert.Equal("08:30", first.GetProperty("send_time").GetString());
        Assert.Equal(2, first.GetProperty("day_of_week").GetInt32());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("day_of_month").ValueKind);
        Assert.False(first.GetProperty("include_deadlines").GetBoolean());
        Assert.True(first.GetProperty("include_crm").GetBoolean());
        var second = await replaced.ReportDataAsync();
        Assert.Equal(first.Id(), second.Id());
        Assert.False(second.GetProperty("enabled").GetBoolean());
        Assert.Equal("de-CH", second.GetProperty("language").GetString());
        var stored = (await show.ReportDataAsync()).GetProperty("preference");
        Assert.Equal(first.Id(), stored.Id());
        var events = (await logs.ReportDataAsync()).GetProperty("audit_logs").EnumerateArray().Select(e => e.GetProperty("event_type").GetString()).ToList();
        Assert.Contains("preference_created", events);
        Assert.Contains("preference_updated", events);
    }

    [Fact]
    public async Task Update_KeepsEachUsersPreferenceApart()
    {
        var world = await factory.SeedInvoicingWorldAsync("PrApart");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "PrMember", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        using var ownerSaved = await owner.PutAsJsonAsync(Root, ReportsTestSupport.PreferenceBody(language: "fr-CH"));
        using var memberShow = await member.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, ownerSaved.StatusCode);
        var preference = (await memberShow.ReportDataAsync()).GetProperty("preference");
        Assert.Equal(JsonValueKind.Null, preference.GetProperty("id").ValueKind);
        Assert.Equal("it-CH", preference.GetProperty("language").GetString());
    }

    [Fact]
    public async Task Update_ValidatesItsFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("PrInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PutAsJsonAsync(Root, new { });
        using var rules = await client.PutAsJsonAsync(Root, new
        {
            enabled = true,
            frequency = "custom_cron",
            send_time = "25:61",
            day_of_week = 9,
            day_of_month = 40,
            language = "es-ES",
            include_dashboard = true,
            include_billing = true,
            include_deadlines = true,
            include_crm = true,
            include_calendar = true,
            include_inventory = true,
            include_support = true,
            include_news = true,
            include_insights = true,
        });
        using var types = await client.PutAsJsonAsync(Root, new { enabled = "maybe", send_time = 7 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var required = await empty.ReadJsonAsync();
        required.AssertErrors("enabled", "frequency", "send_time", "language", "include_insights");
        var errors = await rules.ReadJsonAsync();
        errors.AssertErrors("custom_cron", "send_time", "day_of_week", "day_of_month", "language");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
    }

    [Fact]
    public async Task Update_WithAnIdempotencyKey_SavesOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("PrIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "pr-" + Guid.NewGuid().ToString("N");
        using var first = await PutIdempotentAsync(client, key);
        using var replay = await PutIdempotentAsync(client, key);
        using var logs = await client.GetAtAsync(ReportsTestSupport.DailySummaryRoot + "/audit-logs");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        var events = (await logs.ReportDataAsync()).GetProperty("audit_logs").EnumerateArray().Select(e => e.GetProperty("event_type").GetString()).ToList();
        Assert.Single(events, "preference_created");
    }

    [Fact]
    public async Task Access_NeedsASignedInUser()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var show = await anonymous.GetAtAsync(Root);
        using var update = await anonymous.PutAsJsonAsync(Root, ReportsTestSupport.PreferenceBody());

        Assert.Equal(HttpStatusCode.Unauthorized, show.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, update.StatusCode);
    }

    private static Task<HttpResponseMessage> PutIdempotentAsync(HttpClient client, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, Root) { Content = JsonContent.Create(ReportsTestSupport.PreferenceBody()) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }
}
