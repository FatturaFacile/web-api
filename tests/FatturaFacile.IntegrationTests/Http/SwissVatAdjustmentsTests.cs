// <copyright file="SwissVatAdjustmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SwissVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SwissVatAdjustmentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_WorksOutTheAmountAndTheBox()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaCreate");

        using var response = await world.Client.PostAsJsonAsync(AdjustmentsRoot, AdjustmentBody());
        var json = await response.ReadJsonAsync();

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Input tax adjustment created successfully", json.GetProperty("message").GetString());
        Assert.Equal(("autoconsumo", "415", "2026-03-01", 2026, "81.00", "1000.00", "8.10", "draft"), (data.GetProperty("adjustment_type").GetString(), data.GetProperty("afc_box").GetString(), data.GetProperty("effective_date").GetString(), data.GetProperty("fiscal_year").GetInt32(), data.GetProperty("adjustment_amount_chf").GetString(), data.GetProperty("original_cost_chf").GetString(), data.GetProperty("original_vat_rate").GetString(), data.GetProperty("status").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("swiss_vat_return_id").ValueKind);
        Assert.False(string.IsNullOrEmpty(data.GetProperty("legal_basis").GetString()));
    }

    [Fact]
    public async Task Create_WithAnExplicitAmountKeepsIt()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaExplicit");

        using var response = await world.Client.PostAsJsonAsync(AdjustmentsRoot, new { adjustment_type = "subsidy_reduction", effective_date = "2025-06-30", description = "Grant", adjustment_amount_chf = 250.5, asset_category = "movable", reference_document = "R-1", notes = "n", years_elapsed = 2, private_or_exempt_ratio = 50 });

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("250.50", "420", 2025, "movable", "R-1", "n", 2, "50.00"), (data.GetProperty("adjustment_amount_chf").GetString(), data.GetProperty("afc_box").GetString(), data.GetProperty("fiscal_year").GetInt32(), data.GetProperty("asset_category").GetString(), data.GetProperty("reference_document").GetString(), data.GetProperty("notes").GetString(), data.GetProperty("years_elapsed").GetInt32(), data.GetProperty("private_or_exempt_ratio").GetString()));
    }

    [Fact]
    public async Task Create_WithoutAnAmountOrTheInputsToWorkItOut_Answers422()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaNoAmount");

        using var response = await world.Client.PostAsJsonAsync(AdjustmentsRoot, new { adjustment_type = "degrassazione", effective_date = "2026-01-01", description = "No data" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["adjustment_amount_chf"], await UsTaxTestSupport.UsTaxErrorKeysAsync(response));
    }

    [Fact]
    public async Task Create_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaInvalid");

        using var empty = await world.Client.PostAsJsonAsync(AdjustmentsRoot, new { });
        using var values = await world.Client.PostAsJsonAsync(AdjustmentsRoot, new { adjustment_type = "x", effective_date = "2026-01-01", description = new string('d', 501), asset_category = "x", original_cost_chf = 0, adjustment_amount_chf = 0, original_vat_rate = 101, private_or_exempt_ratio = -1, years_elapsed = 31 });
        using var types = await world.Client.PostAsJsonAsync(AdjustmentsRoot, new { adjustment_type = 1, effective_date = "no", description = 5, original_cost_chf = "x", years_elapsed = "x" });

        Assert.All(new[] { empty, values, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["adjustment_type", "description", "effective_date"], await UsTaxTestSupport.UsTaxErrorKeysAsync(empty));
        var keys = await UsTaxTestSupport.UsTaxErrorKeysAsync(values);
        Assert.Contains("adjustment_type", keys);
        Assert.Contains("original_vat_rate", keys);
        Assert.Contains("years_elapsed", keys);
        Assert.Contains("adjustment_type", await UsTaxTestSupport.UsTaxErrorKeysAsync(types));
    }

    [Fact]
    public async Task Update_RecomputesTheAmountWhenAFormulaInputChanges()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaUpdate");
        var created = await world.Client.CreateAdjustmentAsync(AdjustmentBody());
        var path = $"{AdjustmentsRoot}/{created.Id()}";

        using var recomputed = await world.Client.PutAsJsonAsync(path, new { original_cost_chf = 2000, description = "Bigger laptop" });
        var json = await recomputed.ReadJsonAsync();
        using var untouched = await world.Client.PutAsJsonAsync(path, new { notes = "only a note" });
        using var explicitAmount = await world.Client.PutAsJsonAsync(path, new { adjustment_amount_chf = 10 });

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, recomputed.StatusCode);
        Assert.Equal("Input tax adjustment updated successfully", json.GetProperty("message").GetString());
        Assert.Equal(("162.00", "Bigger laptop"), (data.GetProperty("adjustment_amount_chf").GetString(), data.GetProperty("description").GetString()));
        var kept = (await untouched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("162.00", "only a note"), (kept.GetProperty("adjustment_amount_chf").GetString(), kept.GetProperty("notes").GetString()));
        Assert.Equal("10.00", (await explicitAmount.ReadJsonAsync()).GetProperty("data").GetProperty("adjustment_amount_chf").GetString());
    }

    [Fact]
    public async Task Update_RejectsNullRequiredFieldsAndInvalidValues()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaUpdateInvalid");
        var created = await world.Client.CreateAdjustmentAsync(AdjustmentBody());
        var path = $"{AdjustmentsRoot}/{created.Id()}";

        using var nulls = await world.Client.PutAsJsonAsync(path, new { adjustment_type = (string?)null, effective_date = (string?)null, description = (string?)null });
        using var values = await world.Client.PutAsJsonAsync(path, new { original_cost_chf = -5 });

        Assert.Equal(["adjustment_type", "description", "effective_date"], await UsTaxTestSupport.UsTaxErrorKeysAsync(nulls));
        Assert.Equal(["original_cost_chf"], await UsTaxTestSupport.UsTaxErrorKeysAsync(values));
    }

    [Fact]
    public async Task Approve_FreezesTheAdjustment()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaApprove");
        var created = await world.Client.CreateAdjustmentAsync(AdjustmentBody());
        var path = $"{AdjustmentsRoot}/{created.Id()}";

        using var approved = await world.Client.PostAsJsonAsync(path + "/approve", new { });
        var json = await approved.ReadJsonAsync();
        using var again = await world.Client.PostAsJsonAsync(path + "/approve", new { });
        using var update = await world.Client.PutAsJsonAsync(path, new { notes = "x" });
        using var delete = await world.Client.DeleteAsync(new Uri(path, UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("Input tax adjustment approved successfully", json.GetProperty("message").GetString());
        Assert.Equal("approved", json.GetProperty("data").GetProperty("status").GetString());
        Assert.All(new[] { again, update, delete }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal("swiss_vat_adjustment_locked", (await update.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Delete_RemovesADraft()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaDelete");
        var created = await world.Client.CreateAdjustmentAsync(AdjustmentBody());
        var path = $"{AdjustmentsRoot}/{created.Id()}";

        using var response = await world.Client.DeleteAsync(new Uri(path, UriKind.Relative));
        var json = await response.ReadJsonAsync();
        var list = await world.Client.ReadDataAsync(AdjustmentsRoot);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Input tax adjustment deleted successfully", json.GetProperty("message").GetString());
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task MissingOrForeignAdjustments_Answer404()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaMissing");
        using var other = await factory.SeedSwissVatWorldAsync("SvaMissingOther");
        var theirs = await other.Client.CreateAdjustmentAsync(AdjustmentBody());

        foreach (var id in new[] { Guid.NewGuid().ToString(), theirs.Id() })
        {
            using var update = await world.Client.PutAsJsonAsync($"{AdjustmentsRoot}/{id}", new { notes = "x" });
            using var delete = await world.Client.DeleteAsync(new Uri($"{AdjustmentsRoot}/{id}", UriKind.Relative));
            using var approve = await world.Client.PostAsJsonAsync($"{AdjustmentsRoot}/{id}/approve", new { });
            Assert.All(new[] { update, delete, approve }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        }

        var own = await world.Client.ReadDataAsync(AdjustmentsRoot);
        var theirList = await other.Client.ReadDataAsync(AdjustmentsRoot);
        Assert.Equal(0, own.GetArrayLength());
        Assert.Equal(1, theirList.GetArrayLength());
    }

    [Fact]
    public async Task Index_FiltersByYearAndStatusNewestFirst()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaFilter");
        var old = await world.Client.CreateAdjustmentAsync(AdjustmentBody("Old", "2025-02-01"));
        _ = await world.Client.CreateAdjustmentAsync(AdjustmentBody("Newer", "2026-02-01"));
        _ = await world.Client.CreateAdjustmentAsync(AdjustmentBody("Newest", "2026-09-01"));
        using var approve = await world.Client.PostAsJsonAsync($"{AdjustmentsRoot}/{old.Id()}/approve", new { });

        var all = await world.Client.ReadDataAsync(AdjustmentsRoot);
        var year = await world.Client.ReadDataAsync(AdjustmentsRoot + "?year=2026");
        var approved = await world.Client.ReadDataAsync(AdjustmentsRoot + "?status=approved");
        var none = await world.Client.ReadDataAsync(AdjustmentsRoot + "?year=2026&status=approved");

        Assert.Equal(["Newest", "Newer", "Old"], all.EnumerateArray().Select(r => r.GetProperty("description").GetString()));
        Assert.Equal(2, year.GetArrayLength());
        Assert.Equal("Old", Assert.Single(approved.EnumerateArray()).GetProperty("description").GetString());
        Assert.Equal(0, none.GetArrayLength());
    }

    [Fact]
    public async Task Index_RejectsAnInvalidYear()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaBadYear");

        using var response = await world.Client.GetAsync(new Uri(AdjustmentsRoot + "?year=abc", UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["year"], await UsTaxTestSupport.UsTaxErrorKeysAsync(response));
    }

    [Fact]
    public async Task Writes_WithAnIdempotencyKey_ReplayTheStoredResponse()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvaIdem");
        var key = "sva-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PostIdempotentAsync(AdjustmentsRoot, AdjustmentBody(), key);
        using var replay = await world.Client.PostIdempotentAsync(AdjustmentsRoot, AdjustmentBody(), key);
        var list = await world.Client.ReadDataAsync(AdjustmentsRoot);
        var id = (await first.ReadJsonAsync()).GetProperty("data").Id();
        var deleteKey = "svd-" + Guid.NewGuid().ToString("N");
        using var deleted = await world.Client.DeleteIdempotentAsync($"{AdjustmentsRoot}/{id}", deleteKey);
        using var deletedAgain = await world.Client.DeleteIdempotentAsync($"{AdjustmentsRoot}/{id}", deleteKey);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deletedAgain.StatusCode);
    }
}
