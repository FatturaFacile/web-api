// <copyright file="ChildcareBillingAndDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Messages, documents, monthly billing and subsidies of childcare.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ChildcareBillingAndDocumentsTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Root = "/api/v1/childcare";

    /// <summary>Messages are stored encrypted, listed in order and family messages become read.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Messages_ExchangeAndReadState()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareMessageA");
        var other = await factory.SeedInvoicingWorldAsync("CareMessageB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var childId = await AddChildAsync(client, world.Tenant, "Mia");

        using var sent = await client.PostJsonAsync($"{Root}/children/{childId}/messages", new { body = "Bring boots" });
        using var empty = await client.PostJsonAsync($"{Root}/children/{childId}/messages", new { body = string.Empty });
        using var missing = await client.PostJsonAsync($"{Root}/children/{Guid.NewGuid()}/messages", new { body = "x" });
        using var foreign = await stranger.GetAtAsync($"{Root}/children/{childId}/messages");
        var message = (await sent.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal("to_family", message.GetProperty("direction").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);

        var stored = await factory.InGlobalScopeAsync(ctx => ctx.ChildcareMessages.IgnoreQueryFilters().SingleAsync(m => m.ChildId == Guid.Parse(childId)));
        Assert.DoesNotContain("boots", stored.BodyProtected, StringComparison.Ordinal);

        using var list = await client.GetAtAsync($"{Root}/children/{childId}/messages");
        var data = (await list.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("Bring boots", data[0].GetProperty("body").GetString());
    }

    /// <summary>Forms are outstanding until returned; files are stored encrypted and downloaded by the management only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Documents_RequirementsUploadOutstandingAndDownload()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareDocsA");
        var other = await factory.SeedInvoicingWorldAsync("CareDocsB");
        var (_, educatorEmail) = await factory.AddMemberAsync(world.Tenant, "CareDocsEducator", "educator");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var educator = await factory.CreateBearerClientAsync(educatorEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var childId = await AddChildAsync(client, world.Tenant, "Leo");

        using var requirement = await client.PostJsonAsync($"{Root}/document-requirements", new { name = "Enrolment form" });
        var requirementId = (await requirement.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var requirements = await client.GetAtAsync($"{Root}/document-requirements");
        using var forbidden = await educator.GetAtAsync($"{Root}/document-requirements");
        Assert.Equal(1, (await requirements.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);

        using var before = await client.GetAtAsync($"{Root}/documents/outstanding");
        Assert.Equal(1, (await before.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("total_missing").GetInt32());

        using var requested = await AddDocumentAsync(client, childId, "Photo consent", requirement: null, content: null);
        using var unknownForm = await AddDocumentAsync(client, childId, "X", Guid.NewGuid().ToString(), content: null);
        using var wrongType = await AddDocumentAsync(client, childId, "X", requirement: null, "<html>");
        using var unknownChild = await AddDocumentAsync(client, Guid.NewGuid().ToString(), "X", requirement: null, content: null);
        using var uploaded = await AddDocumentAsync(client, childId, "Signed form", requirementId, "%PDF-1.4 medical");
        var empty = (await requested.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        var file = (await uploaded.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal("requested", empty.GetProperty("status").GetString());
        Assert.Equal("returned", file.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownForm.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownChild.StatusCode);

        using var list = await client.GetAtAsync($"{Root}/children/{childId}/documents");
        Assert.Equal(2, (await list.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());
        using var after = await client.GetAtAsync($"{Root}/documents/outstanding");
        Assert.Equal(0, (await after.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("total_missing").GetInt32());

        using var download = await client.GetAtAsync($"{Root}/documents/{file.Id()}/download");
        using var noFile = await client.GetAtAsync($"{Root}/documents/{empty.Id()}/download");
        using var foreign = await stranger.GetAtAsync($"{Root}/documents/{file.Id()}/download");
        using var educatorDownload = await educator.GetAtAsync($"{Root}/documents/{file.Id()}/download");
        Assert.Equal("%PDF-1.4 medical", await download.Content.ReadAsStringAsync());
        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, educatorDownload.StatusCode);
    }

    /// <summary>A run bills once, net of a verified subsidy, and lists the children it cannot bill.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Billing_RunBillsSubsidyAndExport()
    {
        var world = await factory.SeedInvoicingWorldAsync("CareBill");
        var (_, accountantEmail) = await factory.AddMemberAsync(world.Tenant, "CareBillAccountant", TenantRoles.Accountant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(accountantEmail);
        var billed = await AddChildAsync(client, world.Tenant, "Mia", canton: "TI");
        var unplanned = await AddChildAsync(client, world.Tenant, "Ada");

        using var plan = await client.PostJsonAsync($"{Root}/fee-plans", new { name = "Flat", basis = "monthly_flat", amount = 800, meal_amount = 8, tax_rate = 22, currency = "EUR" });
        var planId = (await plan.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        using var fee = await client.PostJsonAsync($"{Root}/children/{billed}/fees", new { fee_plan_id = planId, valid_from = "2026-01-01" });
        Assert.Equal(HttpStatusCode.Created, fee.StatusCode);
        using var present = await client.PostJsonAsync($"{Root}/attendances/check-in", new { child_id = billed, at = "2026-03-02T08:00:00Z" });
        Assert.Equal(HttpStatusCode.OK, present.StatusCode);

        var parameters = new { amount_per_day = 50 };
        using var badRule = await client.PostJsonAsync($"{Root}/subsidy-rules", new { canton = "TI", name = "Bad", method = "fixed_per_day", parameters = new { }, valid_from = "2026-01-01" });
        using var rule = await client.PostJsonAsync($"{Root}/subsidy-rules", new { canton = "TI", name = "Daily", method = "fixed_per_day", parameters, valid_from = "2026-01-01" });
        using var accountantRule = await accountant.PostJsonAsync($"{Root}/subsidy-rules", new { canton = "TI", name = "Daily", method = "fixed_per_day", parameters, valid_from = "2026-01-01" });
        var ruleId = (await rule.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRule.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, accountantRule.StatusCode);

        using var unverified = await client.PostJsonAsync($"{Root}/billing/runs", new { period = "2026-03", date = "2026-03-31" });
        var first = (await unverified.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(0, first.GetProperty("billed").GetArrayLength());
        Assert.Equal(2, first.GetProperty("skipped").GetArrayLength());

        using var shortSource = await client.PostJsonAsync($"{Root}/subsidy-rules/{ruleId}/verify", new { source_reference = "ab" });
        using var verified = await client.PostJsonAsync($"{Root}/subsidy-rules/{ruleId}/verify", new { source_reference = "Cantonal ordinance 1" });
        using var again = await client.PostJsonAsync($"{Root}/subsidy-rules/{ruleId}/verify", new { source_reference = "Cantonal ordinance 1" });
        using var unknownRule = await client.PostJsonAsync($"{Root}/subsidy-rules/{Guid.NewGuid()}/verify", new { source_reference = "Cantonal ordinance 1" });
        using var rules = await accountant.GetAtAsync($"{Root}/subsidy-rules");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortSource.StatusCode);
        Assert.Equal(HttpStatusCode.OK, verified.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownRule.StatusCode);
        Assert.Equal(1, (await rules.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());

        using var run = await accountant.PostJsonAsync($"{Root}/billing/runs", new { period = "2026-03", date = "2026-03-31" });
        var result = (await run.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal(750m, result.GetProperty("billed")[0].GetProperty("net_amount").GetDecimal());
        Assert.Equal(unplanned, result.GetProperty("skipped")[0].GetProperty("child_id").GetString());
        using var rerun = await accountant.PostJsonAsync($"{Root}/billing/runs", new { period = "2026-03", date = "2026-03-31" });
        Assert.Equal(0, (await rerun.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("billed").GetArrayLength());

        var bill = await factory.InGlobalScopeAsync(ctx => ctx.ChildcareMonthlyBills.IgnoreQueryFilters().SingleAsync(b => b.ChildId == Guid.Parse(billed)));
        Assert.Equal(50m, bill.SubsidyAmount);
        Assert.NotNull(bill.InvoiceId);

        using var bills = await accountant.GetAtAsync($"{Root}/billing/bills?period=2026-03");
        using var noPeriod = await accountant.GetAtAsync($"{Root}/billing/bills");
        var row = (await bills.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data")[0];
        Assert.Equal("issued", row.GetProperty("status").GetString());
        Assert.StartsWith("Mia", row.GetProperty("child_name").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noPeriod.StatusCode);

        using var export = await client.GetAtAsync($"{Root}/billing/subsidies/export?period=2026-03&canton=TI");
        using var accountantExport = await accountant.GetAtAsync($"{Root}/billing/subsidies/export?period=2026-03");
        var csv = Encoding.UTF8.GetString(await export.Content.ReadAsByteArrayAsync());
        Assert.Contains("Rossi;Mia", csv, StringComparison.Ordinal);
        Assert.Contains("800.00;50.00", csv, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, accountantExport.StatusCode);
    }

    private static async Task<HttpResponseMessage> AddDocumentAsync(HttpClient client, string childId, string title, string? requirement, string? content)
    {
        using var form = new MultipartFormDataContent { { new StringContent(title), "title" } };
        if (requirement is not null)
        {
            form.Add(new StringContent(requirement), "requirement_id");
        }

        if (content is not null)
        {
            form.Add(new ByteArrayContent(Encoding.UTF8.GetBytes(content)), "file", "form.pdf");
        }

        return await client.PostAsync(new Uri($"{Root}/children/{childId}/documents", UriKind.Relative), form);
    }

    private async Task<string> AddChildAsync(HttpClient client, Guid tenant, string firstName, string? canton = null)
    {
        var contact = await factory.AddContactAsync(tenant, $"Family {firstName}");
        using var response = await client.PostJsonAsync($"{Root}/children", new { billing_contact_id = contact, first_name = firstName, last_name = "Rossi", enrolled_on = "2026-01-01", subsidy_canton = canton });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
    }
}
