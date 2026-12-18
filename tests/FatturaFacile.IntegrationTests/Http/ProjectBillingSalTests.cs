// <copyright file="ProjectBillingSalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>SAL progress certificates and guarantee retention of a project over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectBillingSalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = ProjectBillingTestSupport.Projects;

    /// <summary>A certificate recoups the advance in proportion, withholds the retention and is invoiced when approved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificate_IsDraftedSubmittedAndInvoiced()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjSalFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await SalProjectAsync(world, client, "SF-1");

        using var created = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(30));
        using var open = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(40));
        var sal = await created.PayloadAsync();
        var salId = sal.Id();
        using var approveDraft = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{salId}/approve-and-invoice", new { tax_rate = 22, approved_by = "Mr Rossi" });
        using var again = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{salId}/approve-and-invoice", new { tax_rate = 22 });
        using var submitInvoiced = await client.PostAtAsync($"{Projects}/{project}/sal-certificates/{salId}/submit");
        using var cancelInvoiced = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{salId}/cancel", new { reason = "late" });
        using var balance = await client.GetAtAsync($"{Projects}/{project}/retention");
        using var list = await client.GetAtAsync($"{Projects}/{project}/sal-certificates");
        using var events = await client.GetAtAsync($"{Projects}/{project}/billing-events");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal((1, "draft", 30_000m, 3000m, 1500m, 27_000m, 25_500m, false), (
            sal.GetProperty("sal_number").GetInt32(),
            sal.GetProperty("status").GetString(),
            sal.GetProperty("current_period_gross_sal").GetDecimal(),
            sal.GetProperty("advance_deduction_amount").GetDecimal(),
            sal.GetProperty("guarantee_retention_withheld").GetDecimal(),
            sal.GetProperty("invoice_amount").GetDecimal(),
            sal.GetProperty("net_billable_amount").GetDecimal(),
            sal.GetProperty("is_final").GetBoolean()));
        Assert.Equal("prj_billing_sal_open_exists", await open.CodeAsync());
        var invoiced = await approveDraft.PayloadAsync();
        Assert.Equal(("invoiced", "Mr Rossi"), (invoiced.GetProperty("status").GetString(), invoiced.GetProperty("customer_approved_by").GetString()));
        var invoice = Guid.Parse(invoiced.GetProperty("sales_invoice_id").GetString()!);
        Assert.Equal(project, (await factory.InvoiceLinksAsync(invoice)).Project);
        Assert.Equal("prj_billing_sal_invalid_transition", await again.CodeAsync());
        Assert.Equal(HttpStatusCode.Conflict, submitInvoiced.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, cancelInvoiced.StatusCode);
        var retention = await balance.PayloadAsync();
        Assert.Equal((1500m, 0m, 1500m, "manual"), (retention.GetProperty("withheld").GetDecimal(), retention.GetProperty("released").GetDecimal(), retention.GetProperty("balance").GetDecimal(), retention.GetProperty("release_rule").GetString()));
        Assert.Single((await list.PayloadAsync()).EnumerateArray());
        var row = Assert.Single((await events.PayloadAsync()).EnumerateArray());
        Assert.Equal(("sal", 27_000m, sal.Id()), (row.GetProperty("event_type").GetString(), row.GetProperty("billing_amount").GetDecimal(), row.GetProperty("source_reference_id").GetString()));
    }

    /// <summary>A certificate is sent for approval once; a cancelled one gives back its advance recoupment; the final one completes the contract.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificates_ChainUpToTheFinalOne()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjSalChain");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await SalProjectAsync(world, client, "SC-1");
        var first = await (await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(30))).PayloadAsync();
        using var firstInvoiced = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{first.Id()}/approve-and-invoice", new { tax_rate = 22 });

        using var second = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(60));
        var secondId = (await second.PayloadAsync()).Id();
        using var submitted = await client.PostAtAsync($"{Projects}/{project}/sal-certificates/{secondId}/submit");
        using var submittedAgain = await client.PostAtAsync($"{Projects}/{project}/sal-certificates/{secondId}/submit");
        using var recouped = await client.GetAtAsync($"{Projects}/{project}/billing-contract");
        using var cancelled = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{secondId}/cancel", new { reason = "customer asked for changes" });
        using var released = await client.GetAtAsync($"{Projects}/{project}/billing-contract");
        using var notAdvancing = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(20));
        using var final = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(100));
        var finalSal = await final.PayloadAsync();
        using var invoicedFinal = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{finalSal.Id()}/approve-and-invoice", new { tax_rate = 22 });
        using var completed = await client.GetAtAsync($"{Projects}/{project}/billing-contract");
        using var afterCompletion = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(100));
        using var reopened = await client.SetStatusAsync(project, "active");
        using var overFinal = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(100));
        using var balance = await client.GetAtAsync($"{Projects}/{project}/retention");
        using var list = await client.GetAtAsync($"{Projects}/{project}/sal-certificates");

        Assert.True(firstInvoiced.IsSuccessStatusCode);
        Assert.Equal("pending_approval", (await submitted.PayloadAsync()).GetProperty("status").GetString());
        Assert.Equal("prj_billing_sal_invalid_transition", await submittedAgain.CodeAsync());
        Assert.Equal(6000m, (await recouped.PayloadAsync()).GetProperty("advance_recouped_amount").GetDecimal());
        var cancelledSal = await cancelled.PayloadAsync();
        Assert.Equal(("cancelled", "customer asked for changes"), (cancelledSal.GetProperty("status").GetString(), cancelledSal.GetProperty("notes").GetString()));
        Assert.Equal(3000m, (await released.PayloadAsync()).GetProperty("advance_recouped_amount").GetDecimal());
        Assert.Equal("prj_billing_completion_not_advancing", await notAdvancing.CodeAsync());
        Assert.Equal(HttpStatusCode.Created, final.StatusCode);
        Assert.Equal((true, 70_000m, 7000m, 63_000m, 3500m), (
            finalSal.GetProperty("is_final").GetBoolean(),
            finalSal.GetProperty("current_period_gross_sal").GetDecimal(),
            finalSal.GetProperty("advance_deduction_amount").GetDecimal(),
            finalSal.GetProperty("invoice_amount").GetDecimal(),
            finalSal.GetProperty("guarantee_retention_withheld").GetDecimal()));
        Assert.Equal(HttpStatusCode.OK, invoicedFinal.StatusCode);
        var contract = await completed.PayloadAsync();
        Assert.Equal(("completed", 10_000m), (contract.GetProperty("billing_status").GetString(), contract.GetProperty("advance_recouped_amount").GetDecimal()));
        Assert.Equal("prj_billing_contract_not_billable", await afterCompletion.CodeAsync());
        Assert.True(reopened.IsSuccessStatusCode);
        Assert.Equal("prj_billing_sal_already_final", await overFinal.CodeAsync());
        Assert.Equal(5000m, (await balance.PayloadAsync()).GetProperty("balance").GetDecimal());
        Assert.Equal(3, (await list.PayloadAsync()).GetArrayLength());
    }

    /// <summary>The certificates refuse a contract that does not bill by progress or is not active, and the bad figures.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificate_IsRefusedWhenTheContractCannotBillByProgress()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjSalRefused");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "SR-1");
        _ = await client.PutContractAsync(project, new { billing_model = "time_and_materials" });

        using var draftContract = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(10));
        using var active = await client.SetStatusAsync(project, "active");
        using var wrongModel = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(10));
        using var invalid = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", new { period_start_date = "2026-02-01", period_end_date = "2026-01-01", cumulative_completion_percent = 0 });
        using var unknown = await client.PostAtAsync($"{Projects}/{project}/sal-certificates/{Guid.NewGuid()}/submit");
        using var unknownApprove = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{Guid.NewGuid()}/approve-and-invoice", new { tax_rate = 22 });
        using var unknownCancel = await client.PostAtAsync($"{Projects}/{project}/sal-certificates/{Guid.NewGuid()}/cancel");
        using var noTax = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{Guid.NewGuid()}/approve-and-invoice", new { });

        Assert.Equal("prj_billing_contract_not_billable", await draftContract.CodeAsync());
        Assert.True(active.IsSuccessStatusCode);
        Assert.Equal("prj_billing_model_not_allowed", await wrongModel.CodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownApprove.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownCancel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTax.StatusCode);
    }

    /// <summary>A Swiss contract is invoiced with the Swiss wording and a public Italian contract carries the statutory retention.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificate_FollowsTheJurisdictionOfTheContract()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjSalJurisdiction");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var swiss = await client.CreateProjectAsync(world, "SJ-1", 50_000m);
        _ = await client.ActivateContractAsync(swiss, new { billing_model = "sal_progress", currency_code = "CHF", retention_guarantee_percent = 10, contract_reference = "CH-77" });
        var italian = await client.CreateProjectAsync(world, "SJ-2", 50_000m);
        _ = await client.ActivateContractAsync(italian, new { billing_model = "sal_progress", cig = "ABCDE12345", cup = "ABCDEFGHIJ12345", contract_reference = "IT-1", contract_date = "2026-01-15" });

        var swissSal = await (await client.PostAsJsonAsync($"{Projects}/{swiss}/sal-certificates", Sal(50))).PayloadAsync();
        var italianSal = await (await client.PostAsJsonAsync($"{Projects}/{italian}/sal-certificates", Sal(50))).PayloadAsync();
        using var swissInvoiced = await client.PostAsJsonAsync($"{Projects}/{swiss}/sal-certificates/{swissSal.Id()}/approve-and-invoice", new { tax_rate = 8.1 });
        using var italianInvoiced = await client.PostAsJsonAsync($"{Projects}/{italian}/sal-certificates/{italianSal.Id()}/approve-and-invoice", new { tax_rate = 22 });

        Assert.Equal(2500m, swissSal.GetProperty("guarantee_retention_withheld").GetDecimal());
        Assert.Equal(125m, italianSal.GetProperty("guarantee_retention_withheld").GetDecimal());
        Assert.True(swissInvoiced.IsSuccessStatusCode);
        Assert.True(italianInvoiced.IsSuccessStatusCode);
        using var italianBalance = await client.GetAtAsync($"{Projects}/{italian}/retention");
        Assert.Equal(125m, (await italianBalance.PayloadAsync()).GetProperty("balance").GetDecimal());
    }

    /// <summary>The retention is released in part or in full, within what is held.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Retention_IsReleasedWithinWhatIsHeld()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjRetManual");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await SalProjectAsync(world, client, "RM-1");
        var sal = await (await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(30))).PayloadAsync();
        using var invoiced = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{sal.Id()}/approve-and-invoice", new { tax_rate = 22 });

        using var partial = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 500, release_date = "2026-06-01", reason = "first tranche" });
        using var tooMuch = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 1500 });
        using var negative = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = -1 });
        using var rest = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { });
        using var nothing = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { });
        using var empty = await client.PostAtAsync($"{Projects}/{project}/retention/release");
        using var balance = await client.GetAtAsync($"{Projects}/{project}/retention");
        using var events = await client.GetAtAsync($"{Projects}/{project}/billing-events");

        Assert.True(invoiced.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.Created, partial.StatusCode);
        var entry = await partial.PayloadAsync();
        Assert.Equal(("released", 500m, "2026-06-01", "first tranche"), (entry.GetProperty("entry_type").GetString(), entry.GetProperty("amount").GetDecimal(), entry.GetProperty("entry_date").GetString(), entry.GetProperty("reason").GetString()));
        Assert.Equal("prj_billing_retention_amount_invalid", await tooMuch.CodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.Equal(1000m, (await rest.PayloadAsync()).GetProperty("amount").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var held = await balance.PayloadAsync();
        Assert.Equal((1500m, 1500m, 0m), (held.GetProperty("withheld").GetDecimal(), held.GetProperty("released").GetDecimal(), held.GetProperty("balance").GetDecimal()));
        var settled = (await events.PayloadAsync()).EnumerateArray().Count(e => string.Equals(e.GetProperty("status").GetString(), "settled", StringComparison.Ordinal));
        Assert.Equal(2, settled);
    }

    /// <summary>The release rules of the contract must be met.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Retention_FollowsTheReleaseRule()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjRetRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "RR-1", 100_000m);
        _ = await client.PutContractAsync(project, new { billing_model = "sal_progress", advance_payment_percent = 0, retention_guarantee_percent = 10, retention_release_rule = "on_acceptance" });
        _ = await client.SetStatusAsync(project, "active");
        var sal = await (await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates", Sal(50))).PayloadAsync();
        _ = await client.PostAsJsonAsync($"{Projects}/{project}/sal-certificates/{sal.Id()}/approve-and-invoice", new { tax_rate = 22 });

        using var noAcceptance = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 100, acceptance_confirmed = false });
        using var accepted = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 100, acceptance_confirmed = true });
        using var warranty = await client.PutContractAsync(project, new { billing_model = "sal_progress", retention_release_rule = "on_warranty_expiry", retention_release_date = "2027-01-31", expected_version = 2 });
        using var early = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 100, release_date = "2026-12-31" });
        using var expired = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 100, release_date = "2027-02-01" });
        var milestone = await client.CreateAsync($"{Projects}/{project}/milestones", new { name = "Acceptance test", milestone_date = "2026-09-01" });
        using var onMilestone = await client.PutContractAsync(project, new { billing_model = "sal_progress", retention_release_rule = "on_milestone", expected_version = 3 });
        using var noMilestone = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 100 });
        using var otherMilestone = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 100, milestone_id = Guid.NewGuid() });
        using var open = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 100, milestone_id = milestone.Id() });
        using var completed = await client.PostAtAsync($"{Projects}/milestones/{milestone.Id()}/complete");
        using var released = await client.PostAsJsonAsync($"{Projects}/{project}/retention/release", new { amount = 100, milestone_id = milestone.Id() });

        Assert.Equal("prj_billing_retention_acceptance_required", await noAcceptance.CodeAsync());
        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
        Assert.True(warranty.IsSuccessStatusCode);
        Assert.Equal("prj_billing_retention_warranty_not_expired", await early.CodeAsync());
        Assert.Equal(HttpStatusCode.Created, expired.StatusCode);
        Assert.True(onMilestone.IsSuccessStatusCode);
        Assert.Equal("prj_billing_retention_milestone_not_completed", await noMilestone.CodeAsync());
        Assert.Equal("prj_billing_release_milestone_invalid", await otherMilestone.CodeAsync());
        Assert.Equal("prj_billing_retention_milestone_not_completed", await open.CodeAsync());
        Assert.True(completed.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.Created, released.StatusCode);
    }

    /// <summary>A completed milestone of a fixed price contract is invoiced once and its retention is withheld.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Milestone_IsInvoicedOnceWithItsRetention()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjMilestone");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "ML-1", 2000m);
        var amount = await client.CreateAsync($"{Projects}/{project}/milestones", new { name = "Design", milestone_date = "2026-04-01", billing_amount = 400 });
        var percent = await client.CreateAsync($"{Projects}/{project}/milestones", new { name = "Build", milestone_date = "2026-05-01", billing_percentage = 25 });
        var empty = await client.CreateAsync($"{Projects}/{project}/milestones", new { name = "Party", milestone_date = "2026-06-01" });
        _ = await client.PutContractAsync(project, new { billing_model = "fixed_milestone", retention_guarantee_percent = 10 });
        var path = $"{Projects}/{project}/billing/contract/milestones";

        using var draftContract = await client.PostAsJsonAsync($"{path}/{amount.Id()}", new { tax_rate = 22 });
        _ = await client.SetStatusAsync(project, "active");
        using var notCompleted = await client.PostAsJsonAsync($"{path}/{amount.Id()}", new { tax_rate = 22 });
        foreach (var id in new[] { amount.Id(), percent.Id(), empty.Id() })
        {
            using var done = await client.PostAtAsync($"{Projects}/milestones/{id}/complete");
            Assert.True(done.IsSuccessStatusCode);
        }

        using var billed = await client.PostAsJsonAsync($"{path}/{amount.Id()}", new { tax_rate = 22 });
        using var twice = await client.PostAsJsonAsync($"{path}/{amount.Id()}", new { tax_rate = 22 });
        using var byPercent = await client.PostAsJsonAsync($"{path}/{percent.Id()}", new { tax_rate = 22 });
        using var noAmount = await client.PostAsJsonAsync($"{path}/{empty.Id()}", new { tax_rate = 22 });
        using var unknown = await client.PostAsJsonAsync($"{path}/{Guid.NewGuid()}", new { tax_rate = 22 });
        using var noTax = await client.PostAsJsonAsync($"{path}/{amount.Id()}", new { });
        using var balance = await client.GetAtAsync($"{Projects}/{project}/retention");
        using var summary = await client.GetAtAsync($"{Projects}/{project}/billing/unbilled-summary");
        using var edit = await client.PutAsJsonAsync($"{Projects}/milestones/{amount.Id()}", new { name = "Changed" });

        Assert.Equal("prj_billing_contract_not_billable", await draftContract.CodeAsync());
        Assert.Equal("prj_billing_milestone_not_completed", await notCompleted.CodeAsync());
        Assert.Equal(HttpStatusCode.Created, billed.StatusCode);
        var invoice = await billed.PayloadAsync();
        Assert.Equal(400m, invoice.GetProperty("total_net").GetDecimal());
        var (linkedProject, linkedMilestone) = await factory.InvoiceLinksAsync(Guid.Parse(invoice.Id()));
        Assert.Equal((project, Guid.Parse(amount.Id())), (linkedProject, linkedMilestone));
        Assert.Equal("prj_billing_milestone_already_billed", await twice.CodeAsync());
        Assert.Equal(500m, (await byPercent.PayloadAsync()).GetProperty("total_net").GetDecimal());
        Assert.Equal("prj_billing_milestone_no_amount", await noAmount.CodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTax.StatusCode);
        Assert.Equal(90m, (await balance.PayloadAsync()).GetProperty("balance").GetDecimal());
        Assert.Equal(0, (await summary.PayloadAsync()).GetProperty("unbilled_milestones").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, edit.StatusCode);
    }

    /// <summary>A contract that bills only hours refuses milestones.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Milestone_IsRefusedByAHoursContract()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjMilestoneModel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "MM-1");
        var milestone = await client.CreateAsync($"{Projects}/{project}/milestones", new { name = "Design", milestone_date = "2026-04-01", billing_amount = 400 });
        _ = await client.ActivateContractAsync(project, new { billing_model = "time_and_materials" });

        using var refused = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/milestones/{milestone.Id()}", new { tax_rate = 22 });

        Assert.Equal("prj_billing_model_not_allowed", await refused.CodeAsync());
    }

    private static object Sal(decimal cumulative) => new { period_start_date = "2026-01-01", period_end_date = "2026-01-31", cumulative_completion_percent = cumulative, notes = "Progress" };

    private static async Task<Guid> SalProjectAsync(PurchasesWorld world, HttpClient client, string number)
    {
        var project = await client.CreateProjectAsync(world, number, 100_000m);
        _ = await client.ActivateContractAsync(project, new { billing_model = "sal_progress", contract_total_value = 100_000, advance_payment_percent = 10, retention_guarantee_percent = 5 });
        return project;
    }
}
