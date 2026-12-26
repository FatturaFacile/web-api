// <copyright file="AnalyticsScheduleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Api.Analytics;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Export schedules, execution log and signed downloads, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class AnalyticsScheduleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytics";

    private const string Schedules = Root + "/export-schedules";

    /// <summary>A dated schedule is created, run into the documents, downloaded, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DatedSchedule_RunsAndTheFileIsDownloadedWithTheSignedLink()
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaSched");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateClient();
        var report = await ReportAsync(client);
        var body = new { designed_report_id = report, frequency = "daily", delivery = "documents", format = "csv" };

        using var created = await client.PostJsonAsync(Schedules, body);
        var id = (await DataAsync(created, HttpStatusCode.Created)).GetProperty("id").GetString();
        var ran = await DataAsync(await client.PostJsonAsync($"{Schedules}/{id}/run", new { }));
        var logs = await DataAsync(await client.GetAtAsync($"{Root}/execution-logs?schedule_id={id}"));
        var link = logs[0].GetProperty("download_url").GetString()!;
        using var file = await anonymous.GetAtAsync(link);
        using var tampered = await anonymous.GetAtAsync(link + "x");
        using var unsigned = await anonymous.GetAtAsync(link.Split('?')[0]);
        using var hidden = await reader.GetAtAsync($"{Schedules}/{id}");
        var shown = await DataAsync(await client.GetAtAsync($"{Schedules}/{id}"));
        var listed = await DataAsync(await client.GetAtAsync(Schedules));
        var updated = await DataAsync(await client.PutJsonAsync($"{Schedules}/{id}", new { designed_report_id = report, frequency = "weekly", day_of_week = 2, delivery = "documents", is_active = false }));
        using var deleted = await client.DeleteAsync(new Uri($"{Schedules}/{id}", UriKind.Relative));
        using var gone = await client.GetAtAsync($"{Schedules}/{id}");

        Assert.Equal("ok", ran.GetProperty("last_status").GetString());
        Assert.Equal("completed", logs[0].GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, tampered.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal("daily", shown.GetProperty("frequency").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(2, updated.GetProperty("day_of_week").GetInt32());
        Assert.False(updated.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A cron schedule shows its webhook secret once, fails without a transport and runs when due.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CronSchedule_RecordsFailedDeliveriesAndRunsWhenDue()
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaCron");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var report = await ReportAsync(client);
        var body = new
        {
            designed_report_id = report,
            cron_expression = "0 7 * * 1",
            timezone = "Europe/Zurich",
            format = "xlsx",
            external_emails = new[] { "cfo@example.test" },
            delivery_channels = new { email = true, telegram_chat_ids = new[] { "12345" }, webhook_url = "https://hooks.example.test/r" },
            sftp = new { host = "sftp.example.test", username = "u", password = "not-a-real-secret" },
        };

        using var created = await client.PostJsonAsync(Schedules, body);
        var outcome = await DataAsync(created, HttpStatusCode.Created);
        var schedule = outcome.GetProperty("schedule");
        var id = schedule.GetProperty("id").GetGuid();
        var again = await DataAsync(await client.PutJsonAsync($"{Schedules}/{id}", body));
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var stored = await ctx.Set<ExportSchedule>().IgnoreQueryFilters().SingleAsync(s => s.Id == id);
            stored.NextRunAt = DateTime.UtcNow.AddMinutes(-1);
            return await ctx.SaveChangesAsync();
        });
        var ran = await factory.Services.GetRequiredService<ExportScheduleRunner>().RunAsync(CancellationToken.None);
        var shown = await DataAsync(await client.GetAtAsync($"{Schedules}/{id}"));
        var logs = await DataAsync(await client.GetAtAsync($"{Root}/execution-logs?designed_report_id={report}"));
        var toggled = await DataAsync(await client.PutJsonAsync($"{Schedules}/{id}", new { designed_report_id = report, frequency = "cron", is_active = false }));

        Assert.NotNull(outcome.GetProperty("webhook_secret").GetString());
        Assert.Equal(JsonValueKind.Null, again.GetProperty("webhook_secret").ValueKind);
        Assert.True(schedule.GetProperty("sftp").GetProperty("secret_set").GetBoolean());
        Assert.False(schedule.GetProperty("sftp").TryGetProperty("password", out _));
        Assert.Equal(1, ran);
        Assert.Equal("failed", shown.GetProperty("last_status").GetString());
        Assert.Contains("email:", shown.GetProperty("last_error").GetString(), StringComparison.Ordinal);
        Assert.Equal("failed", logs[0].GetProperty("status").GetString());
        Assert.NotNull(logs[0].GetProperty("download_url").GetString());
        Assert.False(toggled.GetProperty("is_active").GetBoolean());
        Assert.Equal("cron", toggled.GetProperty("frequency").GetString());
    }

    /// <summary>The preview, the validation and the access rules.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PreviewAndValidation_AnswerProblems()
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateClient();

        var preview = await DataAsync(await client.PostJsonAsync($"{Schedules}/cron-preview", new { cron_expression = "0 7 * * *", timezone = "Europe/Zurich" }));
        using var badCron = await client.PostJsonAsync($"{Schedules}/cron-preview", new { cron_expression = "nope" });
        using var empty = await client.PostJsonAsync(Schedules, new { });
        using var foreignReport = await client.PostJsonAsync(Schedules, new { designed_report_id = Guid.CreateVersion7(), frequency = "daily", delivery = "documents" });
        using var missing = await client.PostJsonAsync($"{Schedules}/{Guid.CreateVersion7()}/run", new { });
        using var badFilter = await client.GetAtAsync($"{Root}/execution-logs?schedule_id=1");
        using var unauthenticated = await anonymous.GetAtAsync(Schedules);

        Assert.Equal(5, preview.GetProperty("next_runs").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCron.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignReport.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static async Task<string> ReportAsync(HttpClient client)
    {
        using var created = await client.PostJsonAsync(
            $"{Root}/designed-reports",
            new { name = "Scheduled", dataset = "sales", spec = new { dimensions = new[] { "customer" }, measures = new[] { "net_amount" } } });
        return (await DataAsync(created, HttpStatusCode.Created)).GetProperty("id").GetString()!;
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }
}
