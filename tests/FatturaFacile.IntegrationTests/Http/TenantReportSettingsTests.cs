// <copyright file="TenantReportSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The company settings of the scheduled reports: defaults, save, validation, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TenantReportSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ReportsTestSupport.SettingsRoute;

    [Fact]
    public async Task Show_WithoutSavedSettings_ReturnsTheDefaultsOfTheCountry()
    {
        var world = await factory.SeedInvoicingWorldAsync("StDefault");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.Equal(JsonValueKind.Null, data.GetProperty("id").ValueKind);
        Assert.Equal(world.Tenant, data.GetProperty("tenant_id").GetGuid());
        Assert.Equal("Europe/Zurich", data.GetProperty("timezone").GetString());
        Assert.Equal("daily", data.GetProperty("default_frequency").GetString());
        Assert.Equal("#1890ff", data.GetProperty("primary_color").GetString());
        Assert.Equal(1000, data.GetProperty("rate_limit_per_hour").GetInt32());
        Assert.Equal(9, data.GetProperty("enabled_modules").GetArrayLength());
    }

    [Fact]
    public async Task Update_CreatesTheSettings_ThenReplacesThem_AndAuditsTheChange()
    {
        var world = await factory.SeedInvoicingWorldAsync("StUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PutAsJsonAsync(Root, ReportsTestSupport.SettingsBody());
        using var replaced = await client.PutAsJsonAsync(Root, new
        {
            timezone = "Europe/Zurich",
            default_frequency = "daily",
            default_send_time = "07:00",
            primary_color = "#abcdef",
            secondary_color = "#fedcba",
            enabled_modules = new[] { "crm" },
            rate_limit_per_hour = 10,
        });
        using var show = await client.GetAtAsync(Root);
        using var logs = await client.GetAtAsync(ReportsTestSupport.DailySummaryRoot + "/audit-logs");

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var first = await created.ReportDataAsync();
        Assert.Equal("Europe/Rome", first.GetProperty("timezone").GetString());
        Assert.Equal("monthly", first.GetProperty("default_frequency").GetString());
        Assert.Equal("Acme Reports", first.GetProperty("sender_name").GetString());
        Assert.Equal("<p>Header</p>", first.GetProperty("custom_header_html").GetString());
        Assert.Equal(["billing", "news"], first.GetProperty("enabled_modules").EnumerateArray().Select(e => e.GetString()!));
        Assert.Equal(250, first.GetProperty("rate_limit_per_hour").GetInt32());
        var second = await replaced.ReportDataAsync();
        Assert.Equal(first.Id(), second.Id());
        Assert.Equal(JsonValueKind.Null, second.GetProperty("sender_name").ValueKind);
        Assert.Equal(["crm"], second.GetProperty("enabled_modules").EnumerateArray().Select(e => e.GetString()!));
        var stored = await show.ReportDataAsync();
        Assert.Equal("#abcdef", stored.GetProperty("primary_color").GetString());
        var events = (await logs.ReportDataAsync()).GetProperty("audit_logs").EnumerateArray().Select(e => e.GetProperty("event_type").GetString()).ToList();
        Assert.Equal(2, events.Count(e => string.Equals(e, "tenant_settings_updated", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task Update_ValidatesItsFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("StInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PutAsJsonAsync(Root, new { });
        using var rules = await client.PutAsJsonAsync(Root, new
        {
            timezone = "Mars/Olympus",
            default_frequency = "hourly",
            default_send_time = "7am",
            sender_email = "nope",
            primary_color = "red",
            secondary_color = "#12345",
            enabled_modules = new[] { "billing", "unknown" },
            rate_limit_per_hour = 0,
        });
        using var types = await client.PutAsJsonAsync(Root, new { timezone = 5, enabled_modules = "billing", rate_limit_per_hour = "many" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var required = await empty.ReadJsonAsync();
        required.AssertErrors("timezone", "default_frequency", "enabled_modules", "rate_limit_per_hour");
        var errors = await rules.ReadJsonAsync();
        errors.AssertErrors("timezone", "default_frequency", "default_send_time", "sender_email", "primary_color", "secondary_color", "rate_limit_per_hour");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
    }

    [Fact]
    public async Task Access_ReadingIsOpenToMembers_WritingNeedsTheSystemModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("StAccess");
        var other = await factory.SeedInvoicingWorldAsync("StAccessOther");
        var (_, adminEmail) = await factory.AddMemberAsync(world.Tenant, "StAdmin", TenantRoles.Admin);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "StMember", TenantRoles.Member);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var adminSaved = await admin.PutAsJsonAsync(Root, ReportsTestSupport.SettingsBody());

        using var memberRead = await member.GetAtAsync(Root);
        using var readerRead = await reader.GetAtAsync(Root);
        using var memberWrite = await member.PutAsJsonAsync(Root, ReportsTestSupport.SettingsBody());
        using var readerWrite = await reader.PutAsJsonAsync(Root, ReportsTestSupport.SettingsBody());
        using var foreignRead = await stranger.GetAtAsync(Root);
        using var unauthenticated = await anonymous.GetAtAsync(Root);
        using var unauthenticatedWrite = await anonymous.PutAsJsonAsync(Root, ReportsTestSupport.SettingsBody());

        Assert.Equal(HttpStatusCode.OK, adminSaved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, memberRead.StatusCode);
        Assert.Equal("Europe/Rome", (await memberRead.ReportDataAsync()).GetProperty("timezone").GetString());
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal("Europe/Zurich", (await foreignRead.ReportDataAsync()).GetProperty("timezone").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticatedWrite.StatusCode);
    }
}
