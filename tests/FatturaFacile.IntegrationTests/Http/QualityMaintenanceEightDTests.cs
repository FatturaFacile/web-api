// <copyright file="QualityMaintenanceEightDTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Non-conformities with details and 8D reports over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityMaintenanceEightDTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Ncrs = "/api/v1/qmc/ncrs";
    private const string Reports = "/api/v1/qmc/eight-d";

    /// <summary>A non-conformity is raised, changed, contained, filtered and escalated once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ncrs_AreRaised_Contained_AndEscalatedOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("QmcNcrs");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var raised = await client.CreateAsync(Ncrs, new { title = "Scratched shaft", severity = "major", lot_number = "L-9", extended_status = "draft", due_date = "2000-01-01" });
        var item = $"{Ncrs}/{raised.Id()}";
        using var invalid = await client.PostAsJsonAsync(Ncrs, new { severity = "x", quantity_affected = -1, product_id = Guid.NewGuid(), owner_id = Guid.NewGuid(), extended_status = "verification" });
        using var denied = await reader.PostAsJsonAsync(Ncrs, new { title = "x" });
        using var tooEarly = await client.PutAsJsonAsync($"{item}/details", new { extended_status = "verification" });
        using var changed = await client.PutAsJsonAsync($"{item}/details", new { defect_code = "SCR", estimated_cost = 12.5 });
        using var listed = await reader.GetAtAsync($"{Ncrs}?extended_status=draft&lot_number=L-9&overdue=1&severity=major&q=scratched");
        using var noAction = await client.PostAsJsonAsync($"{item}/containment", new { disposition = "x" });
        using var contained = await client.PostAsJsonAsync($"{item}/containment", new { disposition = "quarantine", action = "Blocked the lot", quantity_affected = 5 });
        using var draftAgain = await client.PutAsJsonAsync($"{item}/details", new { extended_status = "draft" });
        using var escalated = await client.PostAtAsync($"{item}/escalate-to-8d");
        using var again = await client.PostAsJsonAsync($"{item}/escalate-to-8d", new { title = "Ignored" });
        using var shown = await reader.GetAtAsync(item);
        using var missing = await client.GetAtAsync($"{Ncrs}/{Guid.NewGuid()}");

        Assert.Equal("draft", raised.GetProperty("effective_status").GetString());
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "title", "severity", "quantity_affected", "product_id", "owner_id", "extended_status" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooEarly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(["L-9"], (await listed.ReadJsonAsync()).Strings("lot_number"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAction.StatusCode);
        Assert.Equal("containment_applied", (await contained.ReadJsonAsync()).GetProperty("data").GetProperty("effective_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, draftAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Created, escalated.StatusCode);
        var report = (await escalated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(report.Id(), (await again.ReadJsonAsync()).GetProperty("data").Id());
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, detail.GetProperty("eight_d_reports").GetArrayLength());
        Assert.Equal("SCR", detail.GetProperty("defect_code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A report goes through the disciplines and mirrors its corrective action as CAPA.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EightD_MovesThroughTheDisciplines()
    {
        var world = await factory.SeedPurchasesWorldAsync("QmcEightD");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ncr = (await client.CreateAsync(Ncrs, new { title = "Leak" })).Id();

        using var untitled = await client.PostAsJsonAsync(Reports, new { origin = "audit" });
        using var withoutNcr = await client.PostAsJsonAsync(Reports, new { origin = "ncr", title = "x" });
        using var unknownNcr = await client.PostAsJsonAsync(Reports, new { ncr_ids = new[] { Guid.NewGuid() } });
        var opened = await client.CreateAsync(Reports, new { ncr_ids = new[] { ncr }, target_date = "2000-01-01" });
        var item = $"{Reports}/{opened.Id()}";
        var leader = opened.GetProperty("leader_id").GetString();
        using var prohibited = await client.PutAsJsonAsync(item, new { origin = "audit" });
        using var unlinked = await client.PutAsJsonAsync(item, new { ncr_ids = Array.Empty<Guid>() });
        using var renamed = await client.PutAsJsonAsync(item, new { title = "Leak 8D", leader_id = leader });
        using var notReached = await client.PutAsJsonAsync($"{item}/disciplines/4", new { escape_point = "x" });
        using var noDiscipline = await client.PutAsJsonAsync($"{item}/disciplines/9", new { });
        using var team = await client.PutAsJsonAsync($"{item}/disciplines/1", new { leader_id = leader, members = new[] { new { user_id = leader, role = "lead" } } });
        _ = await client.PostAtAsync($"{item}/advance");
        using var incomplete = await client.PostAtAsync($"{item}/advance");
        using var problem = await client.PutAsJsonAsync($"{item}/disciplines/2", new { what = "Leak", how_many = "3" });
        _ = await client.PostAtAsync($"{item}/advance");
        using var wrongType = await client.PostAsJsonAsync($"{item}/actions", new { discipline = 3, type = "corrective", title = "x" });
        var containment = await client.CreateAsync($"{item}/actions", new { discipline = 3, type = "containment", title = "Sort stock" });
        _ = await client.PostAtAsync($"{item}/advance");
        using var cause = await client.PutAsJsonAsync($"{item}/disciplines/4", new { why_chain = new[] { "Seal" }, ishikawa = new { material = new[] { "Rubber" } }, escape_point = "Test" });
        _ = await client.PostAtAsync($"{item}/advance");
        var corrective = await client.CreateAsync($"{item}/actions", new { discipline = 5, type = "corrective", title = "New seal" });
        var action = $"{item}/actions/{corrective.Id()}";
        using var fixedType = await client.PutAsJsonAsync(action, new { type = "preventive" });
        using var started = await client.PutAsJsonAsync(action, new { status = "in_progress", title = "New seal v2", target_date = "2030-01-01" });
        using var completed = await client.PostAsJsonAsync($"{action}/complete", new { evidence_notes = "Report" });
        using var twice = await client.PostAsJsonAsync($"{action}/complete", new { });
        using var cancelled = await client.PutAsJsonAsync($"{item}/actions/{containment.Id()}", new { status = "cancelled" });
        using var unknownAction = await client.PutAsJsonAsync($"{item}/actions/{Guid.NewGuid()}", new { });
        using var listed = await client.GetAtAsync($"{Reports}?ncr_id={ncr}&overdue=true&q=8d&status=in_progress&origin=ncr&kind=corrective");
        using var shown = await client.GetAtAsync(item);
        using var missing = await client.GetAtAsync($"{Reports}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, untitled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutNcr.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownNcr.StatusCode);
        Assert.StartsWith("8D-", opened.GetProperty("number").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, prohibited.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unlinked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notReached.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noDiscipline.StatusCode);
        Assert.Equal(HttpStatusCode.OK, team.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, problem.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cause.StatusCode);
        Assert.NotNull(corrective.GetProperty("capa_action_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, fixedType.StatusCode);
        Assert.Equal(HttpStatusCode.OK, started.StatusCode);
        Assert.Equal("done", (await completed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownAction.StatusCode);
        Assert.Equal([opened.Id()], (await listed.ReadJsonAsync()).Strings("id"));
        var report = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(5, report.GetProperty("current_discipline").GetInt32());
        Assert.Equal(2, report.GetProperty("actions_count").GetInt32());
        Assert.Equal("Seal", report.GetProperty("d4_root_cause").GetProperty("why_chain")[0].GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
