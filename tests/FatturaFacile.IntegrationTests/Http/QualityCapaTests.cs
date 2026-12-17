// <copyright file="QualityCapaTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The root cause analyses and the corrective and preventive actions of the quality module.</summary>
/// <param name="factory">The API host.</param>
public sealed class QualityCapaTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/quality";

    [Fact]
    public async Task Analyses_AreOpened_Changed_Concluded_AndRemoved()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityRca");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync($"{Root}/nonconformities", new { title = "Crack", source = "internal" })).Id();
        var list = $"{Root}/nonconformities/{id}/analyses";

        var whys = (await client.CreateAsync(list, new { method = "five_whys", problem_statement = "Why?", content = new { whys = new[] { new { question = "Why?", answer = "Heat" } } } })).Id();
        var fish = (await client.CreateAsync(list, new { method = "ishikawa", problem_statement = "Causes", content = new { categories = new { man = new[] { new { text = "Training", sub_causes = new[] { "New staff" } } } } } })).Id();
        var report = (await client.CreateAsync(list, new { method = "eight_d", problem_statement = "8D", content = new { d1 = new { leader = "Anna", members = new[] { new { name = "Bo" } } }, d2 = new { who = "Line 1" }, d7 = new { measures = new[] { new { type = "sop", description = "Update" } } }, d8 = new { closed = true } } })).Id();

        using var invalid = await client.PostAsJsonAsync(list, new { method = "eight_d", problem_statement = "8D", content = new { d7 = new { measures = new[] { new { type = "x", description = "y" } } } } });
        using var emptyWhys = await client.PostAsJsonAsync(list, new { method = "five_whys", problem_statement = "x", content = new { whys = Array.Empty<object>() } });
        using var badCategory = await client.PostAsJsonAsync(list, new { method = "ishikawa", problem_statement = "x", content = new { categories = new { money = Array.Empty<object>() } } });
        using var filtered = await client.GetAtAsync($"{list}?method=ishikawa");
        using var changed = await client.PutAsJsonAsync($"{Root}/analyses/{whys}", new { verification_notes = "Checked", content = new { whys = new[] { new { answer = "Cold" } } } });
        using var badChange = await client.PutAsJsonAsync($"{Root}/analyses/{fish}", new { content = new { whys = Array.Empty<object>() } });
        using var noCause = await client.PostAtAsync($"{Root}/analyses/{whys}/conclude");
        using var concluded = await client.PostAsJsonAsync($"{Root}/analyses/{whys}/conclude", new { root_cause = "Oven" });
        using var shown = await client.GetAtAsync($"{Root}/analyses/{whys}");
        using var removed = await client.DeleteAtAsync($"{Root}/analyses/{report}");
        using var missing = await client.GetAtAsync($"{Root}/analyses/{report}");
        using var detail = await client.GetAtAsync($"{Root}/nonconformities/{id}");
        using var pdf = await client.GetAtAsync($"{Root}/nonconformities/{id}/report");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyWhys.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCategory.StatusCode);
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badChange.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCause.StatusCode);
        Assert.Equal(HttpStatusCode.OK, concluded.StatusCode);
        var analysis = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("concluded", analysis.GetProperty("status").GetString());
        Assert.Equal("Cold", analysis.GetProperty("content").GetProperty("whys")[0].GetProperty("answer").GetString());
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var record = (await detail.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Oven", record.GetProperty("root_cause").GetString());
        Assert.Equal("rca_in_progress", record.GetProperty("status").GetString());
        Assert.Equal(2, record.GetProperty("rca_analyses").GetArrayLength());
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task Actions_AreRaised_Executed_AndVerified()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityCapa");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await client.CreateAsync($"{Root}/nonconformities", new { title = "Leak", source = "internal" })).Id();
        var analysis = (await client.CreateAsync($"{Root}/nonconformities/{id}/analyses", new { method = "five_whys", problem_statement = "Why?", content = new { whys = new[] { new { answer = "Seal" } } } })).Id();
        var actions = $"{Root}/capa-actions";

        var first = await client.CreateAsync(actions, new { title = "Replace seal", owner_id = world.Owner, due_date = "2020-01-01", nonconformity_id = id, root_cause_analysis_id = analysis, verification_delay_days = 30 });
        var action = $"{actions}/{first.Id()}";
        var standalone = (await client.CreateAsync(actions, new { title = "Train", type = "preventive", owner_id = world.Owner, due_date = "2030-01-01" })).Id();

        using var invalid = await client.PostAsJsonAsync(actions, new { owner_id = Guid.NewGuid(), root_cause_analysis_id = Guid.NewGuid(), effectiveness_check_due_date = "2000-01-01", due_date = "2030-01-01" });
        using var unknownRecord = await client.PostAsJsonAsync(actions, new { title = "x", owner_id = world.Owner, due_date = "2030-01-01", nonconformity_id = Guid.NewGuid() });
        using var inUse = await client.DeleteAtAsync($"{Root}/analyses/{analysis}");
        using var overdue = await client.GetAtAsync($"{actions}?overdue=1&q=seal&type=corrective&status=open&nonconformity_id={id}&owner_id={world.Owner}");
        using var changed = await client.PutAsJsonAsync(action, new { title = "Replace the seal", implementation_notes = "Ordered" });
        using var started = await client.PostAtAsync($"{action}/start");
        using var startedAgain = await client.PostAtAsync($"{action}/start");
        using var completed = await client.PostAsJsonAsync($"{action}/complete", new { implementation_notes = "Fitted" });
        using var locked = await client.PutAsJsonAsync(action, new { title = "Again" });
        using var noPlan = await client.PostAsJsonAsync($"{action}/schedule-verification", new { });
        using var planned = await client.PostAsJsonAsync($"{action}/schedule-verification", new { verification_delay_days = 60, verification_criteria = "No leak" });
        using var pending = await client.GetAtAsync($"{actions}?pending_verification=1");
        using var late = await client.GetAtAsync($"{actions}?verification_overdue=1");
        using var ineffective = await client.PostAsJsonAsync($"{action}/verify-effectiveness", new { result = "not_effective", notes = "Still leaks", raise_follow_up = true });
        using var cancelled = await client.PostAtAsync($"{action}/cancel");
        using var unverifiable = await client.PostAsJsonAsync($"{actions}/{standalone}/verify-effectiveness", new { result = "effective" });
        using var finished = await client.PostAtAsync($"{actions}/{standalone}/complete");
        using var verified = await client.PostAsJsonAsync($"{actions}/{standalone}/verify-effectiveness", new { result = "effective" });
        using var shown = await client.GetAtAsync(action);
        using var all = await client.GetAtAsync(actions);
        using var forbidden = await reader.PostAtAsync($"{action}/start");
        using var missing = await client.GetAtAsync($"{actions}/{Guid.NewGuid()}");
        using var timeline = await client.GetAtAsync($"{Root}/nonconformities/{id}/timeline");

        Assert.Equal("capa_in_progress", (await (await client.GetAtAsync($"{Root}/nonconformities/{id}")).ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "title", "owner_id", "root_cause_analysis_id", "effectiveness_check_due_date" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknownRecord.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inUse.StatusCode);
        Assert.Equal(1, (await overdue.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, started.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, startedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noPlan.StatusCode);
        Assert.Equal(HttpStatusCode.OK, planned.StatusCode);
        Assert.Equal(1, (await pending.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await late.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("ineffective", (await ineffective.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unverifiable.StatusCode);
        Assert.Equal(HttpStatusCode.OK, finished.StatusCode);
        Assert.Equal("verified", (await verified.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("Fitted", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("implementation_notes").GetString());
        Assert.Equal(3, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.True((await timeline.ReadJsonAsync()).GetProperty("data").GetArrayLength() > 8);
    }
}
