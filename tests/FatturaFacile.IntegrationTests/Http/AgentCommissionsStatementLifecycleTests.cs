// <copyright file="AgentCommissionsStatementLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsStatementLifecycleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AgentCommissionsTestSupport.Root;

    private const string Statements = Root + "/statements";

    [Fact]
    public async Task AStatement_IsApprovedInvoicedAndPaid()
    {
        var (world, agent, statement) = await DrawnAsync("LifecycleFlow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var approved = await owner.PostAsJsonAsync($"{Statements}/{statement}/approve", new { });
        using var invoiced = await owner.PostAsJsonAsync($"{Statements}/{statement}/self-billing", new { date = "2026-04-10" });
        using var paid = await owner.PostAsJsonAsync($"{Statements}/{statement}/pay", new { reference = "WIRE-7", paid_on = "2026-04-20" });
        using var shown = await owner.GetAtAsync($"{Statements}/{statement}");

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        var approvedData = (await approved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", approvedData.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, approvedData.GetProperty("approved_at").ValueKind);
        Assert.Equal(1, approvedData.GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, invoiced.StatusCode);
        var invoicedData = (await invoiced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("invoiced", invoicedData.GetProperty("status").GetString());
        Assert.Equal("AF-2026-00001", invoicedData.GetProperty("self_billing_number").GetString());
        Assert.Equal("2026-04-10", invoicedData.GetProperty("self_billing_date").GetString());
        var payload = invoicedData.GetProperty("self_billing_payload");
        Assert.Equal("agent_commission_invoice", payload.GetProperty("document_kind").GetString());
        Assert.Equal("1000.00", payload.GetProperty("taxable_amount").GetString());
        Assert.Equal("1220.00", payload.GetProperty("document_total").GetString());
        Assert.Equal("22.0000", payload.GetProperty("vat_rate").GetString());
        Assert.Equal("23.0000", payload.GetProperty("withholding_rate").GetString());
        Assert.Equal("1027.56", payload.GetProperty("net_payable").GetString());
        Assert.Equal("Anna", payload.GetProperty("agent").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
        var paidData = (await paid.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("paid", paidData.GetProperty("status").GetString());
        Assert.Equal("WIRE-7", paidData.GetProperty("payment_reference").GetString());
        Assert.StartsWith("2026-04-20", paidData.GetProperty("paid_at").GetString(), StringComparison.Ordinal);
        Assert.Equal("paid", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.NotEqual(Guid.Empty, agent);
    }

    [Fact]
    public async Task EveryTransition_RefusesAStatementInTheWrongStatusWith409()
    {
        var (world, _, statement) = await DrawnAsync("LifecycleStatus");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invoiceDraft = await owner.PostAsJsonAsync($"{Statements}/{statement}/self-billing", new { });
        using var payDraft = await owner.PostAsJsonAsync($"{Statements}/{statement}/pay", new { });
        _ = await owner.PostAsJsonAsync($"{Statements}/{statement}/approve", new { });
        using var approveAgain = await owner.PostAsJsonAsync($"{Statements}/{statement}/approve", new { });
        _ = await owner.PostAsJsonAsync($"{Statements}/{statement}/pay", new { });
        using var voidPaid = await owner.PostAsJsonAsync($"{Statements}/{statement}/void", new { });
        using var payAgain = await owner.PostAsJsonAsync($"{Statements}/{statement}/pay", new { });

        Assert.Equal(HttpStatusCode.Conflict, invoiceDraft.StatusCode);
        Assert.Equal("only_approved_can_be_invoiced", await invoiceDraft.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Conflict, payDraft.StatusCode);
        Assert.Equal("only_approved_can_be_paid", await payDraft.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Conflict, approveAgain.StatusCode);
        Assert.Equal("only_draft_can_be_approved", await approveAgain.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Conflict, voidPaid.StatusCode);
        Assert.Equal("cannot_void", await voidPaid.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Conflict, payAgain.StatusCode);
    }

    [Fact]
    public async Task AVoidedStatement_GivesItsLinesAndItsBalanceBackSoThePeriodCanBeDrawnAgain()
    {
        var (world, agent, statement, entry) = await DrawnWithEntryAsync("LifecycleVoid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var voided = await owner.PostAsJsonAsync($"{Statements}/{statement}/void", new { });
        var reopened = await factory.EntryAsync(entry);
        var balance = await factory.BalanceAsync(agent, 2026);
        var again = await owner.GenerateStatementAsync(agent.ToString());
        using var voidAgain = await owner.PostAsJsonAsync($"{Statements}/{statement}/void", new { });

        Assert.Equal(HttpStatusCode.OK, voided.StatusCode);
        Assert.Equal("void", (await voided.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(0m, reopened.SettledAmount);
        Assert.Equal(EntryStatuses.Eligible, reopened.Status);
        Assert.Equal(0m, balance!.CommissionYtd);
        Assert.Equal(0m, balance.EnasarcoAgentYtd);
        Assert.Equal("EC-2026-00002", again.GetProperty("number").GetString());
        Assert.Equal(HttpStatusCode.Conflict, voidAgain.StatusCode);
    }

    [Fact]
    public async Task ThePayout_IsBlockedWhileACollectionIsNoLongerReconciled()
    {
        var (world, _, statement, entry) = await DrawnWithEntryAsync("LifecycleBlocked");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await factory.LowerEligibleAsync(entry, 400m);

        using var approve = await owner.PostAsJsonAsync($"{Statements}/{statement}/approve", new { });
        using var pay = await owner.PostAsJsonAsync($"{Statements}/{statement}/pay", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, approve.StatusCode);
        Assert.Equal("payout_blocked", await approve.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Conflict, pay.StatusCode);
    }

    [Fact]
    public async Task TheCommissionInvoice_IsRefusedForAnAgentPaidOnSalaryAndItsNumberIsPerYear()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("LifecycleSalary");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var anna = (await owner.CreateAgentAsync(world.Anna)).Id();
        var bruno = (await owner.CreateAgentAsync(world.Bruno, ("settlement_channel", "salary"))).Id();
        _ = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(anna), "S-1", 1000m, 100m, new DateOnly(2026, 2, 10));
        _ = await factory.SeedLedgerEntryAsync(world.Tenant, Guid.Parse(bruno), "S-2", 1000m, 100m, new DateOnly(2026, 2, 11));
        var annaStatement = (await owner.GenerateStatementAsync(anna)).Id();
        var brunoStatement = (await owner.GenerateStatementAsync(bruno)).Id();
        _ = await owner.PostAsJsonAsync($"{Statements}/{annaStatement}/approve", new { });
        _ = await owner.PostAsJsonAsync($"{Statements}/{brunoStatement}/approve", new { });

        using var salary = await owner.PostAsJsonAsync($"{Statements}/{brunoStatement}/self-billing", new { });
        using var thisYear = await owner.PostAsJsonAsync($"{Statements}/{annaStatement}/self-billing", new { date = "2026-05-02" });
        using var badDate = await owner.PostAsJsonAsync($"{Statements}/{annaStatement}/self-billing", new { date = "junk" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, salary.StatusCode);
        Assert.Equal("settled_on_salary", await salary.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.OK, thisYear.StatusCode);
        Assert.Equal("AF-2026-00001", (await thisYear.ReadJsonAsync()).GetProperty("data").GetProperty("self_billing_number").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.True((await badDate.ReadJsonAsync()).HasError("date"));
    }

    [Fact]
    public async Task TheSelfBillingAndThePayment_AcceptAnEmptyBodyAndValidateTheirFields()
    {
        var (world, _, statement) = await DrawnAsync("LifecycleBodies");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.PostAsJsonAsync($"{Statements}/{statement}/approve", new { });

        using var badReference = await owner.PostAsJsonAsync($"{Statements}/{statement}/pay", new { reference = new string('r', 121), paid_on = "junk" });
        using var wrongType = await owner.PostAsJsonAsync($"{Statements}/{statement}/pay", new { reference = 5 });
        using var noBody = await owner.PostAsync($"{Statements}/{statement}/self-billing", content: null);
        using var noBodyPay = await owner.PostAsync($"{Statements}/{statement}/pay", content: null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badReference.StatusCode);
        var errors = await badReference.ReadJsonAsync();
        Assert.True(errors.HasError("reference"));
        Assert.True(errors.HasError("paid_on"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.OK, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.OK, noBodyPay.StatusCode);
    }

    [Fact]
    public async Task ThePdf_IsDownloadedWithTheNumberOfTheStatementAsItsName()
    {
        var (world, _, statement) = await DrawnAsync("LifecyclePdf");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var response = await owner.GetAtAsync($"{Statements}/{statement}/pdf");
        using var bySales = await sales.GetAtAsync($"{Statements}/{statement}/pdf");
        using var missing = await owner.GetAtAsync($"{Statements}/{Guid.CreateVersion7()}/pdf");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal("statement-EC-2026-00001.pdf", response.Content.Headers.ContentDisposition!.FileName!.Trim('"'));
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var text = Encoding.Latin1.GetString(bytes);
        Assert.StartsWith("%PDF-1.4", text, StringComparison.Ordinal);
        Assert.Contains("EC-2026-00001", text, StringComparison.Ordinal);
        Assert.Contains("INV-1", text, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, bySales.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task WithoutAMailTransport_TheDispatchFailsWith503AndIsNotRecorded()
    {
        var (world, _, statement) = await DrawnAsync("LifecycleNoMail");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await factory.SetEmailAsync(world.Anna, "anna@agents.test");

        using var response = await owner.PostAsJsonAsync($"{Statements}/{statement}/send", new { });
        using var shown = await owner.GetAtAsync($"{Statements}/{statement}");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("agent_commissions_statement_mail_unavailable", await response.ProblemCodeAsync());
        Assert.Equal(0, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("sent_count").GetInt32());
    }

    [Fact]
    public async Task TheDispatch_ValidatesItsFieldsAndNeedsARecipient()
    {
        var (world, _, statement) = await DrawnAsync("LifecycleSendInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await owner.PostAsJsonAsync($"{Statements}/{statement}/send", new { recipient = "not-an-address", locale = "es" });
        using var wrongTypes = await owner.PostAsJsonAsync($"{Statements}/{statement}/send", new { recipient = 5, locale = true });
        await factory.SetEmailAsync(world.Anna, null);
        using var noRecipient = await owner.PostAsJsonAsync($"{Statements}/{statement}/send", new { });
        using var missing = await owner.PostAsJsonAsync($"{Statements}/{Guid.CreateVersion7()}/send", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("recipient"));
        Assert.True(errors.HasError("locale"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRecipient.StatusCode);
        Assert.Equal("no_recipient", await noRecipient.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ThePeopleWhoMaySettleOnly_ApproveButDoNotRead()
    {
        var (world, _, statement) = await DrawnAsync("LifecycleSettler");
        var (_, settleOnly) = await factory.AddMemberAsync(world.Tenant, "settle", "member", "agent_commissions.settle");
        using var settle = await factory.CreateBearerClientAsync(settleOnly);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var bySales = await sales.PostAsJsonAsync($"{Statements}/{statement}/approve", new { });
        using var bySettler = await settle.PostAsJsonAsync($"{Statements}/{statement}/approve", new { });
        using var listBySettler = await settle.GetAtAsync(Statements);

        Assert.Equal(HttpStatusCode.Forbidden, bySales.StatusCode);
        Assert.Equal("module_access_denied", await bySales.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.OK, bySettler.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listBySettler.StatusCode);
    }

    private async Task<(AgentCommissionsWorld World, Guid Agent, string Statement)> DrawnAsync(string label)
    {
        var (world, agent, statement, _) = await DrawnWithEntryAsync(label);
        return (world, agent, statement);
    }

    private async Task<(AgentCommissionsWorld World, Guid Agent, string Statement, Guid Entry)> DrawnWithEntryAsync(string label)
    {
        var world = await factory.SeedAgentCommissionsWorldAsync(label);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agent = Guid.Parse((await owner.CreateAgentAsync(world.Anna)).Id());
        var entry = await factory.SeedLedgerEntryAsync(world.Tenant, agent, "INV-1", 10000m, 1000m, new DateOnly(2026, 2, 10));
        var statement = (await owner.GenerateStatementAsync(agent.ToString())).Id();
        return (world, agent, statement, entry);
    }
}
