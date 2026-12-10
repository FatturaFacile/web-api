// <copyright file="ReportsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Domain.Reports;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared helpers of the scheduled ERP report HTTP tests.
/// </summary>
public static class ReportsTestSupport
{
    /// <summary>The root of the daily summary routes.</summary>
    public const string DailySummaryRoot = "/api/v1/reports/daily-summary";

    /// <summary>The route of the notification preferences.</summary>
    public const string PreferencesRoute = "/api/v1/notification-preferences";

    /// <summary>The route of the company report settings.</summary>
    public const string SettingsRoute = "/api/v1/tenant-report-settings";

    /// <summary>The route of the suppression list.</summary>
    public const string BlacklistRoute = "/api/v1/email-blacklist";

    /// <summary>Signs a path like the report mail does.</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="path">The path.</param>
    /// <param name="query">The query parameters, or null.</param>
    /// <returns>The path with the query and the signature.</returns>
    public static string Sign(this ApiFactory factory, string path, IReadOnlyDictionary<string, string>? query = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        using var scope = factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<ReportLinkSigner>().Sign(path, query);
    }

    /// <summary>A complete valid body of the preference update.</summary>
    /// <param name="enabled">Whether the report is sent.</param>
    /// <param name="language">The language.</param>
    /// <returns>The body.</returns>
    public static object PreferenceBody(bool enabled = true, string language = "it-CH") => new
    {
        enabled,
        frequency = "weekly",
        custom_cron = (string?)null,
        send_time = "08:30",
        day_of_week = 2,
        day_of_month = (int?)null,
        language,
        include_dashboard = true,
        include_billing = true,
        include_deadlines = false,
        include_crm = true,
        include_calendar = false,
        include_inventory = true,
        include_support = false,
        include_news = true,
        include_insights = false,
    };

    /// <summary>A complete valid body of the company settings update.</summary>
    /// <returns>The body.</returns>
    public static object SettingsBody() => new
    {
        timezone = "Europe/Rome",
        default_frequency = "monthly",
        default_send_time = "06:45",
        sender_name = "Acme Reports",
        sender_email = "reports@acme.test",
        logo_url = "https://acme.test/logo.png",
        primary_color = "#112233",
        secondary_color = "#445566",
        custom_header_html = "<p>Header</p>",
        custom_footer_html = "<p>Footer</p>",
        enabled_modules = new[] { "news", "billing", "billing" },
        rate_limit_per_hour = 250,
    };

    /// <summary>Queues a report for the caller and returns the delivery that was created.</summary>
    /// <param name="client">The signed-in client.</param>
    /// <returns>The identifier of the newest delivery of the caller.</returns>
    public static Task<Guid> QueueDeliveryAsync(this HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        return QueueDeliveryCoreAsync(client);
    }

    /// <summary>Gets the identifier of the stored preference of the caller.</summary>
    /// <param name="client">The signed-in client.</param>
    /// <returns>The preference identifier.</returns>
    public static Task<Guid> PreferenceIdAsync(this HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PreferenceIdCoreAsync(client);
    }

    /// <summary>Reads the "data" of a response.</summary>
    /// <param name="response">The response.</param>
    /// <returns>The data.</returns>
    public static Task<JsonElement> ReportDataAsync(this HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ReportDataCoreAsync(response);
    }

    /// <summary>Determines whether an audit trail entry is of an event type.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="eventType">The event type.</param>
    /// <returns><see langword="true"/> when the entry has that event type.</returns>
    public static bool IsEvent(this JsonElement entry, string eventType) =>
        string.Equals(entry.GetProperty("event_type").GetString(), eventType, StringComparison.Ordinal);

    /// <summary>Asserts that a validation response reports an error for every field.</summary>
    /// <param name="body">The response body.</param>
    /// <param name="fields">The fields.</param>
    public static void AssertErrors(this JsonElement body, params string[] fields)
    {
        foreach (var field in fields)
        {
            Assert.True(body.HasError(field), field);
        }
    }

    /// <summary>Adds a global suppression list entry (a hard bounce, no tenant).</summary>
    /// <param name="factory">The API host.</param>
    /// <param name="email">The address.</param>
    /// <returns>The entry identifier.</returns>
    public static Task<Guid> AddGlobalBlacklistEntryAsync(this ApiFactory factory, string email)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var entry = new EmailBlacklistEntry(email, EmailBlacklistReasons.HardBounce);
            _ = ctx.Set<EmailBlacklistEntry>().Add(entry);
            _ = await ctx.SaveChangesAsync();
            return entry.Id;
        });
    }

    private static async Task<Guid> QueueDeliveryCoreAsync(HttpClient client)
    {
        using var queued = await client.PostAsJsonAsync(DailySummaryRoot + "/send-now", new { });
        Assert.Equal(HttpStatusCode.Accepted, queued.StatusCode);
        using var logs = await client.GetAtAsync(DailySummaryRoot + "/audit-logs");
        var data = (await logs.ReadJsonAsync()).GetProperty("data");
        return Guid.Parse(data.GetProperty("deliveries")[0].GetProperty("id").GetString()!);
    }

    private static async Task<Guid> PreferenceIdCoreAsync(HttpClient client)
    {
        using var response = await client.GetAtAsync(PreferencesRoute);
        var preference = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("preference");
        return Guid.Parse(preference.GetProperty("id").GetString()!);
    }

    private static async Task<JsonElement> ReportDataCoreAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data").Clone();
}
