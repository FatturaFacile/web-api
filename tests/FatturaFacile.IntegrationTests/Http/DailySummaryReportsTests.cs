// <copyright file="DailySummaryReportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The daily summary report endpoints: preview, on-demand and test dispatch, delivery history and the audit trail.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class DailySummaryReportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ReportsTestSupport.DailySummaryRoot;

    [Fact]
    public async Task Preview_RendersTheMailAndTheStructuredSummary()
    {
        // The catalog world keeps the currency of a Swiss company; the invoicing one moves it to EUR
        var world = await factory.SeedCatalogWorldAsync("DsPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await client.PutAsJsonAsync(ReportsTestSupport.SettingsRoute, new
        {
            timezone = "Europe/Zurich",
            default_frequency = "daily",
            default_send_time = "07:00",
            primary_color = "#112233",
            secondary_color = "#445566",
            custom_header_html = "<p>HEADER-MARK</p>",
            enabled_modules = new[] { "billing", "crm", "news" },
            rate_limit_per_hour = 100,
        });

        using var response = await client.GetAtAsync(Root + "/preview?language=en&include_crm=0&include_insights=true");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        var html = data.GetProperty("html").GetString()!;
        Assert.Contains("HEADER-MARK", html, StringComparison.Ordinal);
        Assert.Contains("#112233", html, StringComparison.Ordinal);
        Assert.Contains("<html", html, StringComparison.Ordinal);
        Assert.False(string.IsNullOrWhiteSpace(data.GetProperty("text").GetString()));
        var summary = data.GetProperty("summary");
        Assert.Equal("en", summary.GetProperty("locale").GetString());
        Assert.Equal("CHF", summary.GetProperty("currency").GetString());
        Assert.Equal("Europe/Zurich", summary.GetProperty("timezone").GetString());
        Assert.Equal(["billing", "news"], summary.GetProperty("enabled_modules").EnumerateArray().Select(e => e.GetString()!));
        Assert.Equal(world.Tenant, summary.GetProperty("tenant").GetProperty("id").GetGuid());
        Assert.Equal(world.OwnerEmail, summary.GetProperty("user").GetProperty("email").GetString());
        Assert.False(summary.GetProperty("sections").GetProperty("billing").GetProperty("available").GetBoolean());
    }

    [Fact]
    public async Task Preview_FollowsTheStoredPreference_WhenNothingIsSent()
    {
        var world = await factory.SeedInvoicingWorldAsync("DsPreviewPref");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await client.PutAsJsonAsync(ReportsTestSupport.PreferencesRoute, ReportsTestSupport.PreferenceBody(language: "fr-CH"));

        using var response = await client.GetAtAsync(Root + "/preview");
        using var all = await client.GetAtAsync(Root + "/preview?include_deadlines=1&include_calendar=on&include_support=yes&include_insights=true&include_dashboard=false");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var summary = (await response.ReportDataAsync()).GetProperty("summary");
        Assert.Equal("fr-CH", summary.GetProperty("locale").GetString());
        Assert.Equal(["dashboard", "billing", "crm", "inventory", "news"], summary.GetProperty("enabled_modules").EnumerateArray().Select(e => e.GetString()!));
        var forced = (await all.ReportDataAsync()).GetProperty("summary").GetProperty("enabled_modules").EnumerateArray().Select(e => e.GetString()!).ToList();
        Assert.Equal(["billing", "deadlines", "crm", "calendar", "inventory", "support", "news", "insights"], forced);
    }

    [Fact]
    public async Task Preview_WithoutAPreference_IncludesEverySectionInTheLanguageOfTheCompany()
    {
        var world = await factory.SeedInvoicingWorldAsync("DsPreviewNone");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root + "/preview");
        using var invalid = await client.GetAtAsync(Root + "/preview?language=es");

        var summary = (await response.ReportDataAsync()).GetProperty("summary");
        Assert.Equal("it-CH", summary.GetProperty("locale").GetString());
        Assert.Equal(9, summary.GetProperty("enabled_modules").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("language"));
    }

    [Fact]
    public async Task SendNow_QueuesAReportForTheCaller_AndRecordsIt()
    {
        var world = await factory.SeedInvoicingWorldAsync("DsNow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = new StringContent(string.Empty, System.Text.Encoding.UTF8, "application/json");
        using var withoutBody = await client.PostAsync(new Uri(Root + "/send-now", UriKind.Relative), empty);
        using var withBody = await client.PostAsJsonAsync(Root + "/send-now", new { user_id = world.Owner });
        using var logs = await client.GetAtAsync(Root + "/audit-logs");

        Assert.Equal(HttpStatusCode.Accepted, withoutBody.StatusCode);
        var queued = await withoutBody.ReportDataAsync();
        Assert.True(queued.GetProperty("queued").GetBoolean());
        Assert.Equal(world.OwnerEmail, queued.GetProperty("recipient_email").GetString(), ignoreCase: true);
        Assert.False(queued.GetProperty("is_test").GetBoolean());
        Assert.Equal(HttpStatusCode.Accepted, withBody.StatusCode);
        var data = await logs.ReportDataAsync();
        var deliveries = data.GetProperty("deliveries").EnumerateArray().ToList();
        Assert.Equal(2, deliveries.Count);
        Assert.All(deliveries, d => Assert.Equal("queued", d.GetProperty("status").GetString()));
        Assert.All(deliveries, d => Assert.StartsWith("manual-", d.GetProperty("period_key").GetString(), StringComparison.Ordinal));
        Assert.Equal(2, data.GetProperty("audit_logs").EnumerateArray().Count(e => e.IsEvent("report_queued")));
        var meta = (await logs.ReadJsonAsync()).GetProperty("meta");
        Assert.Equal(2, meta.GetProperty("deliveries_total").GetInt32());
        Assert.Equal(2, meta.GetProperty("audit_total").GetInt32());
        Assert.NotEqual(Guid.Empty, await client.PreferenceIdAsync());
    }

    [Fact]
    public async Task SendNow_ForAnotherMember_NeedsAnAdministrator_AndAMemberOfTheCompany()
    {
        var world = await factory.SeedInvoicingWorldAsync("DsOther");
        var other = await factory.SeedInvoicingWorldAsync("DsOtherForeign");
        var (adminId, adminEmail) = await factory.AddMemberAsync(world.Tenant, "DsAdmin", TenantRoles.Admin);
        var (memberId, memberEmail) = await factory.AddMemberAsync(world.Tenant, "DsMember", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        using var ownerForMember = await owner.PostAsJsonAsync(Root + "/send-now", new { user_id = memberId });
        using var adminForOwner = await admin.PostAsJsonAsync(Root + "/send-now", new { user_id = world.Owner });
        using var memberForOwner = await member.PostAsJsonAsync(Root + "/send-now", new { user_id = world.Owner });
        using var memberForSelf = await member.PostAsJsonAsync(Root + "/send-now", new { user_id = memberId });
        using var foreignUser = await owner.PostAsJsonAsync(Root + "/send-now", new { user_id = other.Owner });
        using var unknownUser = await admin.PostAsJsonAsync(Root + "/send-now", new { user_id = Guid.NewGuid() });
        using var malformed = await owner.PostAsJsonAsync(Root + "/send-now", new { user_id = "not-a-uuid" });
        using var memberLogs = await member.GetAtAsync(Root + "/audit-logs");

        Assert.Equal(HttpStatusCode.Accepted, ownerForMember.StatusCode);
        Assert.Equal(memberEmail, (await ownerForMember.ReportDataAsync()).GetProperty("recipient_email").GetString(), ignoreCase: true);
        Assert.Equal(HttpStatusCode.Accepted, adminForOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberForOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, memberForSelf.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUser.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownUser.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.NotEqual(Guid.Empty, adminId);
        var own = (await memberLogs.ReportDataAsync()).GetProperty("deliveries").EnumerateArray().ToList();
        Assert.Equal(2, own.Count);
        Assert.All(own, d => Assert.Equal(memberId, d.GetProperty("user_id").GetGuid()));
    }

    [Fact]
    public async Task SendNow_RefusesARecipientOnTheSuppressionList()
    {
        var world = await factory.SeedInvoicingWorldAsync("DsBlocked");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var blocked = await client.PostAsJsonAsync(ReportsTestSupport.BlacklistRoute, new { email = world.OwnerEmail, reason = "manual" });
        var (_, globalEmail) = await factory.AddMemberAsync(world.Tenant, "DsGlobal", TenantRoles.Member);
        _ = await factory.AddGlobalBlacklistEntryAsync(globalEmail);
        using var globalMember = await factory.CreateBearerClientAsync(globalEmail);

        using var refused = await client.PostAsJsonAsync(Root + "/send-now", new { });
        using var refusedGlobal = await globalMember.PostAsJsonAsync(Root + "/send-now", new { });
        using var logs = await client.GetAtAsync(Root + "/audit-logs");

        Assert.Equal(HttpStatusCode.Created, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refusedGlobal.StatusCode);
        Assert.Equal(0, (await logs.ReportDataAsync()).GetProperty("deliveries").GetArrayLength());
    }

    [Fact]
    public async Task SendTest_QueuesATestReport_AndAllowsFiveEveryFiveMinutes()
    {
        var world = await factory.SeedInvoicingWorldAsync("DsTest");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var statuses = new List<HttpStatusCode>();
        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var response = await client.PostAsync(new Uri(Root + "/send-test", UriKind.Relative), content: null);
            statuses.Add(response.StatusCode);
            if (attempt == 0)
            {
                var data = await response.ReportDataAsync();
                Assert.True(data.GetProperty("is_test").GetBoolean());
                Assert.True(data.GetProperty("queued").GetBoolean());
            }
        }

        using var limited = await client.PostAsync(new Uri(Root + "/send-test", UriKind.Relative), content: null);
        using var logs = await client.GetAtAsync(Root + "/audit-logs");

        Assert.All(statuses, s => Assert.Equal(HttpStatusCode.Accepted, s));
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.True(limited.Headers.Contains("Retry-After"));
        var deliveries = (await logs.ReportDataAsync()).GetProperty("deliveries").EnumerateArray().ToList();
        Assert.Equal(5, deliveries.Count);
        Assert.All(deliveries, d => Assert.StartsWith("test-", d.GetProperty("period_key").GetString(), StringComparison.Ordinal));
        Assert.All(deliveries, d => Assert.True(d.GetProperty("is_test").GetBoolean()));
    }

    [Fact]
    public async Task AuditLogs_ShowEverythingToAdministrators_AndPageTheResults()
    {
        var world = await factory.SeedInvoicingWorldAsync("DsLogs");
        var other = await factory.SeedInvoicingWorldAsync("DsLogsOther");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "DsLogMember", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        for (var i = 0; i < 17; i++)
        {
            using var queued = await owner.PostAsJsonAsync(Root + "/send-now", new { });
            Assert.Equal(HttpStatusCode.Accepted, queued.StatusCode);
        }

        using var memberQueued = await member.PostAsJsonAsync(Root + "/send-now", new { });
        _ = await stranger.QueueDeliveryAsync();
        using var first = await owner.GetAtAsync(Root + "/audit-logs");
        using var second = await owner.GetAtAsync(Root + "/audit-logs?deliveries_page=2&audit_page=2");
        using var own = await member.GetAtAsync(Root + "/audit-logs");
        using var invalid = await owner.GetAtAsync(Root + "/audit-logs?deliveries_page=0");
        using var malformed = await owner.GetAtAsync(Root + "/audit-logs?audit_page=abc");

        Assert.Equal(HttpStatusCode.Accepted, memberQueued.StatusCode);
        var firstData = await first.ReportDataAsync();
        Assert.Equal(15, firstData.GetProperty("deliveries").GetArrayLength());
        Assert.Equal(18, (await first.ReadJsonAsync()).GetProperty("meta").GetProperty("deliveries_total").GetInt32());
        Assert.Equal(18, (await first.ReadJsonAsync()).GetProperty("meta").GetProperty("audit_total").GetInt32());
        var secondData = await second.ReportDataAsync();
        Assert.Equal(3, secondData.GetProperty("deliveries").GetArrayLength());
        Assert.Equal(0, secondData.GetProperty("audit_logs").GetArrayLength());
        var mine = await own.ReportDataAsync();
        Assert.Equal(1, mine.GetProperty("deliveries").GetArrayLength());
        Assert.Equal(1, mine.GetProperty("audit_logs").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
    }

    [Fact]
    public async Task Access_NeedsASignedInUser()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var preview = await anonymous.GetAtAsync(Root + "/preview");
        using var now = await anonymous.PostAsJsonAsync(Root + "/send-now", new { });
        using var test = await anonymous.PostAsJsonAsync(Root + "/send-test", new { });
        using var logs = await anonymous.GetAtAsync(Root + "/audit-logs");

        Assert.Equal(HttpStatusCode.Unauthorized, preview.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, now.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, test.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, logs.StatusCode);
    }
}
