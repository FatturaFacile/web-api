// <copyright file="ProjectBillingTimeAndMaterialsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Time and materials billing of a project over HTTP: preview, invoice, markup, rate card and cap.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectBillingTimeAndMaterialsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = ProjectBillingTestSupport.Projects;

    /// <summary>The preview groups the hours by person and rate, recharges the costs with the markup and leaves out what is not billable.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preview_GroupsHoursAndMarksUpCosts()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTmPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await SeedAsync(world, client, "TP-1", new { billing_model = "time_and_materials", markup_percent = 10 });
        using var preview = await client.GetAtAsync($"{Projects}/{project}/billing/contract/time-and-materials?up_to_date=2026-03-31");
        using var all = await client.GetAtAsync($"{Projects}/{project}/billing/contract/time-and-materials?up_to_date=2026-12-31");
        using var invalid = await client.GetAtAsync($"{Projects}/{project}/billing/contract/time-and-materials?up_to_date=31-03-2026");
        using var today = await client.GetAtAsync($"{Projects}/{project}/billing/contract/time-and-materials");

        var data = await preview.PayloadAsync();
        Assert.Equal(6m, data.GetProperty("hours_total").GetDecimal());
        Assert.Equal(650m, data.GetProperty("labour_total").GetDecimal());
        Assert.Equal(200m, data.GetProperty("costs_total").GetDecimal());
        Assert.Equal(20m, data.GetProperty("markup_total").GetDecimal());
        Assert.Equal(870m, data.GetProperty("billable_total").GetDecimal());
        Assert.Equal(0m, data.GetProperty("capped_out").GetDecimal());
        var lines = data.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(3, lines.Count);
        Assert.Equal(("hours", 5m, 100m, "HR"), (lines[0].GetProperty("kind").GetString(), lines[0].GetProperty("quantity").GetDecimal(), lines[0].GetProperty("unit_price").GetDecimal(), lines[0].GetProperty("uom").GetString()));
        Assert.Equal(150m, lines[1].GetProperty("amount").GetDecimal());
        Assert.Equal(("cost", 220m), (lines[2].GetProperty("kind").GetString(), lines[2].GetProperty("amount").GetDecimal()));
        Assert.Equal(1070m, (await all.PayloadAsync()).GetProperty("billable_total").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
    }

    /// <summary>The rate card of the contract replaces the rate frozen on the hours.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preview_BillsAtTheRateCard()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTmRate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "TR-1");
        var card = await factory.AddRateCardAsync(world, 120m);
        _ = await client.ActivateContractAsync(project, new { billing_model = "time_and_materials", rate_card_id = card });
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-02", 3m, 100m);
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-03", 2m, 150m);

        using var preview = await client.GetAtAsync($"{Projects}/{project}/billing/contract/time-and-materials?up_to_date=2026-03-31");

        var data = await preview.PayloadAsync();
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal((5m, 120m, 600m), (line.GetProperty("quantity").GetDecimal(), line.GetProperty("unit_price").GetDecimal(), line.GetProperty("amount").GetDecimal()));
    }

    /// <summary>Invoicing creates the invoice linked to the project, marks the hours and costs and records the billing event.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Draft_InvoicesTheQueueAndMarksTheSources()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTmDraft");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await SeedAsync(world, client, "TD-1", new { billing_model = "time_and_materials", markup_percent = 10 });

        using var drafted = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", new { tax_rate = 22, up_to_date = "2026-03-31" });
        using var again = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", new { tax_rate = 22, up_to_date = "2026-03-31" });
        using var events = await client.GetAtAsync($"{Projects}/{project}/billing-events");
        using var summary = await client.GetAtAsync($"{Projects}/{project}/billing/unbilled-summary");
        using var financial = await client.GetAtAsync($"{Projects}/{project}/financial-summary");

        Assert.Equal(HttpStatusCode.Created, drafted.StatusCode);
        var invoice = await drafted.PayloadAsync();
        Assert.Equal(project.ToString(), invoice.GetProperty("project_id").GetString());
        Assert.Equal(world.Supplier.ToString(), invoice.GetProperty("contact_id").GetString());
        Assert.Equal(870m, invoice.GetProperty("total_net").GetDecimal());
        Assert.Equal(1061.4m, invoice.GetProperty("total_gross").GetDecimal());
        Assert.Equal(project, (await factory.InvoiceLinksAsync(Guid.Parse(invoice.Id()))).Project);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("prj_billing_nothing_to_bill", await again.CodeAsync());
        var billed = await factory.InGlobalScopeAsync(async db => (
            await db.Set<PrjTimeEntry>().IgnoreQueryFilters().Where(e => e.ProjectId == project && e.InvoiceId != null).CountAsync(),
            await db.Set<PrjTimeEntry>().IgnoreQueryFilters().Where(e => e.ProjectId == project && e.BillingStatus == PrjTimesheetVocabulary.Billed).CountAsync(),
            await db.Set<PrjCostEntry>().IgnoreQueryFilters().Where(e => e.ProjectId == project && e.InvoiceId != null).CountAsync()));
        // Three approved billable queued entries fall before the cut-off date, and one cost
        Assert.Equal((3, 3, 1), billed);
        var row = Assert.Single((await events.PayloadAsync()).EnumerateArray());
        Assert.Equal(("time_and_materials", 870m, invoice.Id()), (row.GetProperty("event_type").GetString(), row.GetProperty("billing_amount").GetDecimal(), row.GetProperty("invoice_id").GetString()));
        var after = await summary.PayloadAsync();
        Assert.Equal(870m, after.GetProperty("billed_to_date").GetDecimal());
        Assert.Equal(870m, (await financial.PayloadAsync()).GetProperty("total_invoiced_revenue").GetDecimal());
        Assert.Equal(200m, after.GetProperty("unbilled_time_and_materials").GetDecimal());
    }

    /// <summary>The cap of the contract cuts the draft, and a cap that is reached bills nothing more.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Draft_StopsAtTheCap()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTmCap");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await SeedAsync(world, client, "TK-1", new { billing_model = "time_and_materials", markup_percent = 10, cap_amount = 700 });
        using var preview = await client.GetAtAsync($"{Projects}/{project}/billing/contract/time-and-materials?up_to_date=2026-03-31");

        using var drafted = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", new { tax_rate = 0, up_to_date = "2026-03-31" });
        _ = await factory.AddCostAsync(world, project, "2026-03-20", 80m);
        using var capped = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", new { tax_rate = 0, up_to_date = "2026-03-31" });

        var data = await preview.PayloadAsync();
        Assert.Equal(700m, data.GetProperty("billable_total").GetDecimal());
        Assert.Equal(170m, data.GetProperty("capped_out").GetDecimal());
        var cut = data.GetProperty("lines")[2];
        Assert.Equal((1m, 50m), (cut.GetProperty("quantity").GetDecimal(), cut.GetProperty("unit_price").GetDecimal()));
        Assert.Contains("[", cut.GetProperty("description").GetString(), StringComparison.Ordinal);
        Assert.Equal(700m, (await drafted.PayloadAsync()).GetProperty("total_net").GetDecimal());
        Assert.Equal("prj_billing_cap_reached", await capped.CodeAsync());
    }

    /// <summary>A contract that is not active, whose model does not bill hours, or a closed project refuses to be billed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Draft_IsRefusedWhenTheContractCannotBill()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTmRefused");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "TF-1");
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-02", 1m, 100m);
        using var saved = await client.PutContractAsync(project, new { billing_model = "fixed_milestone" });
        var body = new { tax_rate = 22 };

        using var draftContract = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", body);
        using var active = await client.SetStatusAsync(project, "active");
        using var wrongModel = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", body);
        using var noTax = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", new { up_to_date = "2026-03-31" });
        using var badTax = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", new { tax_rate = "x" });
        using var memberClient = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var member = await memberClient.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", body);

        Assert.True(saved.IsSuccessStatusCode);
        Assert.Equal("prj_billing_contract_not_billable", await draftContract.CodeAsync());
        Assert.True(active.IsSuccessStatusCode);
        Assert.Equal("prj_billing_model_not_allowed", await wrongModel.CodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTax.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTax.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, member.StatusCode);
    }

    /// <summary>A project that was closed is not billed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Draft_ClosedProject_IsRefused()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjTmClosed");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "TC-1");
        _ = await client.ActivateContractAsync(project, new { billing_model = "time_and_materials" });
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-02", 1m, 100m);
        await factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<PrjProject>().IgnoreQueryFilters().SingleAsync(p => p.Id == project);
            row.Status = PrjVocabulary.Closed;
            _ = await db.SaveChangesAsync();
            return true;
        });

        using var refused = await client.PostAsJsonAsync($"{Projects}/{project}/billing/contract/time-and-materials", new { tax_rate = 22 });

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal("prj_project_closed", await refused.CodeAsync());
    }

    private async Task<Guid> SeedAsync(PurchasesWorld world, HttpClient client, string number, object contract)
    {
        var project = await client.CreateProjectAsync(world, number);
        _ = await client.ActivateContractAsync(project, contract);
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-02", 3m, 100m);
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-03", 2m, 100m);
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-04", 1m, 150m);
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-05", 4m, 100m, billable: false);
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-06", 4m, 100m, billingStatus: PrjTimesheetVocabulary.Unbilled);
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-04-15", 2m, 100m);
        _ = await factory.AddCostAsync(world, project, "2026-03-05", 200m);
        _ = await factory.AddCostAsync(world, project, "2026-03-06", 90m, billable: false);
        _ = await factory.AddCostAsync(world, project, "2026-03-07", 90m, approval: PrjCostVocabulary.Pending);
        _ = await factory.AddCostAsync(world, project, "2026-03-08", 90m, source: PrjCostVocabulary.TimesheetSource);
        return project;
    }
}
