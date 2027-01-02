// <copyright file="CustomerSatisfactionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the survey rules, the reported events and the dispatch monitor.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomerSatisfactionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/customer-satisfaction";

    /// <summary>A rule is created, changed, listed and deleted; its code is unique among the living ones.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_AreManaged()
    {
        var world = await factory.SeedCrmWorldAsync("CsatTemplates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { code = "NPS-1", name = "Ticket NPS", survey_type = "nps", trigger_event = "ticket_closed", channels = new[] { "email" } };

        using var created = await client.PostJsonAsync($"{Root}/templates", body);
        var template = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        var id = template.GetProperty("id").GetGuid();
        Assert.Equal(6, template.GetProperty("effective_detractor_threshold").GetInt32());
        Assert.Equal(10, template.GetProperty("scale").GetProperty("max").GetInt32());

        using var duplicate = await client.PostJsonAsync($"{Root}/templates", body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);

        using var updated = await client.PutJsonAsync($"{Root}/templates/{id}", new { detractor_threshold = 4, trigger_filters = new { min_amount = 100 } });
        var changed = (await updated.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(4, changed.GetProperty("detractor_threshold").GetInt32());
        Assert.Equal("Ticket NPS", changed.GetProperty("name").GetString());
        Assert.Equal(100m, changed.GetProperty("trigger_filters").GetProperty("min_amount").GetDecimal());

        using var wrong = await client.PutJsonAsync($"{Root}/templates/{id}", new { channels = new[] { "fax" } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(1, (await DataAsync(client, $"{Root}/templates?q=ticket&survey_type=nps&is_active=true")).GetArrayLength());
        Assert.Equal("NPS-1", (await DataAsync(client, $"{Root}/templates/{id}")).GetProperty("code").GetString());

        using var deleted = await client.DeleteAsync(new Uri($"{Root}/templates/{id}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        using var gone = await client.GetAtAsync($"{Root}/templates/{id}");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>The stock rules are installed once, with texts in every locale, and the lookups describe the module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Defaults_AreInstalledOnce()
    {
        var world = await factory.SeedCrmWorldAsync("CsatDefaults");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostJsonAsync($"{Root}/templates/install-defaults", new { });
        Assert.Equal(5, (await first.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("created").GetInt32());
        using var second = await client.PostJsonAsync($"{Root}/templates/install-defaults", new { });
        Assert.Equal(0, (await second.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("created").GetInt32());

        var rules = await DataAsync(client, $"{Root}/templates?trigger_event=order_delivered");
        var messages = rules[0].GetProperty("messages");
        Assert.Equal("Your order has been delivered", messages.GetProperty("en").GetProperty("subject").GetString());
        Assert.Contains("{customer_name}", messages.GetProperty("de-CH").GetProperty("body").GetString(), StringComparison.Ordinal);

        var lookups = await DataAsync(client, $"{Root}/lookups");
        Assert.Equal(7, lookups.GetProperty("scales").GetProperty("ces").GetProperty("max").GetInt32());
        Assert.NotEqual(0, lookups.GetProperty("members").GetArrayLength());
    }

    /// <summary>An event is scheduled once per source, throttled inside the cooldown and suppressed without contact details.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Triggers_ScheduleThrottleAndSuppress()
    {
        var world = await factory.SeedCrmWorldAsync("CsatTriggers");
        var customer = await factory.AddContactAsync(world.Tenant, "Surveyed SA", configure: c => c.SetChannels("surveyed@client.test", phone: null));
        var silent = await factory.AddContactAsync(world.Tenant, "Silent SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = Guid.NewGuid();

        using var unmatched = await client.PostJsonAsync($"{Root}/triggers", new { @event = "ticket_closed", customer_id = customer });
        Assert.Equal(JsonValueKind.Null, (await unmatched.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").ValueKind);

        using var rule = await client.PostJsonAsync($"{Root}/templates", new
        {
            code = "NPS-EVENT",
            name = "Event NPS",
            survey_type = "nps",
            trigger_event = "ticket_closed",
            channels = new[] { "email" },
        });
        Assert.Equal(HttpStatusCode.Created, rule.StatusCode);

        var first = await TriggerAsync(client, customer, source);
        Assert.Equal("scheduled", first.GetProperty("status").GetString());
        Assert.Equal("it-CH", first.GetProperty("locale").GetString());
        Assert.Equal(first.GetProperty("id").GetGuid(), (await TriggerAsync(client, customer, source)).GetProperty("id").GetGuid());
        Assert.Equal("cooldown_active", (await TriggerAsync(client, customer, Guid.NewGuid())).GetProperty("throttle_reason").GetString());
        Assert.Equal("missing_contact", (await TriggerAsync(client, silent, Guid.NewGuid())).GetProperty("throttle_reason").GetString());

        using var processed = await client.PostJsonAsync($"{Root}/dispatches/process", new { });
        _ = await processed.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal(3, (await DataAsync(client, $"{Root}/dispatches?survey_type=nps")).GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Root}/dispatches?dispatch_status=throttled&customer_id={customer}")).GetArrayLength());
        var shown = await DataAsync(client, $"{Root}/dispatches/{first.GetProperty("id").GetGuid()}");
        Assert.Equal("Surveyed SA", shown.GetProperty("customer_name").GetString());
        Assert.False(shown.TryGetProperty("dispatch_token", out _));

        using var unknown = await client.PostJsonAsync($"{Root}/triggers", new { @event = "ticket_closed", customer_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    /// <summary>A link records one score, takes a comment and a voice note, and a detractor opens a case that is worked to its end.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PublicLink_RecordsTheAnswerAndOpensTheRecovery()
    {
        var (world, token, client) = await InviteAsync("CsatRecovery");
        using var owner = client;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var survey = $"/api/v1/public/surveys/{token}";

        var page = await DataAsync(anonymous, survey);
        Assert.False(page.GetProperty("answered").GetBoolean());
        Assert.Equal(10, page.GetProperty("scale").GetProperty("max").GetInt32());

        using var early = await SendFeedbackAsync(anonymous, survey, "Too soon", voice: null);
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        using var outside = await anonymous.PostJsonAsync($"{survey}/respond", new { score = 11 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);

        using var scored = await anonymous.PostJsonAsync($"{survey}/respond", new { score = 2 });
        var answer = (await scored.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal("detractor", answer.GetProperty("normalized_band").GetString());
        using var again = await anonymous.PostJsonAsync($"{survey}/whatsapp-reply", new { score = 10 });
        Assert.Equal(2, (await again.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("score").GetInt32());

        using var empty = await SendFeedbackAsync(anonymous, survey, comment: null, voice: null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var commented = await SendFeedbackAsync(anonymous, survey, "Delivery was slow and the price wrong", voice: [1, 2, 3]);
        var comment = (await commented.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("negative", comment.GetProperty("sentiment_label").GetString());
        Assert.True(comment.GetProperty("has_voice").GetBoolean());

        var answerId = answer.GetProperty("id").GetGuid();
        using var audio = await owner.GetAtAsync($"{Root}/responses/{answerId}/voice");
        Assert.Equal(HttpStatusCode.OK, audio.StatusCode);
        Assert.Equal(3, (await audio.Content.ReadAsByteArrayAsync()).Length);
        Assert.Equal(1, (await DataAsync(owner, $"{Root}/responses?is_detractor=true&q=slow&survey_type=nps")).GetArrayLength());
        Assert.Equal("Surveyed SA", (await DataAsync(owner, $"{Root}/responses/{answerId}")).GetProperty("customer_name").GetString());

        var recovery = (await DataAsync(owner, $"{Root}/recovery-cases?open_only=true"))[0];
        var caseId = recovery.GetProperty("id").GetGuid();
        Assert.Equal("urgent", recovery.GetProperty("priority").GetString());
        Assert.Equal("open", recovery.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, recovery.GetProperty("crm_task_id").ValueKind);

        using var unexplained = await owner.PostJsonAsync($"{Root}/recovery-cases/{caseId}/transition", new { status = "resolved" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unexplained.StatusCode);
        using var stranger = await owner.PutJsonAsync($"{Root}/recovery-cases/{caseId}/assign", new { assigned_account_manager_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        var member = (await DataAsync(owner, $"{Root}/lookups")).GetProperty("members")[0].GetProperty("id").GetGuid();
        using var assigned = await owner.PutJsonAsync($"{Root}/recovery-cases/{caseId}/assign", new { assigned_account_manager_id = member });
        Assert.Equal(member, (await assigned.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("assigned_account_manager_id").GetGuid());

        using var resolved = await owner.PostJsonAsync(
            $"{Root}/recovery-cases/{caseId}/transition",
            new { status = "resolved", root_cause_code = "delivery", resolution_summary = "Called and credited." });
        var done = (await resolved.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.NotEqual(JsonValueKind.Null, done.GetProperty("first_contacted_at").ValueKind);
        Assert.False(done.GetProperty("sla_breached").GetBoolean());
        using var backwards = await owner.PostJsonAsync($"{Root}/recovery-cases/{caseId}/transition", new { status = "open" });
        Assert.Equal(HttpStatusCode.Conflict, backwards.StatusCode);
        Assert.Equal("resolved", (await DataAsync(owner, $"{Root}/recovery-cases/{caseId}")).GetProperty("status").GetString());
        var dispatch = (await DataAsync(owner, $"{Root}/dispatches?dispatch_status=responded"))[0].GetProperty("id").GetGuid();
        Assert.Equal(2, (await DataAsync(owner, $"{Root}/dispatches/{dispatch}")).GetProperty("response").GetProperty("score").GetInt32());
        Assert.NotEqual(Guid.Empty, world.Tenant);
    }

    /// <summary>The links of an e-mail record the score or stop the surveys, and unknown or old links are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PublicLink_ClickOptOutAndExpiry()
    {
        var (world, token, client) = await InviteAsync("CsatLinks");
        using var owner = client;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var survey = $"/api/v1/public/surveys/{token}";

        using var unknown = await anonymous.GetAtAsync("/api/v1/public/surveys/unknown");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var optOut = await anonymous.PostJsonAsync($"{survey}/opt-out", new { });
        _ = await optOut.ReadJsonExpectingAsync(HttpStatusCode.OK);
        using var optOutAgain = await anonymous.GetAtAsync($"{survey}/opt-out");
        _ = await optOutAgain.ReadJsonExpectingAsync(HttpStatusCode.OK);

        _ = await factory.InGlobalScopeAsync(ctx => ctx.Set<SurveyDispatch>().IgnoreQueryFilters()
            .Where(d => d.TenantId == world.Tenant)
            .ExecuteUpdateAsync(u => u.SetProperty(d => d.SentAt, DateTime.UtcNow.AddDays(-40))));
        using var expired = await anonymous.GetAtAsync(survey);
        Assert.Equal(HttpStatusCode.Gone, expired.StatusCode);
    }

    private static async Task<HttpResponseMessage> SendFeedbackAsync(HttpClient client, string survey, string? comment, byte[]? voice)
    {
        using var form = new MultipartFormDataContent();
        using var text = new StringContent(comment ?? string.Empty);
        using var audio = new ByteArrayContent(voice ?? []);
        form.Add(text, "comment_text");
        if (voice is not null)
        {
            audio.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/webm");
            form.Add(audio, "voice", "voice-note.webm");
        }

        return await client.PostAsync(new Uri($"{survey}/feedback", UriKind.Relative), form);
    }

    private async Task<(CatalogWorld World, string Token, HttpClient Owner)> InviteAsync(string name)
    {
        var world = await factory.SeedCrmWorldAsync(name);
        var customer = await factory.AddContactAsync(world.Tenant, "Surveyed SA", configure: c => c.SetChannels("surveyed@client.test", phone: null));
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var rule = await client.PostJsonAsync($"{Root}/templates", new
        {
            code = "NPS-PUBLIC",
            name = "Public NPS",
            survey_type = "nps",
            trigger_event = "ticket_closed",
            channels = new[] { "email" },
            allow_voice_comment = true,
        });
        Assert.Equal(HttpStatusCode.Created, rule.StatusCode);
        _ = await TriggerAsync(client, customer, Guid.NewGuid());
        using var processed = await client.PostJsonAsync($"{Root}/dispatches/process", new { });
        _ = await processed.ReadJsonExpectingAsync(HttpStatusCode.OK);
        var token = await factory.InGlobalScopeAsync(ctx => ctx.Set<SurveyDispatch>().IgnoreQueryFilters()
            .Where(d => d.TenantId == world.Tenant)
            .Select(d => d.DispatchToken)
            .SingleAsync());
        return (world, token, client);
    }

    private static async Task<JsonElement> TriggerAsync(HttpClient client, Guid customer, Guid source)
    {
        using var response = await client.PostJsonAsync($"{Root}/triggers", new
        {
            @event = "ticket_closed",
            customer_id = customer,
            source_entity_type = "ticket",
            source_entity_id = source,
        });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> DataAsync(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }
}
