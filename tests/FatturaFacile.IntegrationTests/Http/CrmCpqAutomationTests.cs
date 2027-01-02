// <copyright file="CrmCpqAutomationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Pricing rules, discount thresholds, quote configurations and marketing automation over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CrmCpqAutomationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = CrmTestSupport.Root;

    [Fact]
    public async Task Quotes_ArePricedFromTheRules_AndApprovedByTheThresholds()
    {
        var world = await factory.SeedCrmWorldAsync("Cpq");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rule = await CreatedAsync(client, "/pricing-rules", new { name = "Volume", rule_type = "volume_discount", min_quantity = 10, discount_percent = 10 });
        _ = await OkAsync(await client.PutAsJsonAsync($"{Root}/pricing-rules/{rule.Id()}", new { priority = 5, valid_to = "2999-12-31" }));
        _ = await OkAsync(await client.GetAtAsync($"{Root}/pricing-rules/{rule.Id()}"));
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/pricing-rules"))).GetProperty("data").EnumerateArray());
        using var backwards = await client.PutAsJsonAsync($"{Root}/pricing-rules/{rule.Id()}", new { valid_from = "3000-01-01" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);

        var threshold = await CreatedAsync(client, "/discount-thresholds", new { from_discount_percent = 15, approver_role = "owner" });
        using var twice = await client.PostAsJsonAsync(Root + "/discount-thresholds", new { from_discount_percent = 15, approver_role = "admin" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        _ = await OkAsync(await client.PutAsJsonAsync($"{Root}/discount-thresholds/{threshold.Id()}", new { approver_role = "sales_manager" }));
        _ = await OkAsync(await client.GetAtAsync($"{Root}/discount-thresholds/{threshold.Id()}"));
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/discount-thresholds"))).GetProperty("data").EnumerateArray());

        var preview = (await OkAsync(await client.PostAsJsonAsync(Root + "/quote-configurations/preview", new { name = "-", quantity = 10, unit_price = 100, extra_discount_percent = 10 }))).GetProperty("data");
        Assert.Equal(20m, preview.GetProperty("discount_percent").GetDecimal());
        Assert.Equal(800m, preview.GetProperty("net_total").GetDecimal());
        Assert.Equal("sales_manager", preview.GetProperty("required_approver_role").GetString());

        var quote = await CreatedAsync(client, "/quote-configurations", new { name = "Big deal", quantity = 10, unit_price = 100, extra_discount_percent = 10 });
        var pending = (await OkAsync(await client.PostAsJsonAsync($"{Root}/quote-configurations/{quote.Id()}/submit", new { }))).GetProperty("data");
        Assert.Equal("pending_approval", pending.GetProperty("status").GetString());
        using var locked = await client.PutAsJsonAsync($"{Root}/quote-configurations/{quote.Id()}", new { quantity = 1 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        using var unexplained = await client.PostAsJsonAsync($"{Root}/quote-configurations/{quote.Id()}/reject", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unexplained.StatusCode);
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/quote-configurations/{quote.Id()}/reject", new { reason = "Too high" }));
        var changed = (await OkAsync(await client.PutAsJsonAsync($"{Root}/quote-configurations/{quote.Id()}", new { extra_discount_percent = 0 }))).GetProperty("data");
        Assert.Equal("draft", changed.GetProperty("status").GetString());
        var approved = (await OkAsync(await client.PostAsJsonAsync($"{Root}/quote-configurations/{quote.Id()}/submit", new { }))).GetProperty("data");
        Assert.Equal("approved", approved.GetProperty("status").GetString());
        _ = await OkAsync(await client.GetAtAsync($"{Root}/quote-configurations/{quote.Id()}"));
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/quote-configurations?status=approved"))).GetProperty("data").EnumerateArray());

        var second = await CreatedAsync(client, "/quote-configurations", new { name = "Small", quantity = 1, unit_price = 5 });
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/quote-configurations/{second.Id()}/submit", new { }));
        using var kept = await client.DeleteAtAsync($"{Root}/quote-configurations/{second.Id()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kept.StatusCode);
        using var unknown = await client.PostAsJsonAsync(Root + "/quote-configurations", new { name = "Configured", product_configuration_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        var spare = await CreatedAsync(client, "/quote-configurations", new { name = "Spare", quantity = 1, unit_price = 5 });
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/quote-configurations/{spare.Id()}/submit", new { }));
        using var undecidable = await client.PostAsJsonAsync($"{Root}/quote-configurations/{spare.Id()}/approve", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, undecidable.StatusCode);
        using var removedRule = await client.DeleteAtAsync($"{Root}/pricing-rules/{rule.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removedRule.StatusCode);
        using var removedThreshold = await client.DeleteAtAsync($"{Root}/discount-thresholds/{threshold.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removedThreshold.StatusCode);
    }

    [Fact]
    public async Task Sequences_EnrolSubjects_RunTheDueStepsAndKeepALog()
    {
        var world = await factory.SeedCrmWorldAsync("Automation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contact = await factory.AddContactAsync(world.Tenant, "Nurtured SA");

        var sequence = await CreatedAsync(client, "/automation-sequences", new
        {
            name = "Welcome",
            entity = "contacts",
            trigger_type = "manual",
            exit_conditions = new[] { "consent_withdrawn" },
            steps = new object[]
            {
                new { step_type = "email", delay_days = 0, subject = "Hello", body = "Welcome" },
                new { step_type = "task", delay_days = 0 },
            },
        });
        var id = sequence.Id();
        Assert.Equal(2, sequence.GetProperty("steps").GetArrayLength());
        _ = await OkAsync(await client.PutAsJsonAsync($"{Root}/automation-sequences/{id}", new { name = "Welcome journey" }));
        _ = await OkAsync(await client.GetAtAsync($"{Root}/automation-sequences/{id}"));
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/automation-sequences"))).GetProperty("data").EnumerateArray());

        var enrollment = (await ReadAsync(await client.PostAsJsonAsync($"{Root}/automation-sequences/{id}/enroll", new { contact_id = contact }), HttpStatusCode.Created)).GetProperty("data");
        using var again = await client.PostAsJsonAsync($"{Root}/automation-sequences/{id}/enroll", new { contact_id = contact });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        using var busy = await client.DeleteAtAsync($"{Root}/automation-sequences/{id}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, busy.StatusCode);

        var first = (await OkAsync(await client.PostAsJsonAsync(Root + "/automation-sequences/run", new { }))).GetProperty("data");
        Assert.Equal(1, first.GetProperty("handled").GetInt32());
        _ = await OkAsync(await client.PostAsJsonAsync(Root + "/automation-sequences/run", new { }));
        var logs = (await OkAsync(await client.GetAtAsync($"{Root}/automation-enrollments/{enrollment.Id()}/logs"))).GetProperty("data");
        Assert.Equal(["skipped", "executed"], [.. logs.EnumerateArray().Select(l => l.GetProperty("status").GetString()!)]);
        var done = (await OkAsync(await client.GetAtAsync($"{Root}/automation-sequences/{id}/enrollments?status=completed"))).GetProperty("data");
        Assert.Single(done.EnumerateArray());
        using var late = await client.PostAsJsonAsync($"{Root}/automation-enrollments/{enrollment.Id()}/exit", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);

        var next = (await ReadAsync(await client.PostAsJsonAsync($"{Root}/automation-sequences/{id}/enroll", new { contact_id = contact }), HttpStatusCode.Created)).GetProperty("data");
        var left = (await OkAsync(await client.PostAsJsonAsync($"{Root}/automation-enrollments/{next.Id()}/exit", new { }))).GetProperty("data");
        Assert.Equal("manual", left.GetProperty("exit_reason").GetString());
        using var removed = await client.DeleteAtAsync($"{Root}/automation-sequences/{id}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    [Fact]
    public async Task ANewLead_IsEnrolledByTheTrigger_AndOtherTenantsSeeNothing()
    {
        var world = await factory.SeedCrmWorldAsync("Trigger");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sequence = await CreatedAsync(client, "/automation-sequences", new
        {
            name = "Lead nurturing",
            entity = "leads",
            trigger_type = "lead_created",
            steps = new object[] { new { step_type = "wait", delay_days = 3 } },
        });

        _ = await CreatedAsync(client, "/leads", new { company_name = "Fresh AG", email = "hello@fresh.test" });

        var rows = (await OkAsync(await client.GetAtAsync($"{Root}/automation-sequences/{sequence.Id()}/enrollments"))).GetProperty("data");
        Assert.Single(rows.EnumerateArray());
        var other = await factory.SeedCrmWorldAsync("Other");
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        Assert.Empty((await OkAsync(await stranger.GetAtAsync(Root + "/automation-sequences"))).GetProperty("data").EnumerateArray());
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var refused = await denied.GetAtAsync(Root + "/pricing-rules");
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
    }

    private static async Task<JsonElement> CreatedAsync(HttpClient client, string path, object body) =>
        (await ReadAsync(await client.PostAsJsonAsync(Root + path, body), HttpStatusCode.Created)).GetProperty("data");

    private static Task<JsonElement> OkAsync(HttpResponseMessage response) => ReadAsync(response, HttpStatusCode.OK);

    private static Task<JsonElement> ReadAsync(HttpResponseMessage response, HttpStatusCode expected) =>
        response.ReadJsonExpectingAsync(expected);
}
