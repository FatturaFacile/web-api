// <copyright file="ProjectControlTowerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The control tower of projects over HTTP: baseline against exposure, budget checks, derogations and valuations.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectControlTowerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";

    /// <summary>The control tower compares the latest baseline with the exposure and forecasts each line.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ControlTower_ForecastsEachLine()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTower");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await ProjectAsync(client, world, "C-1");
        using var empty = await client.GetAtAsync($"{Projects}/{project}/control-tower");
        _ = await SeedBaselineAsync(world, project);

        using var tower = await client.GetAtAsync($"{Projects}/{project}/control-tower");
        using var missing = await client.GetAtAsync($"{Projects}/{Guid.NewGuid()}/control-tower");

        var blank = await DataAsync(empty);
        Assert.Equal(JsonValueKind.Null, blank.GetProperty("budget").ValueKind);
        Assert.Equal(0, blank.GetProperty("wbs_rows").GetArrayLength());
        Assert.Equal(0m, blank.GetProperty("kpis").GetProperty("initial_margin_pct").GetDecimal());
        var data = await DataAsync(tower);
        Assert.Equal(1, data.GetProperty("budget").GetProperty("version_number").GetInt32());
        Assert.Equal("1000.0000", data.GetProperty("budget").GetProperty("contracted_revenue_amount").GetString());
        var kpis = data.GetProperty("kpis");
        Assert.Equal(700m, kpis.GetProperty("total_baseline").GetDecimal());
        Assert.Equal(700m, kpis.GetProperty("total_revised_budget").GetDecimal());
        Assert.Equal(100m, kpis.GetProperty("total_committed").GetDecimal());
        Assert.Equal(50m, kpis.GetProperty("total_accrued").GetDecimal());
        Assert.Equal(250m, kpis.GetProperty("total_actual").GetDecimal());
        Assert.Equal(400m, kpis.GetProperty("total_exposure").GetDecimal());
        Assert.Equal(200m, kpis.GetProperty("total_etc").GetDecimal());
        Assert.Equal(600m, kpis.GetProperty("total_eac").GetDecimal());
        Assert.Equal(30m, kpis.GetProperty("initial_margin_pct").GetDecimal());
        Assert.Equal(40m, kpis.GetProperty("expected_margin_pct").GetDecimal());
        Assert.False(kpis.GetProperty("cfo_red_alert").GetBoolean());
        var rows = data.GetProperty("wbs_rows").EnumerateArray().ToDictionary(r => r.GetProperty("cost_category").GetString()!);
        Assert.Equal(100m, rows["Materials"].GetProperty("etc").GetDecimal());
        Assert.Equal(400m, rows["Materials"].GetProperty("eac").GetDecimal());
        Assert.Equal(100m, rows["InternalLabor"].GetProperty("manual_etc_override").GetDecimal());
        Assert.Equal(200m, rows["InternalLabor"].GetProperty("eac").GetDecimal());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("latest_valuation").ValueKind);
        Assert.Equal(0, data.GetProperty("pending_derogations").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A purchase order over the tolerance is blocked and opens a derogation, which can be approved or converted once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PoBudgetCheck_BlocksOverruns_AndDerogationsAreDecided()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTowerPo");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "C-2");
        var scene = await SeedBaselineAsync(world, project);
        var check = $"{Projects}/{project}/po-budget-check";
        var order = Guid.NewGuid();

        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await reader.PostAsJsonAsync(check, new { wbs_node_id = scene.Materials, purchase_order_id = order, cost_category = "Materials", amount = 80 });
        using var invalid = await client.PostAsJsonAsync(check, new { wbs_node_id = "x", cost_category = "Gold", amount = -1 });
        using var missing = await client.PostAsJsonAsync($"{Projects}/{Guid.NewGuid()}/po-budget-check", new { wbs_node_id = scene.Materials, purchase_order_id = order, cost_category = "Materials", amount = 80 });
        using var fits = await client.PostAsJsonAsync(check, new { wbs_node_id = scene.Materials, purchase_order_id = order, cost_category = "Materials", amount = 80 });
        using var unbudgeted = await client.PostAsJsonAsync(check, new { wbs_node_id = Guid.NewGuid(), purchase_order_id = order, cost_category = "Travel", amount = 10 });
        using var blocked = await client.PostAsJsonAsync(check, new { wbs_node_id = scene.Materials, purchase_order_id = order, cost_category = "Materials", amount = 200 });
        using var second = await client.PostAsJsonAsync(check, new { wbs_node_id = scene.Materials, purchase_order_id = Guid.NewGuid(), cost_category = "Materials", amount = 150 });

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var allowed = await fits.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, fits.StatusCode);
        Assert.True(allowed.GetProperty("success").GetBoolean());
        Assert.Equal("approved", allowed.GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(440m, allowed.GetProperty("data").GetProperty("tolerance_limit").GetDecimal());
        Assert.Equal(380m, allowed.GetProperty("data").GetProperty("projected_exposure").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unbudgeted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        var refusal = await blocked.ReadJsonAsync();
        Assert.False(refusal.GetProperty("success").GetBoolean());
        var data = refusal.GetProperty("data");
        Assert.Equal("blocked_budget_overrun", data.GetProperty("status").GetString());
        Assert.Equal(60m, data.GetProperty("overrun_amount").GetDecimal());
        var derogation = data.GetProperty("derogation_id").GetString();
        var other = (await second.ReadJsonAsync()).GetProperty("data").GetProperty("derogation_id").GetString();

        using var tower = await client.GetAtAsync($"{Projects}/{project}/control-tower");
        var pending = (await DataAsync(tower)).GetProperty("pending_derogations");
        Assert.True(pending.GetArrayLength() >= 2);
        Assert.Equal("pending", pending[0].GetProperty("status").GetString());

        var route = $"{Projects}/{project}/derogations";
        using var deniedApprove = await member.PostAsJsonAsync($"{route}/{derogation}/approve", new { decision_notes = "ok" });
        using var tooLong = await client.PostAsJsonAsync($"{route}/{derogation}/approve", new { decision_notes = new string('x', 2001) });
        using var unknown = await client.PostAtAsync($"{route}/{Guid.NewGuid()}/approve");
        using var elsewhere = await client.PostAtAsync($"{Projects}/{Guid.NewGuid()}/derogations/{derogation}/approve");
        using var approved = await client.PostAsJsonAsync($"{route}/{derogation}/approve", new { decision_notes = "Customer agreed" });
        using var twice = await client.PostAtAsync($"{route}/{derogation}/approve");
        using var converted = await client.PostAtAsync($"{route}/{derogation}/convert-change-order");
        using var convertedTwice = await client.PostAtAsync($"{route}/{derogation}/convert-change-order");
        using var deniedConvert = await member.PostAtAsync($"{route}/{other}/convert-change-order");
        using var directly = await client.PostAtAsync($"{route}/{other}/convert-change-order");
        using var unknownConvert = await client.PostAtAsync($"{route}/{Guid.NewGuid()}/convert-change-order");
        using var after = await client.GetAtAsync($"{Projects}/{project}/control-tower");

        Assert.Equal(HttpStatusCode.Forbidden, deniedApprove.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, elsewhere.StatusCode);
        var decided = await DataAsync(approved);
        Assert.Equal("approved_derogation", decided.GetProperty("status").GetString());
        Assert.Equal("Customer agreed", decided.GetProperty("decision_notes").GetString());
        Assert.Equal(world.Owner.ToString(), decided.GetProperty("decided_by").GetString());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        var change = await DataAsync(converted);
        Assert.Equal("converted_change_order", change.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, change.GetProperty("change_order_id").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, convertedTwice.StatusCode);
        Assert.Equal(HttpStatusCode.OK, directly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedConvert.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownConvert.StatusCode);
        var line = (await DataAsync(after)).GetProperty("wbs_rows").EnumerateArray().Single(r => string.Equals(r.GetProperty("cost_category").GetString(), "Materials", StringComparison.Ordinal));
        Assert.Equal(70m, line.GetProperty("approved_variations").GetDecimal());
        Assert.Equal(470m, line.GetProperty("revised_budget").GetDecimal());
    }

    /// <summary>The manual estimate of a baseline line is set, cleared and refused for lines of other projects.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task WbsLineEtc_IsSetAndCleared()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTowerEtc");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "C-3");
        var other = await ProjectAsync(client, world, "C-4");
        var scene = await SeedBaselineAsync(world, project);
        var path = $"{Projects}/{project}/wbs-lines/{scene.MaterialsLine}/etc";

        using var denied = await PatchAsync(member, path, new { manual_etc_override = 5 });
        using var absent = await PatchAsync(client, path, new { });
        using var negative = await PatchAsync(client, path, new { manual_etc_override = -1 });
        using var textual = await PatchAsync(client, path, new { manual_etc_override = "lots" });
        using var unknown = await PatchAsync(client, $"{Projects}/{project}/wbs-lines/{Guid.NewGuid()}/etc", new { manual_etc_override = 5 });
        using var foreign = await PatchAsync(client, $"{Projects}/{other}/wbs-lines/{scene.MaterialsLine}/etc", new { manual_etc_override = 5 });
        using var missing = await PatchAsync(client, $"{Projects}/{Guid.NewGuid()}/wbs-lines/{scene.MaterialsLine}/etc", new { manual_etc_override = 5 });
        using var set = await PatchAsync(client, path, new { manual_etc_override = 12.5 });
        using var cleared = await PatchAsync(client, path, new { manual_etc_override = (decimal?)null });

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, absent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, textual.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("12.5000", (await DataAsync(set)).GetProperty("manual_etc_override").GetString());
        Assert.Equal(JsonValueKind.Null, (await DataAsync(cleared)).GetProperty("manual_etc_override").ValueKind);
    }

    /// <summary>A valuation computes the estimate at completion and books the work in progress under the standard of the country.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task WipValuation_AppliesTheStandardOfTheCountry()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTowerWip");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "C-5");
        var losing = await ProjectAsync(client, world, "C-6");
        var scene = await SeedBaselineAsync(world, project);
        _ = await SeedBaselineAsync(world, losing, revenue: 300m, manualEtc: false, method: "completed_contract");
        var path = $"{Projects}/{project}/evm/wip-valuation";
        using var emptyCurve = await client.GetAtAsync($"{Projects}/{project}/evm/s-curve");
        using var cleared = await PatchAsync(client, $"{Projects}/{project}/wbs-lines/{scene.LaborLine}/etc", new { manual_etc_override = (decimal?)null });

        using var denied = await member.PostAsJsonAsync(path, new { country_code = "IT", as_of_date = "2026-06-30", pv_bcws = 300, ev_bcwp = 250 });
        using var invalid = await client.PostAsJsonAsync(path, new { country_code = "FR", pv_bcws = -1 });
        using var missing = await client.PostAsJsonAsync($"{Projects}/{Guid.NewGuid()}/evm/wip-valuation", new { country_code = "IT", as_of_date = "2026-06-30", pv_bcws = 300, ev_bcwp = 250 });
        using var italian = await client.PostAsJsonAsync(path, new { country_code = "IT", as_of_date = "2026-06-30", pv_bcws = 300, ev_bcwp = 250, billed_to_date = 100 });
        using var swiss = await client.PostAsJsonAsync($"{Projects}/{losing}/evm/wip-valuation", new { country_code = "CH", as_of_date = "2026-06-30", pv_bcws = 0, ev_bcwp = 100, is_ultra_annual = false });
        using var earlier = await client.PostAsJsonAsync(path, new { country_code = "CH", as_of_date = "2026-03-31", pv_bcws = 100, ev_bcwp = 90 });
        using var curve = await client.GetAtAsync($"{Projects}/{project}/evm/s-curve");
        using var tower = await client.GetAtAsync($"{Projects}/{project}/control-tower");
        using var unknownCurve = await client.GetAtAsync($"{Projects}/{Guid.NewGuid()}/evm/s-curve");

        Assert.Equal(0, (await DataAsync(emptyCurve)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Created, italian.StatusCode);
        var valuation = (await italian.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("IT_OIC_23_ART_93", valuation.GetProperty("standard_applied").GetString());
        Assert.Equal("250.0000", valuation.GetProperty("ac_acwp").GetString());
        Assert.Equal("1.0000", valuation.GetProperty("cpi").GetString());
        Assert.Equal("0.8333", valuation.GetProperty("spi").GetString());
        Assert.Equal("700.0000", valuation.GetProperty("eac").GetString());
        Assert.Equal("450.0000", valuation.GetProperty("etc").GetString());
        Assert.Equal("35.7143", valuation.GetProperty("poc_pct").GetString());
        Assert.Equal("257.1430", valuation.GetProperty("accrued_wip_asset_amount").GetString());
        Assert.False(valuation.GetProperty("cfo_red_alert_triggered").GetBoolean());
        Assert.Equal("IT", valuation.GetProperty("tax_schedule_payload").GetProperty("jurisdiction").GetString());
        Assert.Equal(2, valuation.GetProperty("tax_schedule_payload").GetProperty("journal_lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, swiss.StatusCode);
        var loss = (await swiss.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("CH_FER_22", loss.GetProperty("standard_applied").GetString());
        Assert.True(loss.GetProperty("cfo_red_alert_triggered").GetBoolean());
        Assert.Equal("1700.0000", loss.GetProperty("onerous_contract_loss_provision_amount").GetString());
        Assert.Equal("250.0000", loss.GetProperty("accrued_wip_asset_amount").GetString());
        Assert.Equal(HttpStatusCode.Created, earlier.StatusCode);
        var points = await DataAsync(curve);
        Assert.Equal(["2026-03-31", "2026-06-30"], points.EnumerateArray().Select(p => p.GetProperty("as_of_date").GetString()));
        Assert.Equal(250m, points[1].GetProperty("ev_bcwp").GetDecimal());
        Assert.Equal("2026-06-30", (await DataAsync(tower)).GetProperty("latest_valuation").GetProperty("as_of_date").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknownCurve.StatusCode);
    }

    private static async Task<HttpResponseMessage> PatchAsync(HttpClient client, string path, object body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, path) { Content = JsonContent.Create(body) };
        return await client.SendAsync(request).ConfigureAwait(false);
    }

    private static void Track<T>(T entity, Guid tenant, Guid? company)
        where T : ITenantEntity, ICompanyEntity
    {
        entity.AssignTenant(tenant);
        entity.AssignCompany(company);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, response.StatusCode.ToString());
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<Guid> ProjectAsync(HttpClient client, PurchasesWorld world, string number) => Guid.Parse((await client.CreateAsync(Projects, new
    {
        contact_id = world.Supplier,
        project_number = number,
        name = "Project " + number,
        project_type = "consulting",
        billing_method = "time_and_materials",
        contract_value = 1000,
        planned_start_date = "2026-01-01",
        planned_end_date = "2026-12-31",
        project_manager_user_id = world.Owner,
    })).Id());

    private async Task<Baseline> SeedBaselineAsync(PurchasesWorld world, Guid project, decimal revenue = 1000m, bool manualEtc = true, string method = "poc_cost_to_cost")
    {
        var materials = Guid.NewGuid();
        var labor = Guid.NewGuid();
        return await factory.InGlobalScopeAsync(async db =>
        {
            var company = (await db.Set<PrjProject>().IgnoreQueryFilters().SingleAsync(p => p.Id == project)).CompanyId;
            var budget = new PrjBaselineBudget { ProjectId = project, VersionNumber = 1, ContractedRevenueAmount = revenue, TargetGrossMarginPct = 20m, TolerancePct = 10m, WipMethod = method, Status = "locked" };
            Track(budget, world.Tenant, company);
            _ = db.Set<PrjBaselineBudget>().Add(budget);
            var baseline = manualEtc ? 400m : 500m;
            var line = new PrjBaselineWbsCostLine { BaselineBudgetId = budget.Id, WbsNodeId = materials, CostCategory = "Materials", BudgetedQty = 4m, BudgetedUnitCost = 100m, TotalBaselineCost = baseline, RevisedBudget = baseline };
            Track(line, world.Tenant, company);
            _ = db.Set<PrjBaselineWbsCostLine>().Add(line);
            var work = new PrjBaselineWbsCostLine { BaselineBudgetId = budget.Id, WbsNodeId = labor, CostCategory = "InternalLabor", BudgetedQty = 3m, BudgetedUnitCost = 100m, TotalBaselineCost = 300m, RevisedBudget = 300m, ManualEtcOverride = manualEtc ? 100m : null };
            Track(work, world.Tenant, company);
            _ = db.Set<PrjBaselineWbsCostLine>().Add(work);
            foreach (var (node, category, committed, accrued, actual) in new[] { (materials, "Materials", 100m, 50m, 150m), (labor, "InternalLabor", 0m, 0m, 100m) })
            {
                var commitment = new PrjCostCommitment { ProjectId = project, WbsNodeId = node, CostCategory = category, CommittedUninvoicedAmount = committed, ReceivedUninvoicedAccrualAmount = accrued, ActualInvoicedOrLaborAmount = actual };
                Track(commitment, world.Tenant, company);
                _ = db.Set<PrjCostCommitment>().Add(commitment);
            }

            _ = await db.SaveChangesAsync();
            return new Baseline(materials, line.Id, work.Id);
        });
    }

    private sealed record Baseline(Guid Materials, Guid MaterialsLine, Guid LaborLine);
}
