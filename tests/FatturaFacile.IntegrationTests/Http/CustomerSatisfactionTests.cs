// <copyright file="CustomerSatisfactionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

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
