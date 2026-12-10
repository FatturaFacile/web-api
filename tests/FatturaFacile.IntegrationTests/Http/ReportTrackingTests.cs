// <copyright file="ReportTrackingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The public tracking and unsubscribe links of the report mails: signature, tracking, redirect and suppression.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReportTrackingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/reports";

    [Fact]
    public async Task Open_WithASignedLink_ServesThePixel_AndRecordsTheOpen()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrOpen");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var delivery = await owner.QueueDeliveryAsync();
        var link = factory.Sign($"{Root}/track/open/{delivery}");

        using var first = await anonymous.GetAtAsync(link);
        using var second = await anonymous.GetAtAsync(link);
        using var logs = await owner.GetAtAsync(ReportsTestSupport.DailySummaryRoot + "/audit-logs");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("image/gif", first.Content.Headers.ContentType?.MediaType);
        Assert.Equal("GIF89a", System.Text.Encoding.ASCII.GetString((await first.Content.ReadAsByteArrayAsync())[..6]));
        Assert.Contains("no-store", first.Headers.CacheControl?.ToString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var data = await logs.ReportDataAsync();
        var row = data.GetProperty("deliveries")[0];
        Assert.Equal(2, row.GetProperty("open_count").GetInt32());
        Assert.Equal("opened", row.GetProperty("status").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, row.GetProperty("opened_at").ValueKind);
        Assert.Equal(2, data.GetProperty("audit_logs").EnumerateArray().Count(e => e.IsEvent("email_opened")));
    }

    [Fact]
    public async Task Open_RefusesAnUnsignedOrAlteredLink_AndIgnoresAnUnknownDelivery()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrOpenBad");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var delivery = await owner.QueueDeliveryAsync();
        var signed = factory.Sign($"{Root}/track/open/{delivery}");
        var otherDelivery = Guid.NewGuid();

        using var unsigned = await anonymous.GetAtAsync($"{Root}/track/open/{delivery}");
        using var wrongTarget = await anonymous.GetAtAsync(signed.Replace(delivery.ToString(), otherDelivery.ToString(), StringComparison.Ordinal));
        using var unknown = await anonymous.GetAtAsync(factory.Sign($"{Root}/track/open/{otherDelivery}"));
        using var notAUuid = await anonymous.GetAtAsync(factory.Sign($"{Root}/track/open/abc"));
        using var logs = await owner.GetAtAsync(ReportsTestSupport.DailySummaryRoot + "/audit-logs");

        Assert.Equal(HttpStatusCode.Forbidden, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, wrongTarget.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, notAUuid.StatusCode);
        Assert.Equal(0, (await logs.ReportDataAsync()).GetProperty("deliveries")[0].GetProperty("open_count").GetInt32());
    }

    [Fact]
    public async Task Click_RecordsTheClick_AndRedirectsToAnAllowedPage()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrClick");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var delivery = await owner.QueueDeliveryAsync();
        var path = $"{Root}/track/click/{delivery}";

        using var allowed = await anonymous.GetAtAsync(factory.Sign(path, new Dictionary<string, string> { ["target"] = "/crm/contacts/7" }));
        using var external = await anonymous.GetAtAsync(factory.Sign(path, new Dictionary<string, string> { ["target"] = "https://evil.test/phish" }));
        using var missing = await anonymous.GetAtAsync(factory.Sign(path));
        using var unsigned = await anonymous.GetAtAsync(path + "?target=/crm");
        using var unknown = await anonymous.GetAtAsync(factory.Sign($"{Root}/track/click/{Guid.NewGuid()}", new Dictionary<string, string> { ["target"] = "/inventory" }));
        using var logs = await owner.GetAtAsync(ReportsTestSupport.DailySummaryRoot + "/audit-logs");

        Assert.Equal(HttpStatusCode.Found, allowed.StatusCode);
        Assert.Equal("https://localhost:4200/crm/contacts/7", allowed.Headers.Location?.ToString());
        Assert.Equal("https://localhost:4200/dashboard", external.Headers.Location?.ToString());
        Assert.Equal("https://localhost:4200/dashboard", missing.Headers.Location?.ToString());
        Assert.Equal(HttpStatusCode.Forbidden, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Found, unknown.StatusCode);
        Assert.Equal("https://localhost:4200/inventory", unknown.Headers.Location?.ToString());
        var data = await logs.ReportDataAsync();
        var row = data.GetProperty("deliveries")[0];
        Assert.Equal(3, row.GetProperty("click_count").GetInt32());
        Assert.Equal("clicked", row.GetProperty("status").GetString());
        Assert.Equal(3, data.GetProperty("audit_logs").EnumerateArray().Count(e => e.IsEvent("link_clicked")));
    }

    [Fact]
    public async Task Unsubscribe_SwitchesTheReportOff_AndSuppressesTheAddress()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrUnsub");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var saved = await owner.PutAsJsonAsync(ReportsTestSupport.PreferencesRoute, ReportsTestSupport.PreferenceBody());
        var preference = await owner.PreferenceIdAsync();
        var path = $"{Root}/unsubscribe/{preference}";

        using var get = await anonymous.GetAtAsync(factory.Sign(path));
        using var post = await anonymous.PostAsync(new Uri(factory.Sign(path), UriKind.Relative), content: null);
        using var show = await owner.GetAtAsync(ReportsTestSupport.PreferencesRoute);
        using var blacklist = await owner.GetAtAsync(ReportsTestSupport.BlacklistRoute);
        using var logs = await owner.GetAtAsync(ReportsTestSupport.DailySummaryRoot + "/audit-logs");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var data = await get.ReportDataAsync();
        Assert.True(data.GetProperty("unsubscribed").GetBoolean());
        Assert.Equal(preference, data.GetProperty("preference_id").GetGuid());
        Assert.Equal(HttpStatusCode.OK, post.StatusCode);
        var stored = (await show.ReportDataAsync()).GetProperty("preference");
        Assert.False(stored.GetProperty("enabled").GetBoolean());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, stored.GetProperty("unsubscribed_at").ValueKind);
        var entries = (await blacklist.ReportDataAsync()).EnumerateArray().ToList();
        var entry = Assert.Single(entries, e => string.Equals(e.GetProperty("email").GetString(), world.OwnerEmail, StringComparison.OrdinalIgnoreCase));
        Assert.Equal("unsubscribed", entry.GetProperty("reason").GetString());
        Assert.Equal("One-click unsubscribe from scheduled ERP daily report", entry.GetProperty("notes").GetString());
        Assert.Equal(2, (await logs.ReportDataAsync()).GetProperty("audit_logs").EnumerateArray().Count(e => e.IsEvent("unsubscribed")));
        using var sendNow = await owner.PostAsJsonAsync(ReportsTestSupport.DailySummaryRoot + "/send-now", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sendNow.StatusCode);
    }

    [Fact]
    public async Task Unsubscribe_RefusesAnInvalidSignature_AndAnUnknownPreference()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrUnsubBad");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var saved = await owner.PutAsJsonAsync(ReportsTestSupport.PreferencesRoute, ReportsTestSupport.PreferenceBody());
        var preference = await owner.PreferenceIdAsync();

        using var unsigned = await anonymous.GetAtAsync($"{Root}/unsubscribe/{preference}");
        using var tampered = await anonymous.GetAtAsync(factory.Sign($"{Root}/unsubscribe/{preference}") + "0");
        using var unknown = await anonymous.GetAtAsync(factory.Sign($"{Root}/unsubscribe/{Guid.NewGuid()}"));
        using var show = await owner.GetAtAsync(ReportsTestSupport.PreferencesRoute);

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, tampered.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.True((await show.ReportDataAsync()).GetProperty("preference").GetProperty("enabled").GetBoolean());
    }
}
