// <copyright file="CrmSalesCoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The sales core of the CRM over HTTP: pipelines, accounts, leads, opportunities and activities.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CrmSalesCoreTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = CrmTestSupport.Root;

    [Fact]
    public async Task PipelinesStagesAndLossReasons_AreMaintainedWithTheirRules()
    {
        var world = await factory.SeedCrmWorldAsync("SalesSetup");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var pipelines = (await OkAsync(await client.GetAtAsync(Root + "/pipelines"))).GetProperty("data");
        var fallback = Assert.Single(pipelines.EnumerateArray());
        Assert.True(fallback.GetProperty("is_default").GetBoolean());

        var installed = await OkAsync(await client.PostAsJsonAsync(Root + "/pipelines/catalog/install", new { }));
        Assert.Equal(1, installed.GetProperty("created").GetProperty("pipelines").GetInt32());
        Assert.Equal(12, installed.GetProperty("created").GetProperty("stages").GetInt32());
        Assert.Equal(6, installed.GetProperty("created").GetProperty("loss_reasons").GetInt32());

        var pipeline = await ReadAsync(await client.PostAsJsonAsync(Root + "/pipelines", new { code = "renewals", name = "Renewals", install_standard_stages = true }), HttpStatusCode.Created);
        var pipelineId = pipeline.Id();
        Assert.Equal(6, pipeline.GetProperty("stages").GetArrayLength());
        var renamed = await OkAsync(await client.PutAsJsonAsync($"{Root}/pipelines/{pipelineId}", new { name = "Renewals 2", sequence = 30 }));
        Assert.Equal("Renewals 2", renamed.GetProperty("name").GetString());
        using var duplicate = await client.PostAsJsonAsync(Root + "/pipelines", new { code = "renewals", name = "Again" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        using var defaultDelete = await client.DeleteAtAsync($"{Root}/pipelines/{fallback.Id()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, defaultDelete.StatusCode);
        using var removed = await client.DeleteAtAsync($"{Root}/pipelines/{pipelineId}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);

        var stage = await ReadAsync(await client.PostAsJsonAsync(Root + "/pipeline-stages", new { code = "pilot", name = "Pilot", default_probability = 35, sequence = 25 }), HttpStatusCode.Created);
        var changed = await OkAsync(await client.PutAsJsonAsync($"{Root}/pipeline-stages/{stage.Id()}", new { default_probability = 40, reprice_open_opportunities = true }));
        Assert.Equal(0, changed.GetProperty("repriced_opportunities").GetInt32());
        using var both = await client.PutAsJsonAsync($"{Root}/pipeline-stages/{stage.Id()}", new { is_won = true, is_lost = true });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, both.StatusCode);
        using var stageGone = await client.DeleteAtAsync($"{Root}/pipeline-stages/{stage.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, stageGone.StatusCode);
        var defaults = await OkAsync(await client.PostAsJsonAsync(Root + "/pipeline-stages/defaults", new { }));
        Assert.Equal(0, defaults.GetProperty("created").GetInt32());
        Assert.NotEmpty((await OkAsync(await client.GetAtAsync(Root + "/pipeline-stages"))).GetProperty("data").EnumerateArray());

        var reason = await ReadAsync(await client.PostAsJsonAsync(Root + "/loss-reasons", new { code = "budget", name = "No budget", sequence = 15 }), HttpStatusCode.Created);
        var updated = await OkAsync(await client.PutAsJsonAsync($"{Root}/loss-reasons/{reason.Id()}", new { requires_competitor = true }));
        Assert.True(updated.GetProperty("requires_competitor").GetBoolean());
        using var reasonGone = await client.DeleteAtAsync($"{Root}/loss-reasons/{reason.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, reasonGone.StatusCode);
        Assert.Equal(6, (await OkAsync(await client.GetAtAsync(Root + "/loss-reasons"))).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task ADeal_MovesThroughTheBoardToWonAndLost()
    {
        var world = await factory.SeedCrmWorldAsync("SalesDeals");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await OkAsync(await client.PostAsJsonAsync(Root + "/pipelines/catalog/install", new { }));

        var account = (await ReadAsync(await client.PostAsJsonAsync(Root + "/accounts", new { name = "Rossi SA", email = "sales@rossi.test" }), HttpStatusCode.Created)).GetProperty("data");
        var deal = (await ReadAsync(
            await client.PostAsJsonAsync(Root + "/opportunities", new
            {
                account_id = account.Id(),
                name = "Fleet renewal",
                amount = 1000,
                stage_code = "discovery",
                line_items = new[] { new { description = "Service", quantity = 2, unit_price = 500, discount_percent = 10 } },
            }),
            HttpStatusCode.Created)).GetProperty("data");
        var id = deal.Id();
        Assert.Equal(100m, deal.GetProperty("weighted_amount").GetDecimal());

        var shown = (await OkAsync(await client.GetAtAsync($"{Root}/opportunities/{id}"))).GetProperty("data");
        Assert.Equal(900m, Assert.Single(shown.GetProperty("line_items").EnumerateArray()).GetProperty("total_price").GetDecimal());

        var board = await OkAsync(await client.GetAtAsync(Root + "/pipelines/default/board"));
        var columns = board.GetProperty("columns").EnumerateArray().ToList();
        var proposal = columns.Single(c => string.Equals(c.GetProperty("stage").GetProperty("code").GetString(), "proposal", StringComparison.Ordinal)).GetProperty("stage").Id();
        var lost = columns.Single(c => string.Equals(c.GetProperty("stage").GetProperty("code").GetString(), "closed_lost", StringComparison.Ordinal)).GetProperty("stage").Id();
        Assert.Equal("1000.00", board.GetProperty("totals").GetProperty("amount").GetString());

        var moved = await OkAsync(await client.PostAsJsonAsync($"{Root}/opportunities/{id}/move", new { stage_id = proposal, position = 0 }));
        Assert.Equal("best_case", moved.GetProperty("opportunity").GetProperty("forecast_category").GetString());
        Assert.Equal("1000.00", moved.GetProperty("stage_totals").GetProperty(proposal).GetProperty("amount").GetString());

        using var noQuestionnaire = await client.PostAsJsonAsync($"{Root}/opportunities/{id}/move", new { stage_id = lost });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noQuestionnaire.StatusCode);
        Assert.Equal("crm_competitor_required", await noQuestionnaire.ProblemCodeAsync());
        var closedLost = await OkAsync(await client.PostAsJsonAsync($"{Root}/opportunities/{id}/move", new { stage_id = lost, competitor = "Other AG", loss_reason_code = "price" }));
        Assert.Equal("lost", closedLost.GetProperty("opportunity").GetProperty("status").GetString());

        var analysis = await OkAsync(await client.GetAtAsync(Root + "/reports/loss-analysis"));
        Assert.Equal(1, analysis.GetProperty("total_lost").GetProperty("count").GetInt32());

        var noted = await OkAsync(await client.PatchAsJsonAsync($"{Root}/opportunities/{id}/notes", new { notes = "Call again", append = true }));
        Assert.Contains("Call again", noted.GetProperty("notes").GetString(), StringComparison.Ordinal);

        var won = (await OkAsync(await client.PostAsJsonAsync($"{Root}/opportunities/{id}/stage", new { target_stage_code = "closed_won" }))).GetProperty("data");
        Assert.Equal("won", won.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, won.GetProperty("sales_quote_id").ValueKind);

        var quote = (await OkAsync(await client.PostAsJsonAsync($"{Root}/opportunities/{id}/quote", new { }))).GetProperty("data");
        Assert.Equal(won.GetProperty("sales_quote_id").GetString(), quote.GetProperty("sales_quote_id").GetString());
        var project = (await OkAsync(await client.PostAsJsonAsync($"{Root}/opportunities/{id}/project", new { }))).GetProperty("data");
        Assert.NotEqual(Guid.Empty, project.GetProperty("project_id").GetGuid());

        var history = (await OkAsync(await client.GetAtAsync($"{Root}/opportunities/{id}/history"))).GetProperty("data");
        Assert.Equal(4, history.GetArrayLength());
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/opportunities?status=won"))).GetProperty("data").EnumerateArray());

        using var deleted = await client.DeleteAtAsync($"{Root}/opportunities/{id}");
        using var gone = await client.GetAtAsync($"{Root}/opportunities/{id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task ALead_IsQualifiedAndConverted()
    {
        var world = await factory.SeedCrmWorldAsync("SalesLeads");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var lead = (await ReadAsync(
            await client.PostAsJsonAsync(Root + "/leads", new { first_name = "Anna", last_name = "Neri", company_name = "Neri Srl", email = "ANNA@neri.test", estimated_budget = 5000 }),
            HttpStatusCode.Created)).GetProperty("data");
        var id = lead.Id();
        Assert.Equal("anna@neri.test", lead.GetProperty("email").GetString());
        Assert.Equal("new", lead.GetProperty("status").GetString());

        var updated = (await OkAsync(await client.PutAsJsonAsync($"{Root}/leads/{id}", new { title = "CEO" }))).GetProperty("data");
        Assert.Equal("CEO", updated.GetProperty("title").GetString());
        var qualified = (await OkAsync(await client.PostAsJsonAsync($"{Root}/leads/{id}/qualify", new { }))).GetProperty("data");
        Assert.Equal("qualified", qualified.GetProperty("status").GetString());
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/leads?search=neri"))).GetProperty("data").EnumerateArray());

        var converted = (await OkAsync(await client.PostAsJsonAsync($"{Root}/leads/{id}/convert", new { }))).GetProperty("data");
        Assert.False(converted.GetProperty("contact_linked").GetBoolean());
        Assert.Equal(5000m, converted.GetProperty("opportunity").GetProperty("amount").GetDecimal());
        using var again = await client.PostAsJsonAsync($"{Root}/leads/{id}/convert", new { });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        var other = (await ReadAsync(await client.PostAsJsonAsync(Root + "/leads", new { company_name = "Drop SA" }), HttpStatusCode.Created)).GetProperty("data");
        var disqualified = (await OkAsync(await client.PostAsJsonAsync($"{Root}/leads/{other.Id()}/disqualify", new { reason = "No need" }))).GetProperty("data");
        Assert.Equal("disqualified", disqualified.GetProperty("status").GetString());
        using var deleted = await client.DeleteAtAsync($"{Root}/leads/{other.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    [Fact]
    public async Task AnAccount_KeepsItsActivitiesTimelineAndHealth()
    {
        var world = await factory.SeedCrmWorldAsync("SalesActivities");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var account = (await ReadAsync(await client.PostAsJsonAsync(Root + "/accounts", new { name = "Verdi SA" }), HttpStatusCode.Created)).GetProperty("data");
        var accountId = account.Id();
        var contactId = account.GetProperty("contact_id").GetString();
        var renamed = (await OkAsync(await client.PutAsJsonAsync($"{Root}/accounts/{accountId}", new { tier = "strategic", phone = "+41 91 111 11 11" }))).GetProperty("data");
        Assert.Equal("strategic", renamed.GetProperty("tier").GetString());
        Assert.Single((await OkAsync(await client.GetAtAsync($"{Root}/accounts?contact_id={contactId}"))).GetProperty("data").EnumerateArray());
        Assert.Empty((await OkAsync(await client.GetAtAsync($"{Root}/accounts/party-links"))).GetProperty("data").EnumerateArray());

        var activity = (await ReadAsync(
            await client.PostAsJsonAsync(Root + "/activities", new { subject = "Kick-off", type = "meeting", related_type = "account", related_id = accountId, due_date = "2030-01-10" }),
            HttpStatusCode.Created)).GetProperty("data");
        var activityId = activity.Id();
        var rescheduled = (await OkAsync(await client.PutAsJsonAsync($"{Root}/activities/{activityId}", new { priority = "high" }))).GetProperty("data");
        Assert.Equal("high", rescheduled.GetProperty("priority").GetString());
        var completed = (await OkAsync(await client.PostAsJsonAsync($"{Root}/activities/{activityId}/complete", new { outcome = "ok" }))).GetProperty("data");
        Assert.Equal("completed", completed.GetProperty("status").GetString());
        using var locked = await client.PutAsJsonAsync($"{Root}/activities/{activityId}", new { priority = "low" });
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);

        using var interaction = await client.PostAsJsonAsync($"{Root}/contacts/{contactId}/interactions", new { type = "call", subject = "Follow up" });
        Assert.Equal(HttpStatusCode.Created, interaction.StatusCode);
        var interactions = await OkAsync(await client.GetAtAsync($"{Root}/contacts/{contactId}/interactions"));
        Assert.Equal(1, interactions.GetProperty("meta").GetProperty("total").GetInt32());

        var timeline = (await OkAsync(await client.GetAtAsync($"{Root}/activities/timeline?related_type=account&related_id={accountId}&include_related=1"))).GetProperty("data");
        Assert.Equal(2, timeline.GetArrayLength());
        Assert.Single((await OkAsync(await client.GetAtAsync($"{Root}/activities?type=meeting&assigned_user_id=me"))).GetProperty("data").EnumerateArray());

        var health = (await OkAsync(await client.GetAtAsync($"{Root}/accounts/{accountId}/health"))).GetProperty("data");
        Assert.Equal(15m, health.GetProperty("activity_score").GetDecimal());

        using var removed = await client.DeleteAtAsync($"{Root}/accounts/{accountId}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    [Fact]
    public async Task AccessAndReferences_AreChecked()
    {
        var world = await factory.SeedCrmWorldAsync("SalesAccess");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var forbidden = await denied.GetAtAsync(Root + "/leads");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        using var unknownAccount = await client.PostAsJsonAsync(Root + "/opportunities", new { account_id = Guid.NewGuid(), name = "X", amount = 1 });
        Assert.Equal("crm_unknown_reference", await unknownAccount.ProblemCodeAsync());
        using var missing = await client.GetAtAsync($"{Root}/accounts/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        using var badActivity = await client.PostAsJsonAsync(Root + "/activities", new { subject = "x", type = "nope" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badActivity.StatusCode);
    }

    private static Task<JsonElement> OkAsync(HttpResponseMessage response) => ReadAsync(response, HttpStatusCode.OK);

    private static Task<JsonElement> ReadAsync(HttpResponseMessage response, HttpStatusCode expected) =>
        response.ReadJsonExpectingAsync(expected);
}
