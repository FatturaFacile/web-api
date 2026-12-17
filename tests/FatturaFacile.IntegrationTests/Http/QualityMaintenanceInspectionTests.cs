// <copyright file="QualityMaintenanceInspectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Inspection plans, inspections and calibration status over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityMaintenanceInspectionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Plans = "/api/v1/qmc/inspection-plans";
    private const string Inspections = "/api/v1/qmc/inspections";
    private const string Instruments = "/api/v1/quality/instruments";

    private static readonly object[] Items =
    [
        new { characteristic_code = "D", name = "Diameter", inspection_type = "quantitative", lsl = 9, nominal = 10, usl = 11, severity = "major" },
        new { characteristic_code = "S", name = "Surface", inspection_type = "qualitative" },
        new { characteristic_code = "P", name = "Pores", inspection_type = "attribute", max_defects = 2, is_mandatory = false },
    ];

    /// <summary>A plan is created, changed, activated, revised and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Plans_AreCreated_Activated_Revised_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("QmcPlans");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var first = await client.CreateAsync(Plans, new { code = "ip-1", name = "Shaft", scope = "incoming", standards = new { iso_9001 = true }, items = Items });
        var item = $"{Plans}/{first.Id()}";
        using var invalid = await client.PostAsJsonAsync(Plans, new { code = "a b", scope = "x", sampling_method = "aql", item_id = Guid.NewGuid(), items = new[] { new { inspection_type = "quantitative" } } });
        using var duplicate = await client.PostAsJsonAsync(Plans, new { code = "IP-1", name = "x", scope = "final", items = Items });
        using var denied = await reader.DeleteAtAsync(item);
        using var draftRevision = await client.PostAsJsonAsync($"{item}/revisions", new { });
        using var changed = await client.PutAsJsonAsync(item, new { name = "Shaft 2", items = Items });
        using var activated = await client.PostAtAsync($"{item}/activate");
        using var again = await client.PostAtAsync($"{item}/activate");
        var revision = await client.CreateAsync($"{item}/revisions", new { description = "Second" });
        using var locked = await client.PutAsJsonAsync(item, new { name = "no" });
        using var listed = await reader.GetAtAsync($"{Plans}?status=active&scope=incoming&q=ip-&is_active=true&sampling_method=full");
        using var shown = await reader.GetAtAsync($"{Plans}/{revision.Id()}");
        using var deleted = await client.DeleteAtAsync($"{Plans}/{revision.Id()}");
        using var gone = await client.GetAtAsync($"{Plans}/{revision.Id()}");

        Assert.Equal("IP-1", first.GetProperty("code").GetString());
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "scope", "aql_level", "item_id", "items.0.characteristic_code", "items.0.name", "items.0.lsl" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, draftRevision.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("active", (await activated.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(2, revision.GetProperty("revision").GetInt32());
        Assert.Equal(3, revision.GetProperty("items").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(["IP-1"], (await listed.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A rejected inspection raises one non-conformity; unusable instruments are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inspections_AreEvaluated_AndRaiseOneNonconformity()
    {
        var world = await factory.SeedPurchasesWorldAsync("QmcInspections");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = (await client.CreateAsync(Plans, new { code = "IP-2", name = "Shaft", scope = "incoming", items = Items })).Id();
        using var draft = await client.PostAsJsonAsync(Inspections, new { plan_id = plan });
        _ = await client.PostAtAsync($"{Plans}/{plan}/activate");
        var instrument = (await client.CreateAsync(Instruments, new { code = "G-1", name = "Gauge", calibration_interval_days = 100 })).Id();

        var started = await client.CreateAsync(Inspections, new { plan_id = plan, lot_number = "L-1", quantity_inspected = 10 });
        var item = $"{Inspections}/{started.Id()}";
        using var planInUse = await client.DeleteAtAsync($"{Plans}/{plan}");
        using var overdue = await client.PutAsJsonAsync($"{item}/results", new { instrument_id = instrument, results = new[] { new { characteristic_code = "D", measured_value = 10 } } });
        using var unknown = await client.PutAsJsonAsync($"{item}/results", new { results = new[] { new { characteristic_code = "Z" } } });
        using var incomplete = await client.PostAsJsonAsync($"{item}/complete", new { });
        using var early = await client.PostAtAsync($"{item}/ncr");
        using var recorded = await client.PutAsJsonAsync($"{item}/results", new { results = new object[] { new { characteristic_code = "D", measured_value = 12 }, new { characteristic_code = "S", qualitative_result = "pass" } } });
        using var withoutNotes = await client.PostAsJsonAsync($"{item}/complete", new { override_status = "passed" });
        using var completed = await client.PostAsJsonAsync($"{item}/complete", new { quantity_rejected = 1 });
        using var closed = await client.PostAsJsonAsync($"{item}/complete", new { });
        using var raised = await client.PostAtAsync($"{item}/ncr");
        using var listed = await client.GetAtAsync($"{Inspections}?status=rejected&plan_id={plan}&q=l-1&from=2000-01-01&to=2999-01-01");
        using var shown = await client.GetAtAsync(item);
        using var calibration = await client.GetAtAsync("/api/v1/qmc/instruments/calibration-status?status=overdue&q=g-");
        using var missing = await client.GetAtAsync($"{Inspections}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, draft.StatusCode);
        Assert.Equal("pending", started.GetProperty("status").GetString());
        Assert.StartsWith("INSP-", started.GetProperty("number").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, planInUse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overdue.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, recorded.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutNotes.StatusCode);
        var done = (await completed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", done.GetProperty("status").GetString());
        Assert.Equal(1, done.GetProperty("summary").GetProperty("failed").GetInt32());
        Assert.NotEqual(JsonValueKind.Null, done.GetProperty("ncr_id").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.Equal(done.GetProperty("ncr_id").GetString(), (await raised.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(["L-1"], (await listed.ReadJsonAsync()).Strings("lot_number"));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(["G-1"], (await calibration.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
