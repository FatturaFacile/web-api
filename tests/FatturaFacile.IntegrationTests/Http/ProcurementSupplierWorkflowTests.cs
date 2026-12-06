// <copyright file="ProcurementSupplierWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementSupplierWorkflowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Documents_AreAddedAndListed()
    {
        var world = await factory.SeedProcurementWorldAsync("PrDocs");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateSupplierAsync("DOC-1");

        using var created = await http.PostAsJsonAsync($"{SuppliersRoot}/{id}/documents", new { document_type = "DURC", expires_at = "2030-01-01", is_mandatory = true });
        var listed = await http.ReadDataAsync($"{SuppliersRoot}/{id}/documents");
        using var invalid = await http.PostAsJsonAsync($"{SuppliersRoot}/{id}/documents", new { issued_at = "bad" });
        using var missing = await http.PostAsJsonAsync($"{SuppliersRoot}/{Guid.NewGuid()}/documents", new { document_type = "DURC" });
        using var missingList = await http.GetAtAsync($"{SuppliersRoot}/{Guid.NewGuid()}/documents");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingList.StatusCode);
    }

    [Fact]
    public async Task Qualification_IsUpdatedAndBlockedByAnExpiredMandatoryDocument()
    {
        var world = await factory.SeedProcurementWorldAsync("PrQual");
        var ok = await factory.AddSupplierAsync(world.Tenant, "Q-1");
        var blocked = await factory.AddSupplierAsync(world.Tenant, "Q-2");
        await factory.AddSupplierDocumentAsync(world.Tenant, blocked, "DURC", new DateOnly(2020, 1, 1), mandatory: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var good = await http.PutAsJsonAsync($"{SuppliersRoot}/{ok}/qualification", new { qualification_status = "preferred", over_receipt_tolerance_percent = 3 });
        using var expired = await http.PutAsJsonAsync($"{SuppliersRoot}/{blocked}/qualification", new { qualification_status = "qualified" });
        using var invalid = await http.PutAsJsonAsync($"{SuppliersRoot}/{ok}/qualification", new { qualification_status = "x" });
        using var missing = await http.PutAsJsonAsync($"{SuppliersRoot}/{Guid.NewGuid()}/qualification", new { qualification_status = "qualified" });

        Assert.Equal(HttpStatusCode.OK, good.StatusCode);
        Assert.Equal("preferred", (await good.ReadJsonAsync()).GetProperty("data").GetProperty("qualification_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, expired.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Evaluations_AreRecordedAndComputed()
    {
        var world = await factory.SeedProcurementWorldAsync("PrEval");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateSupplierAsync("EV-1");

        using var recorded = await http.PostAsJsonAsync($"{SuppliersRoot}/{id}/evaluations", new
        {
            evaluation_period_start = "2026-01-01",
            evaluation_period_end = "2026-03-31",
            on_time_delivery_rate = 90,
            quality_acceptance_rate = 80,
            price_competitiveness_score = 70,
            overall_rating = "A",
            is_approved_vendor = true,
        });
        using var computed = await http.PostAsJsonAsync($"{SuppliersRoot}/{id}/evaluations/compute", new { from = "2026-01-01", to = "2026-12-31" });
        using var computedWithoutBody = await http.PostAsync($"{SuppliersRoot}/{id}/evaluations/compute", content: null);
        using var invalid = await http.PostAsJsonAsync($"{SuppliersRoot}/{id}/evaluations", new { evaluation_period_start = "2026-03-01", evaluation_period_end = "2026-01-01" });
        using var missing = await http.PostAsJsonAsync($"{SuppliersRoot}/{Guid.NewGuid()}/evaluations/compute", new { });

        Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        Assert.Equal(HttpStatusCode.Created, computed.StatusCode);
        Assert.Equal(HttpStatusCode.Created, computedWithoutBody.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task PerformanceScorecardAndSrmScorecard_AreReadable()
    {
        var world = await factory.SeedProcurementWorldAsync("PrPerf");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateSupplierAsync("PF-1");

        var performance = await http.ReadDataAsync($"{SuppliersRoot}/{id}/performance?from=2026-01-01&to=2026-12-31");
        var scorecard = await http.ReadDataAsync($"{SuppliersRoot}/{id}/scorecard?year=2026&quarter=2");
        var current = await http.ReadDataAsync($"{SuppliersRoot}/{id}/scorecard");
        var srm = await http.ReadDataAsync($"{SuppliersRoot}/{id}/srm-scorecard?from=2026-01-01&to=2026-12-31");
        using var badYear = await http.GetAtAsync($"{SuppliersRoot}/{id}/scorecard?year=9001");
        using var badPeriod = await http.GetAtAsync($"{SuppliersRoot}/{id}/performance?from=bad");
        using var missing = await http.GetAtAsync($"{SuppliersRoot}/{Guid.NewGuid()}/srm-scorecard");

        Assert.Equal(0, performance.GetProperty("receipt_lines").GetInt32());
        Assert.Equal(2, scorecard.GetProperty("quarter").GetInt32());
        Assert.Equal(JsonValueKind.Object, current.ValueKind);
        Assert.Equal(JsonValueKind.Object, srm.ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Settings_AreReadAndUpdated()
    {
        var world = await factory.SeedProcurementWorldAsync("PrSettings");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var initial = await http.ReadDataAsync(Root + "/settings");
        using var updated = await http.PutAsJsonAsync(Root + "/settings", new { price_tolerance_percent = 4, budget_enforcement_policy = "hard_block", ncr_penalty_minor = 3 });
        using var invalid = await http.PutAsJsonAsync(Root + "/settings", new { price_tolerance_percent = 101, budget_enforcement_policy = "x" });
        using var readerUpdate = await reader.PutAsJsonAsync(Root + "/settings", new { });
        using var readerShow = await reader.GetAtAsync(Root + "/settings");
        using var deniedShow = await denied.GetAtAsync(Root + "/settings");
        using var anonymous = await factory.CreateHttpsClient(handleCookies: false).GetAtAsync(Root + "/settings");

        Assert.Equal("warning", initial.GetProperty("budget_enforcement_policy").GetString());
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("hard_block", (await updated.ReadJsonAsync()).GetProperty("data").GetProperty("budget_enforcement_policy").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
    }

    [Fact]
    public async Task Settings_AreIsolatedPerTenant()
    {
        var world = await factory.SeedProcurementWorldAsync("PrSetOwn");
        var other = await factory.SeedProcurementWorldAsync("PrSetOther");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var update = await http.PutAsJsonAsync(Root + "/settings", new { ncr_penalty_major = 9 });
        var theirs = await otherHttp.ReadDataAsync(Root + "/settings");

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal(5, theirs.GetProperty("ncr_penalty_major").GetInt32());
    }
}
