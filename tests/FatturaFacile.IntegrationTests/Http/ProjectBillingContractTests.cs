// <copyright file="ProjectBillingContractTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The billing contract of a project over HTTP: setup, versions, life cycle, summary and billing events.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectBillingContractTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = ProjectBillingTestSupport.Projects;

    /// <summary>A project has no contract until one is saved; the first save creates a draft that takes the values of the project.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Contract_IsCreatedAsADraftFromTheProject()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillContract");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "BC-1", 5000m);

        using var empty = await client.GetAtAsync($"{Projects}/{project}/billing-contract");
        using var created = await client.PutContractAsync(project, new { billing_model = "sal_progress", markup_percent = 12.5, cig = "ABCDE12345", cup = "ABCDEFGHIJ12345", contract_reference = "C-1", contract_date = "2026-02-01" });
        using var shown = await client.GetAtAsync($"{Projects}/{project}/billing-contract");
        using var delete = await client.DeleteAtAsync($"{Projects}/{project}");

        Assert.Equal(JsonValueKind.Null, (await empty.PayloadAsync()).ValueKind);
        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var contract = await created.PayloadAsync();
        Assert.Equal(("sal_progress", "IT", "EUR", "draft", 1), (contract.GetProperty("billing_model").GetString(), contract.GetProperty("fiscal_jurisdiction").GetString(), contract.GetProperty("currency_code").GetString(), contract.GetProperty("billing_status").GetString(), contract.GetProperty("version").GetInt32()));
        Assert.Equal(5000m, contract.GetProperty("contract_total_value").GetDecimal());
        Assert.Equal(12.5m, contract.GetProperty("markup_percent").GetDecimal());
        Assert.Equal(world.Supplier.ToString(), contract.GetProperty("customer_id").GetString());
        Assert.Equal("2026-02-01", contract.GetProperty("contract_date").GetString());
        Assert.Equal(contract.Id(), (await shown.PayloadAsync()).Id());
        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
        Assert.Equal("prj_project_has_billing", await delete.CodeAsync());
    }

    /// <summary>An update needs the version read, keeps the fields that are not sent and clears the ones sent as null.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Contract_UpdateNeedsTheCurrentVersion()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillVersion");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "BV-1");
        using var first = await client.PutContractAsync(project, new { billing_model = "time_and_materials", currency_code = "chf", cap_amount = 900, cig = "ABCDE12345" });

        using var missing = await client.PutContractAsync(project, new { billing_model = "time_and_materials" });
        using var stale = await client.PutContractAsync(project, new { billing_model = "time_and_materials", expected_version = 7 });
        using var updated = await client.PutContractAsync(project, new { billing_model = "hybrid", expected_version = 1, cig = (string?)null, markup_percent = 5 });

        var created = await first.PayloadAsync();
        Assert.Equal(("CHF", "CH"), (created.GetProperty("currency_code").GetString(), created.GetProperty("fiscal_jurisdiction").GetString()));
        Assert.Equal(HttpStatusCode.Conflict, missing.StatusCode);
        Assert.Equal("prj_billing_version_conflict", await missing.CodeAsync());
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        var contract = await updated.PayloadAsync();
        Assert.Equal(2, contract.GetProperty("version").GetInt32());
        Assert.Equal("hybrid", contract.GetProperty("billing_model").GetString());
        Assert.Equal(900m, contract.GetProperty("cap_amount").GetDecimal());
        Assert.Equal("CHF", contract.GetProperty("currency_code").GetString());
        Assert.Equal(JsonValueKind.Null, contract.GetProperty("cig").ValueKind);
        Assert.Equal(5m, contract.GetProperty("markup_percent").GetDecimal());
    }

    /// <summary>The terms are checked against the billing model and the references.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Contract_RefusesInconsistentTerms()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillTerms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "BT-1", 0m);

        using var noModel = await client.PutContractAsync(project, new { currency_code = "EUR" });
        using var badModel = await client.PutContractAsync(project, new { billing_model = "lump" });
        using var noValue = await client.PutContractAsync(project, new { billing_model = "sal_progress" });
        using var noAllowance = await client.PutContractAsync(project, new { billing_model = "prepaid_retainer" });
        using var noWarrantyDate = await client.PutContractAsync(project, new { billing_model = "time_and_materials", retention_release_rule = "on_warranty_expiry" });
        using var badRateCard = await client.PutContractAsync(project, new { billing_model = "time_and_materials", rate_card_id = Guid.NewGuid() });
        using var badCodes = await client.PutContractAsync(project, new { billing_model = "time_and_materials", cig = "SHORT", advance_payment_percent = 101 });
        using var retainer = await client.PutContractAsync(project, new { billing_model = "prepaid_retainer", prepaid_hours_allowance = 40 });
        using var typed = await client.PutContractAsync(project, new { billing_model = "time_and_materials", markup_percent = "abc", contract_date = "01/02/2026" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noModel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badModel.StatusCode);
        Assert.Equal("prj_billing_contract_value_required", await noValue.CodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noValue.StatusCode);
        Assert.Equal("prj_billing_retainer_allowance_required", await noAllowance.CodeAsync());
        Assert.Equal("prj_billing_warranty_date_required", await noWarrantyDate.CodeAsync());
        Assert.Equal("prj_billing_rate_card_invalid", await badRateCard.CodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCodes.StatusCode);
        Assert.Equal(HttpStatusCode.OK, retainer.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    /// <summary>The rate card of the tenant can be named.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Contract_AcceptsARateCardOfTheTenant()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillRate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "BR-1");
        var card = await factory.AddRateCardAsync(world, 120m);

        using var saved = await client.PutContractAsync(project, new { billing_model = "time_and_materials", rate_card_id = card, retention_release_rule = "on_warranty_expiry", retention_release_date = "2027-06-30" });

        var contract = await saved.PayloadAsync();
        Assert.Equal(card.ToString(), contract.GetProperty("rate_card_id").GetString());
        Assert.Equal("2027-06-30", contract.GetProperty("retention_release_date").GetString());
    }

    /// <summary>The status follows the life cycle; a closed contract is final and frozen.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Status_FollowsTheLifeCycle()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillStatus");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "BS-1");
        using var noContract = await client.SetStatusAsync(project, "active");
        using var saved = await client.PutContractAsync(project, new { billing_model = "time_and_materials" });

        using var toDraft = await client.SetStatusAsync(project, "draft");
        using var unknown = await client.SetStatusAsync(project, "gone");
        using var stale = await client.PostAsJsonAsync($"{Projects}/{project}/billing-contract/status", new { billing_status = "active", expected_version = 9 });
        using var active = await client.SetStatusAsync(project, "active");
        using var hold = await client.SetStatusAsync(project, "on_hold");
        using var back = await client.SetStatusAsync(project, "active");
        using var done = await client.SetStatusAsync(project, "completed");
        using var reopened = await client.SetStatusAsync(project, "active");
        using var closed = await client.SetStatusAsync(project, "closed");
        using var again = await client.SetStatusAsync(project, "active");
        using var frozen = await client.PutContractAsync(project, new { billing_model = "time_and_materials", expected_version = 7 });

        Assert.Equal(HttpStatusCode.NotFound, noContract.StatusCode);
        Assert.Equal("prj_billing_contract_not_found", await noContract.CodeAsync());
        Assert.Equal("prj_billing_invalid_status_transition", await toDraft.CodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal("prj_billing_version_conflict", await stale.CodeAsync());
        Assert.Equal(("active", 2), ((await active.PayloadAsync()).GetProperty("billing_status").GetString(), (await active.PayloadAsync()).GetProperty("version").GetInt32()));
        Assert.Equal("on_hold", (await hold.PayloadAsync()).GetProperty("billing_status").GetString());
        Assert.Equal("active", (await back.PayloadAsync()).GetProperty("billing_status").GetString());
        Assert.Equal("completed", (await done.PayloadAsync()).GetProperty("billing_status").GetString());
        Assert.Equal("active", (await reopened.PayloadAsync()).GetProperty("billing_status").GetString());
        Assert.Equal("closed", (await closed.PayloadAsync()).GetProperty("billing_status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("prj_billing_contract_closed", await frozen.CodeAsync());
        Assert.True(saved.IsSuccessStatusCode);
    }

    /// <summary>A contract billed by progress cannot be activated without a value.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Status_ProgressContractNeedsAValueToActivate()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillValue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "BA-1", 100m);
        using var saved = await client.PutContractAsync(project, new { billing_model = "sal_progress", contract_total_value = 100 });
        var contract = await saved.PayloadAsync();
        await factory.ZeroContractValueAsync(Guid.Parse(contract.Id()));

        using var refused = await client.SetStatusAsync(project, "active");

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal("prj_billing_contract_value_required", await refused.CodeAsync());
    }

    /// <summary>Only a manager of the project can change the contract; everybody can read it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Contract_IsManagedByTheManagersOnly()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillRights");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await owner.CreateProjectAsync(world, "BG-1");
        using var saved = await owner.PutContractAsync(project, new { billing_model = "time_and_materials" });
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var read = await member.GetAtAsync($"{Projects}/{project}/billing-contract");
        using var write = await member.PutContractAsync(project, new { billing_model = "hybrid", expected_version = 1 });
        using var status = await member.SetStatusAsync(project, "active");

        Assert.True(saved.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, status.StatusCode);
    }

    /// <summary>The unknown projects answer 404 on every read.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UnknownProject_Answers404()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillUnknown");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var missing = Guid.NewGuid();

        foreach (var path in new[] { "billing-contract", "billing/unbilled-summary", "billing/contract/time-and-materials", "sal-certificates", "retention", "billing-events" })
        {
            using var response = await client.GetAtAsync($"{Projects}/{missing}/{path}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        using var put = await client.PutContractAsync(missing, new { billing_model = "hybrid" });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    /// <summary>The summary of a project without a contract shows the values of the project; with one it shows the retention.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UnbilledSummary_ShowsWhatIsLeftToBill()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillSummary");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "BM-1", 2500m);
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-02", 2m, 100m);
        _ = await factory.AddCostAsync(world, project, "2026-03-03", 50m);
        _ = await factory.AddCostAsync(world, project, "2026-03-03", 70m, approval: "pending");
        await client.CreateAsync($"{Projects}/{project}/milestones", new { name = "Design", milestone_date = "2026-04-01", billing_amount = 300 });
        using var plain = await client.GetAtAsync($"{Projects}/{project}/billing/unbilled-summary");
        _ = await client.ActivateContractAsync(project, new { billing_model = "hybrid", retention_guarantee_percent = 5 });
        using var withContract = await client.GetAtAsync($"{Projects}/{project}/billing/unbilled-summary");

        var summary = await plain.PayloadAsync();
        Assert.Equal(project.ToString(), summary.GetProperty("project_id").GetString());
        Assert.Equal(JsonValueKind.Null, summary.GetProperty("billing_model").ValueKind);
        Assert.Equal(JsonValueKind.Null, summary.GetProperty("retention").ValueKind);
        Assert.Equal(JsonValueKind.Null, summary.GetProperty("latest_wip_run").ValueKind);
        Assert.Equal(2500m, summary.GetProperty("contract_value").GetDecimal());
        Assert.Equal(250m, summary.GetProperty("unbilled_time_and_materials").GetDecimal());
        Assert.Equal(0m, summary.GetProperty("billed_to_date").GetDecimal());
        Assert.Equal(0, summary.GetProperty("unbilled_milestones").GetInt32());
        var detailed = await withContract.PayloadAsync();
        Assert.Equal("hybrid", detailed.GetProperty("billing_model").GetString());
        Assert.Equal("manual", detailed.GetProperty("retention").GetProperty("release_rule").GetString());
        Assert.Equal(0m, detailed.GetProperty("retention").GetProperty("balance").GetDecimal());
    }

    /// <summary>The retention of a project without a contract is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Retention_WithoutContract_Answers404()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillNoContract");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "BN-1");

        using var balance = await client.GetAtAsync($"{Projects}/{project}/retention");
        using var preview = await client.GetAtAsync($"{Projects}/{project}/billing/contract/time-and-materials");
        using var draft = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", new { tax_rate = 22 });
        using var release = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { });
        using var certificates = await client.GetAtAsync($"{Projects}/{project}/sal-certificates");

        Assert.Equal(HttpStatusCode.NotFound, balance.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, preview.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, draft.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, release.StatusCode);
        Assert.Equal(0, (await certificates.PayloadAsync()).GetArrayLength());
    }

    /// <summary>The billing events are listed in pages, latest first.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BillingEvents_AreListedInPages()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBillEvents");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "BE-1");
        _ = await client.ActivateContractAsync(project, new { billing_model = "time_and_materials" });
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-02", 1m, 100m);
        using var drafted = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", new { tax_rate = 22 });

        using var page = await client.GetAtAsync($"{Projects}/{project}/billing-events");
        using var values = await client.GetAtAsync($"{Projects}/{project}/billing-events?per_page=all");

        Assert.Equal(HttpStatusCode.Created, drafted.StatusCode);
        var body = await page.ReadJsonAsync();
        var rows = body.GetProperty("data").EnumerateArray().ToList();
        var row = Assert.Single(rows);
        Assert.Equal(("time_and_materials", "invoiced", 100m), (row.GetProperty("event_type").GetString(), row.GetProperty("status").GetString(), row.GetProperty("billing_amount").GetDecimal()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }
}
