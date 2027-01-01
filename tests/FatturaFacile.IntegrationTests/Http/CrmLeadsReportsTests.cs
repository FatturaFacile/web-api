// <copyright file="CrmLeadsReportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Crm.Intake;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Lead capture, scoring and routing, reports, forecasts, territories and customer overview over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CrmLeadsReportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = CrmTestSupport.Root;
    private const string Hooks = "/api/v1/webhooks";

    [Fact]
    public async Task ALead_IsScoredRoutedAndMerged()
    {
        var world = await factory.SeedCrmWorldAsync("LeadActions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var lead = (await ReadAsync(await client.PostAsJsonAsync(Root + "/leads", new { company_name = "Alfa SA", email = "info@alfa.test" }), HttpStatusCode.Created)).GetProperty("data");
        var id = lead.Id();
        var owner = lead.GetProperty("assigned_user_id").GetString();
        Assert.Equal(30, lead.GetProperty("score").GetInt32());

        var counted = await OkAsync(await client.PostAsJsonAsync($"{Root}/leads/{id}/behavior", new { @event = "catalog_download", count = 2 }));
        Assert.Equal(46, counted.GetProperty("data").GetProperty("score").GetInt32());
        var recorded = await ReadAsync(await client.PostAsJsonAsync($"{Root}/leads/{id}/events", new { type = "site_visit", external_id = "v1" }), HttpStatusCode.Created);
        Assert.Equal("site_visit", recorded.GetProperty("data").GetProperty("type").GetString());
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/leads/{id}/events", new { type = "site_visit", external_id = "v1" }));
        Assert.Single((await OkAsync(await client.GetAtAsync($"{Root}/leads/{id}/events"))).GetProperty("data").EnumerateArray());
        var explained = await OkAsync(await client.GetAtAsync($"{Root}/leads/{id}/score"));
        Assert.Equal("default", explained.GetProperty("model").GetString());
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/leads/{id}/rescore", new { }));

        _ = await ReadAsync(await client.PostAsJsonAsync(Root + "/routing-rules", new { name = "All", is_default = true, strategy = "round_robin", assignee_user_ids = new[] { owner } }), HttpStatusCode.Created);
        var routed = await OkAsync(await client.PostAsJsonAsync($"{Root}/leads/{id}/route", new { }));
        Assert.True(routed.GetProperty("routing").GetProperty("default_rule").GetBoolean());

        var twin = (await ReadAsync(await client.PostAsJsonAsync(Root + "/leads", new { email = "info@alfa.test", phone = "+41791112233" }), HttpStatusCode.Created)).GetProperty("data");
        var found = await OkAsync(await client.GetAtAsync(Root + "/leads/duplicates?email=info@alfa.test"));
        Assert.Equal(2, found.GetProperty("data").GetArrayLength());
        var merged = (await OkAsync(await client.PostAsJsonAsync($"{Root}/leads/{id}/merge", new { duplicate_id = twin.Id() }))).GetProperty("data");
        Assert.Equal("+41791112233", merged.GetProperty("phone").GetString());
        using var again = await client.PostAsJsonAsync($"{Root}/leads/{id}/merge", new { duplicate_id = twin.Id() });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task ASource_CapturesSignedAndBrowserDeliveries()
    {
        var world = await factory.SeedCrmWorldAsync("LeadSources");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateClient();

        var source = (await ReadAsync(await client.PostAsJsonAsync(Root + "/lead-sources", new { code = "web", name = "Website", allowed_origins = new[] { "https://shop.test" } }), HttpStatusCode.Created)).GetProperty("data");
        var id = source.Id();
        var secret = source.GetProperty("webhook_secret").GetString()!;
        var key = source.GetProperty("api_key").GetString()!;
        var shown = (await OkAsync(await client.GetAtAsync($"{Root}/lead-sources/{id}"))).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, shown.GetProperty("webhook_secret").ValueKind);

        const string Body = """{"email":"mario@verdi.test","company":"Verdi SA"}""";
        var sentAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var created = await ReadAsync(await SendSignedAsync(anonymous, $"{Hooks}/crm/leads/{id}", secret, Body, sentAt), HttpStatusCode.Created);
        var leadId = created.GetProperty("data").GetProperty("lead_id").GetString();
        using var replayed = await SendSignedAsync(anonymous, $"{Hooks}/crm/leads/{id}", secret, Body, sentAt);
        Assert.Equal(HttpStatusCode.Conflict, replayed.StatusCode);
        using var disguised = await SendSignedAsync(anonymous, $"{Hooks}/crm/leads/{id}", secret, Body, sentAt, prefix: string.Empty);
        Assert.Equal(HttpStatusCode.Conflict, disguised.StatusCode);
        using var forged = await SendSignedAsync(anonymous, $"{Hooks}/crm/leads/{id}", "wrong", Body);
        Assert.Equal(HttpStatusCode.Unauthorized, forged.StatusCode);

        var tracked = await ReadAsync(await SendSignedAsync(anonymous, $"{Hooks}/crm/leads/{id}/events", secret, """{"email":"mario@verdi.test","type":"link_clicked","external_id":"e1"}"""), HttpStatusCode.Created);
        Assert.NotNull(tracked.GetProperty("data").GetProperty("event_id").GetString());

        using var browser = new HttpRequestMessage(HttpMethod.Post, $"{Hooks}/crm/leads/{id}")
        {
            Content = new StringContent("""{"email":"lucia@blu.test","external_id":"f1"}""", Encoding.UTF8, "application/json"),
        };
        browser.Headers.Add("X-Api-Key", key);
        browser.Headers.Add("Origin", "https://shop.test");
        using var accepted = await anonymous.SendAsync(browser);
        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
        Assert.NotEmpty((await OkAsync(await client.GetAtAsync($"{Root}/leads/{leadId}/events"))).GetProperty("data").EnumerateArray());

        var rotated = (await OkAsync(await client.PostAsJsonAsync($"{Root}/lead-sources/{id}/rotate-secret", new { rotate = "webhook_secret" }))).GetProperty("data");
        Assert.NotEqual(secret, rotated.GetProperty("webhook_secret").GetString());
        using var removed = await client.DeleteAtAsync($"{Root}/lead-sources/{id}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    [Fact]
    public async Task AWebToLeadAddress_NeedsItsSecret()
    {
        var world = await factory.SeedCrmWorldAsync("LeadHooks");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateClient();

        var hook = await ReadAsync(await client.PostAsJsonAsync(Root + "/lead-webhooks", new { name = "Form", duplicate_strategy = "merge" }), HttpStatusCode.Created);
        var token = hook.GetProperty("token").GetString();
        var secret = hook.GetProperty("secret").GetString()!;
        using var refused = await anonymous.PostAsJsonAsync($"{Hooks}/leads/{token}", new { email = "a@b.test" });
        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);

        anonymous.DefaultRequestHeaders.Add("X-Webhook-Secret", secret);
        var first = await ReadAsync(await anonymous.PostAsJsonAsync($"{Hooks}/leads/{token}", new { email = "a@b.test" }), HttpStatusCode.Created);
        var second = await OkAsync(await anonymous.PostAsJsonAsync($"{Hooks}/leads/{token}", new { email = "a@b.test", phone = "+41791112233" }));
        Assert.True(second.GetProperty("merged").GetBoolean());
        Assert.Equal(first.GetProperty("lead").Id(), second.GetProperty("lead").Id());
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/lead-webhooks"))).GetProperty("data").EnumerateArray());
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/lead-webhooks/{hook.Id()}/rotate-secret", new { }));
        using var removed = await client.DeleteAtAsync($"{Root}/lead-webhooks/{hook.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    [Fact]
    public async Task SettingsAndRules_ChangeTheScore()
    {
        var world = await factory.SeedCrmWorldAsync("LeadRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var settings = (await OkAsync(await client.PutAsJsonAsync(Root + "/lead-settings", new { warm_threshold = 20, hot_threshold = 60 }))).GetProperty("data");
        Assert.Equal(20, settings.GetProperty("warm_threshold").GetInt32());
        using var wrong = await client.PutAsJsonAsync(Root + "/lead-settings", new { warm_threshold = 90 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);

        var engagement = (await ReadAsync(await client.PostAsJsonAsync(Root + "/lead-scoring-rules", new { name = "Title", rule_type = "field", field = "title", @operator = "filled", points = 30 }), HttpStatusCode.Created)).GetProperty("data");
        _ = await ReadAsync(await client.PostAsJsonAsync(Root + "/leads", new { company_name = "Beta", title = "CEO" }), HttpStatusCode.Created);
        var recalculated = await OkAsync(await client.PostAsJsonAsync(Root + "/lead-scoring-rules/recalculate", new { }));
        Assert.Equal(1, recalculated.GetProperty("recalculated").GetInt32());
        _ = await OkAsync(await client.PutAsJsonAsync($"{Root}/lead-scoring-rules/{engagement.Id()}", new { points = 10 }));
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/lead-scoring-rules"))).GetProperty("data").EnumerateArray());

        var rule = (await ReadAsync(
            await client.PostAsJsonAsync(Root + "/scoring-rules", new { code = "IND", name = "Industry", category = "demographic", field = "industry", @operator = "eq", value = "retail", points = 25 }),
            HttpStatusCode.Created)).GetProperty("data");
        var preview = await OkAsync(await client.PostAsJsonAsync(Root + "/scoring-rules/preview", new { lead = new { industry = "retail" } }));
        Assert.Equal(25, preview.GetProperty("data").GetProperty("score").GetInt32());
        _ = await OkAsync(await client.GetAtAsync($"{Root}/scoring-rules/{rule.Id()}"));
        using var removed = await client.DeleteAtAsync($"{Root}/scoring-rules/{rule.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Empty((await OkAsync(await client.GetAtAsync(Root + "/scoring-rules"))).GetProperty("data").EnumerateArray());
        Assert.Empty((await OkAsync(await client.GetAtAsync(Root + "/routing-rules"))).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task ReportsForecastsAndQuotas_FollowTheDeals()
    {
        var world = await factory.SeedCrmWorldAsync("LeadReports");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var lead = (await ReadAsync(await client.PostAsJsonAsync(Root + "/leads", new { company_name = "Gamma" }), HttpStatusCode.Created)).GetProperty("data");
        var user = lead.GetProperty("assigned_user_id").GetString();

        var conversion = (await OkAsync(await client.GetAtAsync(Root + "/reports/conversion"))).GetProperty("data");
        Assert.Equal(1, conversion.GetProperty("leads").GetProperty("total").GetInt32());
        _ = await OkAsync(await client.GetAtAsync(Root + "/reports/pipeline"));
        _ = await OkAsync(await client.GetAtAsync(Root + "/reports/activities"));
        using var reversed = await client.GetAtAsync(Root + "/reports/pipeline?from=2027-02-01&to=2027-01-01");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);

        var dashboard = await OkAsync(await client.GetAtAsync(Root + "/forecasts/dashboard?year=2027"));
        Assert.Equal(12, dashboard.GetProperty("buckets").GetArrayLength());
        var forecast = (await ReadAsync(await client.PostAsJsonAsync(Root + "/forecasts/generate", new { period = "2027-01", quota_amount = 1000 }), HttpStatusCode.Created)).GetProperty("data");
        var locked = (await OkAsync(await client.PostAsJsonAsync($"{Root}/forecasts/{forecast.Id()}/lock", new { }))).GetProperty("data");
        Assert.True(locked.GetProperty("is_locked").GetBoolean());
        using var again = await client.PostAsJsonAsync(Root + "/forecasts/generate", new { period = "2027-01" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/forecasts"))).GetProperty("data").EnumerateArray());

        var quota = (await ReadAsync(
            await client.PostAsJsonAsync(Root + "/sales-quotas", new { user_id = user, period_start = "2027-01-01", period_end = "2027-12-31", target_amount = 5000 }),
            HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal("5000.00", quota.GetProperty("attainment").GetProperty("remaining").GetString());
        _ = await OkAsync(await client.PutAsJsonAsync($"{Root}/sales-quotas/{quota.Id()}", new { notes = "Team" }));
        Assert.Single((await OkAsync(await client.GetAtAsync($"{Root}/sales-quotas?assignee_id={user}"))).GetProperty("data").EnumerateArray());
        using var removed = await client.DeleteAtAsync($"{Root}/sales-quotas/{quota.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    [Fact]
    public async Task Territories_AndTheCustomerOverview_ShowTheAccount()
    {
        var world = await factory.SeedCrmWorldAsync("LeadTerritories");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = (await ReadAsync(await client.PostAsJsonAsync(Root + "/accounts", new { name = "Delta SA" }), HttpStatusCode.Created)).GetProperty("data");
        var id = account.Id();

        var territory = (await ReadAsync(await client.PostAsJsonAsync(Root + "/territories", new { code = "all", name = "All" }), HttpStatusCode.Created)).GetProperty("data");
        var assigned = (await OkAsync(await client.PostAsJsonAsync(Root + "/territories/assign", new { }))).GetProperty("data");
        Assert.Equal(1, assigned.GetProperty("assigned").GetInt32());
        Assert.Single((await OkAsync(await client.GetAtAsync($"{Root}/territories/{territory.Id()}/accounts"))).GetProperty("data").EnumerateArray());
        var cleared = (await OkAsync(await client.PostAsJsonAsync($"{Root}/accounts/{id}/territory", new { territory_id = (Guid?)null }))).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, cleared.GetProperty("territory_id").ValueKind);
        _ = await OkAsync(await client.PutAsJsonAsync($"{Root}/territories/{territory.Id()}", new { priority = 5 }));
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/territories"))).GetProperty("data").EnumerateArray());
        using var removed = await client.DeleteAtAsync($"{Root}/territories/{territory.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);

        var overview = (await OkAsync(await client.GetAtAsync($"{Root}/customers/{id}/360"))).GetProperty("data");
        Assert.Equal("Delta SA", overview.GetProperty("account").GetProperty("name").GetString());
        var timeline = await OkAsync(await client.GetAtAsync($"{Root}/customers/{id}/timeline?types%5B%5D=activity&limit=10"));
        Assert.Equal(JsonValueKind.Array, timeline.GetProperty("data").ValueKind);
        using var missing = await client.GetAtAsync($"{Root}/customers/{Guid.NewGuid()}/360");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static async Task<HttpResponseMessage> SendSignedAsync(HttpClient client, string path, string secret, string body, long? sentAt = null, string prefix = "sha256=")
    {
        var timestamp = (sentAt ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds()).ToString(CultureInfo.InvariantCulture);
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        request.Headers.Add("X-Timestamp", timestamp);
        request.Headers.Add("X-Signature", prefix + CrmIntakeSignature.Sign(secret, $"{timestamp}.{body}"));
        return await client.SendAsync(request);
    }

    private static Task<JsonElement> OkAsync(HttpResponseMessage response) => ReadAsync(response, HttpStatusCode.OK);

    private static Task<JsonElement> ReadAsync(HttpResponseMessage response, HttpStatusCode expected) =>
        response.ReadJsonExpectingAsync(expected);
}
