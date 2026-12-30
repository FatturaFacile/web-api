// <copyright file="RebateSettlementProposalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The settlement proposals of the supplier rebates: the breakdown, the approval workflow, the three ways of executing a proposal (credit
/// note request, charge invoice, set-off against a payable), the cancellation, and the access and isolation rules.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RebateSettlementProposalsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/rebates";

    private static readonly DateOnly Start = new(2026, 1, 1);

    private static readonly DateOnly End = new(2026, 12, 31);

    [Fact]
    public async Task Propose_BuildsTheBreakdown_FollowsTheWorkflow_AndTheChargeInvoiceIsIssued()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbProp");
        var supplier = await factory.AddContactAsync(world.Tenant, "Prop Supplier");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-2", Net = 200m, DocumentType = "TD04" });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("PRP-1", supplier, "purchase", Start, End, Flat(5));
        using var plan = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/contributions", new { kind = "marketing", description = "Flyer", amount = 10, due_on = "2026-02-15" });
        using var run = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        var store = $"{Root}/agreements/{agreement}/settlement-proposals";

        using var empty = await client.PostAsJsonAsync(store, new { });
        using var noRate = await client.PostAsJsonAsync(store, new { execution_mode = "charge_invoice" });
        using var noInvoice = await client.PostAsJsonAsync(store, new { execution_mode = "ap_set_off" });
        using var badRate = await client.PostAsJsonAsync(store, new { execution_mode = "charge_invoice", tax_rate = 150, notes = new string('n', 2001) });
        using var unknownInvoice = await client.PostAsJsonAsync(store, new { execution_mode = "ap_set_off", passive_invoice_id = Guid.NewGuid() });
        using var typed = await client.PostAsJsonAsync(store, new { execution_mode = 5 });
        using var created = await client.PostAsJsonAsync(store, new { execution_mode = "charge_invoice", tax_rate = 22, notes = "Year end" });
        using var again = await client.PostAsJsonAsync(store, new { execution_mode = "charge_invoice", tax_rate = 22 });
        var proposal = await created.ReportDataAsync();
        var id = proposal.GetProperty("id").GetString();

        Assert.Equal(HttpStatusCode.Created, plan.StatusCode);
        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("execution_mode");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRate.StatusCode);
        (await noRate.ReadJsonAsync()).AssertErrors("tax_rate");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noInvoice.StatusCode);
        (await noInvoice.ReadJsonAsync()).AssertErrors("passive_invoice_id");
        (await badRate.ReadJsonAsync()).AssertErrors("tax_rate", "notes");
        (await unknownInvoice.ReadJsonAsync()).AssertErrors("passive_invoice_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("execution_mode");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("draft", "supplier_claim", "charge_invoice", "Year end", 1), (proposal.GetProperty("status").GetString(), proposal.GetProperty("settlement_type").GetString(), proposal.GetProperty("execution_mode").GetString(), proposal.GetProperty("notes").GetString(), proposal.GetProperty("version").GetInt32()));
        Assert.Equal((50m, 61m, 22m, 11m), (proposal.Money("amount"), proposal.Money("gross_amount"), proposal.Money("tax_rate"), proposal.Money("tax_amount")));
        Assert.Equal(("PRP-1", "purchase"), (proposal.GetProperty("agreement").GetProperty("code").GetString(), proposal.GetProperty("agreement").GetProperty("direction").GetString()));
        var lines = proposal.GetProperty("lines").EnumerateArray().ToArray();
        Assert.Equal(new[] { "contribution", "credit_note", "invoice" }, lines.Select(l => l.GetProperty("line_type").GetString()!).Order(StringComparer.Ordinal));
        Assert.Equal(50m, lines.Sum(l => l.Money("rebate_amount")));
        var flyer = Assert.Single(lines, l => string.Equals(l.GetProperty("line_type").GetString(), "contribution", StringComparison.Ordinal));
        Assert.Equal(("Flyer", 10m, "2026-02-15"), (flyer.GetProperty("reference").GetString(), flyer.Money("rebate_amount"), flyer.GetProperty("reference_date").GetString()));
        Assert.Equal("proposed", Assert.Single(proposal.GetProperty("accruals").EnumerateArray()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        (await again.ReadJsonAsync()).AssertErrors("agreement");

        using var dashboard = await client.GetAtAsync($"{Root}/dashboard");
        using var shown = await client.GetAtAsync($"{Root}/agreements/{agreement}");
        Assert.Equal(0m, (await dashboard.ReportDataAsync()).GetProperty("accrued_open").Money("purchase"));
        Assert.Equal(0m, (await shown.ReportDataAsync()).Money("open_rebate"));

        var steps = $"{Root}/settlement-proposals/{id}";
        using var earlyExecute = await client.PostAsJsonAsync($"{steps}/execute", new { });
        using var earlyApprove = await client.PostAsJsonAsync($"{steps}/approve", new { });
        using var staleSubmit = await client.PostAsJsonAsync($"{steps}/submit", new { version = 9 });
        using var badVersion = await client.PostAsJsonAsync($"{steps}/submit", new { version = 0 });
        using var submit = await client.PostAsJsonAsync($"{steps}/submit", new { version = 1 });
        using var submitAgain = await client.PostAsJsonAsync($"{steps}/submit", new { });
        using var approve = await client.PostAsJsonAsync($"{steps}/approve", new { version = 2 });
        using var badDate = await client.PostAsJsonAsync($"{steps}/execute", new { executed_on = "soon" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyExecute.StatusCode);
        (await earlyExecute.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyApprove.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, staleSubmit.StatusCode);
        (await staleSubmit.ReadJsonAsync()).AssertErrors("version");
        (await badVersion.ReadJsonAsync()).AssertErrors("version");
        var pending = await submit.ReportDataAsync();
        Assert.Equal(("pending_approval", 2), (pending.GetProperty("status").GetString(), pending.GetProperty("version").GetInt32()));
        Assert.NotEqual(JsonValueKind.Null, pending.GetProperty("submitted_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submitAgain.StatusCode);
        var approved = await approve.ReportDataAsync();
        Assert.Equal(("approved", 3), (approved.GetProperty("status").GetString(), approved.GetProperty("version").GetInt32()));
        Assert.NotEqual(JsonValueKind.Null, approved.GetProperty("approved_by").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, approved.GetProperty("approved_at").ValueKind);
        (await badDate.ReadJsonAsync()).AssertErrors("executed_on");

        using var execute = await client.PostAsJsonAsync($"{steps}/execute", new { version = 3, executed_on = "2026-04-15" });
        using var cancelSettled = await client.PostAsJsonAsync($"{steps}/cancel", new { });
        using var contributions = await client.GetAtAsync($"{Root}/agreements/{agreement}/contributions");
        using var accruals = await client.GetAtAsync($"{Root}/agreements/{agreement}/accruals");
        var executed = await execute.ReportDataAsync();

        Assert.Equal(HttpStatusCode.OK, execute.StatusCode);
        Assert.Equal(("settled", "2026-04-15", 4), (executed.GetProperty("status").GetString(), executed.GetProperty("settled_on").GetString(), executed.GetProperty("version").GetInt32()));
        var documentId = executed.GetProperty("document_id").GetGuid();
        Assert.Equal(documentId, executed.GetProperty("credit_note_id").GetGuid());
        var document = await factory.InGlobalScopeAsync(async ctx => await ctx.Invoices.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == documentId));
        Assert.Equal((InvoiceTypes.Standard, supplier, 50m), (document!.InvoiceType, document.ContactId, document.TotalNet));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelSettled.StatusCode);
        Assert.Equal("settled", (await contributions.ReportDataAsync())[0].GetProperty("status").GetString());
        Assert.Equal("settled", Assert.Single((await accruals.ReportDataAsync()).EnumerateArray()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Proposals_AreListedAndShown_WithTheirFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbPropList");
        var supplier = await factory.AddContactAsync(world.Tenant, "List Supplier");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("PLS-1", supplier, "purchase", Start, End, Flat(5));
        using var run = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        using var created = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settlement-proposals", new { execution_mode = "credit_note_request", tax_rate = 0 });
        var id = (await created.ReportDataAsync()).GetProperty("id").GetString();
        using var direct = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settle", new { });

        using var all = await client.GetAtAsync($"{Root}/settlement-proposals");
        using var byAgreement = await client.GetAtAsync($"{Root}/settlement-proposals?agreement_id={agreement}");
        using var drafts = await client.GetAtAsync($"{Root}/settlement-proposals?status=draft");
        using var settled = await client.GetAtAsync($"{Root}/settlement-proposals?status=settled");
        using var values = await client.GetAtAsync($"{Root}/settlement-proposals?grid_values=status");
        using var badAgreement = await client.GetAtAsync($"{Root}/settlement-proposals?agreement_id=nope");
        using var badStatus = await client.GetAtAsync($"{Root}/settlement-proposals?status=nope");
        using var shown = await client.GetAtAsync($"{Root}/settlement-proposals/{id}");
        using var unknown = await client.GetAtAsync($"{Root}/settlement-proposals/{Guid.NewGuid()}");
        using var settlements = await client.GetAtAsync($"{Root}/settlements");

        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, direct.StatusCode);
        var row = Assert.Single((await all.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(("PLS-1", "credit_note_request", 1), (row.GetProperty("agreement").GetProperty("code").GetString(), row.GetProperty("execution_mode").GetString(), row.GetProperty("lines").GetArrayLength()));
        Assert.Single((await byAgreement.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Single((await drafts.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await settled.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badAgreement.StatusCode);
        (await badAgreement.ReadJsonAsync()).AssertErrors("agreement_id");
        (await badStatus.ReadJsonAsync()).AssertErrors("status");
        var detail = await shown.ReportDataAsync();
        Assert.Equal((id, 1, 1), (detail.GetProperty("id").GetString(), detail.GetProperty("lines").GetArrayLength(), detail.GetProperty("accruals").GetArrayLength()));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Single((await settlements.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task SetOff_AddsToThePaidAmountOfTheInvoice_AndBooksTheLedgerWithTheAccounts()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbSetOff");
        var accounts = await factory.SeedPostingLedgerAsync(world.Tenant, 2026, DateTime.UtcNow.Year + 2);
        var supplier = await factory.AddContactAsync(world.Tenant, "SetOff Supplier");
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("SOF-1", supplier, "purchase", Start, End, Accounts(accounts, 5));
        using var run = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        using var created = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settlement-proposals", new { execution_mode = "ap_set_off", tax_rate = 22, passive_invoice_id = invoice.Id });
        var id = (await created.ReportDataAsync()).GetProperty("id").GetString();
        var steps = $"{Root}/settlement-proposals/{id}";
        using var submit = await client.PostAsJsonAsync($"{steps}/submit", new { });
        using var approve = await client.PostAsJsonAsync($"{steps}/approve", new { });

        using var noVat = await client.PostAsJsonAsync($"{steps}/execute", new { payables_account_id = accounts[PostingAccountRoles.Payables] });
        using var execute = await client.PostAsJsonAsync($"{steps}/execute", new { executed_on = "2026-04-15", payables_account_id = accounts[PostingAccountRoles.Payables], vat_account_id = accounts[PostingAccountRoles.InputVat] });
        var paid = await factory.InGlobalScopeAsync(async ctx => await ctx.PassiveInvoices.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == invoice.Id));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noVat.StatusCode);
        (await noVat.ReadJsonAsync()).AssertErrors("vat_account_id");
        Assert.Equal(HttpStatusCode.OK, execute.StatusCode);
        var settled = await execute.ReportDataAsync();
        Assert.Equal(("settled", 61m, invoice.Id.ToString()), (settled.GetProperty("status").GetString(), settled.Money("set_off_amount"), settled.GetProperty("passive_invoice_id").GetString()));
        Assert.NotEqual(JsonValueKind.Null, settled.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, settled.GetProperty("document_id").ValueKind);
        Assert.Equal((61m, "partially_paid"), (paid!.TotalPaid, paid.PaymentStatus));
    }

    [Fact]
    public async Task SetOff_NeedsAnInvoiceOfTheSupplierThatCoversTheRebate_AndWithoutAccountsNothingIsBooked()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbSetOffRules");
        var supplier = await factory.AddContactAsync(world.Tenant, "Rules Supplier");
        var other = await factory.AddContactAsync(world.Tenant, "Other Supplier");
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        var small = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-S", Net = 10m });
        var credit = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-C", Net = 100m, DocumentType = "TD04" });
        var foreign = await factory.AddPassiveInvoiceAsync(world.Tenant, other, new PassiveInvoiceSeed { Number = "P-F", Net = 1000m });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("SOR-1", supplier, "purchase", Start, End, Flat(5));
        using var run = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        var store = $"{Root}/agreements/{agreement}/settlement-proposals";

        using var tooSmall = await client.PostAsJsonAsync(store, new { execution_mode = "ap_set_off", passive_invoice_id = small.Id });
        using var creditNote = await client.PostAsJsonAsync(store, new { execution_mode = "ap_set_off", passive_invoice_id = credit.Id });
        using var foreignInvoice = await client.PostAsJsonAsync(store, new { execution_mode = "ap_set_off", passive_invoice_id = foreign.Id });
        using var created = await client.PostAsJsonAsync(store, new { execution_mode = "ap_set_off", passive_invoice_id = invoice.Id, notes = "Offset" });
        var id = (await created.ReportDataAsync()).GetProperty("id").GetString();
        var steps = $"{Root}/settlement-proposals/{id}";
        using var submit = await client.PostAsJsonAsync($"{steps}/submit", new { });
        using var approve = await client.PostAsJsonAsync($"{steps}/approve", new { });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var found = await ctx.PassiveInvoices.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == invoice.Id);
            found!.ApplyPaid(1200m);
            _ = await ctx.SaveChangesAsync();
            return true;
        });

        using var covered = await client.PostAsJsonAsync($"{steps}/execute", new { });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var found = await ctx.PassiveInvoices.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == invoice.Id);
            found!.ApplyPaid(0m);
            _ = await ctx.SaveChangesAsync();
            return true;
        });
        using var execute = await client.PostAsJsonAsync($"{steps}/execute", new { });

        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooSmall.StatusCode);
        (await tooSmall.ReadJsonAsync()).AssertErrors("passive_invoice_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, creditNote.StatusCode);
        (await creditNote.ReadJsonAsync()).AssertErrors("passive_invoice_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignInvoice.StatusCode);
        (await foreignInvoice.ReadJsonAsync()).AssertErrors("passive_invoice_id");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, covered.StatusCode);
        (await covered.ReadJsonAsync()).AssertErrors("passive_invoice_id");
        Assert.Equal(HttpStatusCode.OK, execute.StatusCode);
        var settled = await execute.ReportDataAsync();
        // 5% of the net volume: the invoices of 1000 and 10 less the credit note of 100
        Assert.Equal((45.5m, "settled"), (settled.Money("set_off_amount"), settled.GetProperty("status").GetString()));
        Assert.Equal(JsonValueKind.Null, settled.GetProperty("journal_entry_id").ValueKind);
    }

    [Fact]
    public async Task Cancel_ReopensTheAccruals_FromEveryStepBeforeTheExecution_AndACreditNoteRequestOnlyRecordsTheRequest()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbCancel");
        var supplier = await factory.AddContactAsync(world.Tenant, "Cancel Supplier");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("CAN-1", supplier, "purchase", Start, End, Flat(5));
        using var calculated = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/calculate", new { as_of = "2026-03-31" });
        var store = $"{Root}/agreements/{agreement}/settlement-proposals";

        using var first = await client.PostAsJsonAsync(store, new { execution_mode = "credit_note_request", tax_rate = 0 });
        var firstId = (await first.ReportDataAsync()).GetProperty("id").GetString();
        using var staleCancel = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{firstId}/cancel", new { version = 4 });
        using var cancelDraft = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{firstId}/cancel", new { version = 1 });
        using var afterDraft = await client.GetAtAsync($"{Root}/agreements/{agreement}/accruals");
        using var submitCancelled = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{firstId}/submit", new { });
        using var second = await client.PostAsJsonAsync(store, new { execution_mode = "credit_note_request", tax_rate = 0 });
        var secondId = (await second.ReportDataAsync()).GetProperty("id").GetString();
        using var submit = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{secondId}/submit", new { });
        using var approve = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{secondId}/approve", new { });
        using var cancelApproved = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{secondId}/cancel", new { });
        using var third = await client.PostAsJsonAsync(store, new { execution_mode = "credit_note_request", tax_rate = 0 });
        var thirdId = (await third.ReportDataAsync()).GetProperty("id").GetString();
        using var submitThird = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{thirdId}/submit", new { });
        using var approveThird = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{thirdId}/approve", new { });
        using var execute = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{thirdId}/execute", new { });
        using var accruals = await client.GetAtAsync($"{Root}/agreements/{agreement}/accruals");
        using var unknown = await client.PostAsJsonAsync($"{Root}/settlement-proposals/{Guid.NewGuid()}/cancel", new { });

        Assert.Equal(HttpStatusCode.OK, calculated.StatusCode);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, staleCancel.StatusCode);
        (await staleCancel.ReadJsonAsync()).AssertErrors("version");
        var cancelled = await cancelDraft.ReportDataAsync();
        Assert.Equal(("cancelled", 2), (cancelled.GetProperty("status").GetString(), cancelled.GetProperty("version").GetInt32()));
        Assert.Empty(cancelled.GetProperty("accruals").EnumerateArray());
        Assert.Equal("accrued", Assert.Single((await afterDraft.ReportDataAsync()).EnumerateArray()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submitCancelled.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal("cancelled", (await cancelApproved.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Created, third.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submitThird.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approveThird.StatusCode);
        var executed = await execute.ReportDataAsync();
        Assert.Equal(("settled", JsonValueKind.Null, JsonValueKind.Null), (executed.GetProperty("status").GetString(), executed.GetProperty("document_id").ValueKind, executed.GetProperty("journal_entry_id").ValueKind));
        Assert.Equal("settled", Assert.Single((await accruals.ReportDataAsync()).EnumerateArray()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Propose_IsForSupplierAgreementsWithOpenAccruals_AndAFixedBonusIsItsOwnLine()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbPropRules");
        var supplier = await factory.AddContactAsync(world.Tenant, "Bonus Supplier");
        var customer = await factory.AddContactAsync(world.Tenant, "Bonus Customer");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sales = await client.CreateActiveAgreementAsync("PRR-1", customer, "sales", Start, End);
        var idle = await client.CreateActiveAgreementAsync("PRR-2", supplier, "purchase", Start, End, Flat(5));
        var bonus = await client.CreateActiveAgreementAsync(
            "PRR-3",
            supplier,
            "purchase",
            Start,
            End,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["rebate_type"] = "fixed_bonus", ["fixed_bonus_target"] = 500, ["fixed_bonus_amount"] = 80, ["tiers"] = Array.Empty<object>() });
        using var run = await client.PostAsJsonAsync($"{Root}/agreements/{bonus}/accrual-runs", new { period_end = "2026-03-31" });

        using var customerProposal = await client.PostAsJsonAsync($"{Root}/agreements/{sales}/settlement-proposals", new { execution_mode = "charge_invoice", tax_rate = 22 });
        using var nothing = await client.PostAsJsonAsync($"{Root}/agreements/{idle}/settlement-proposals", new { execution_mode = "charge_invoice", tax_rate = 22 });
        using var unknown = await client.PostAsJsonAsync($"{Root}/agreements/{Guid.NewGuid()}/settlement-proposals", new { execution_mode = "charge_invoice", tax_rate = 22 });
        using var created = await client.PostAsJsonAsync($"{Root}/agreements/{bonus}/settlement-proposals", new { execution_mode = "charge_invoice", tax_rate = 8.1 });

        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        Assert.Equal(80m, (await run.ReportDataAsync()).Money("delta_amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, customerProposal.StatusCode);
        (await customerProposal.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        (await nothing.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var proposal = await created.ReportDataAsync();
        Assert.Equal((80m, 86.48m, 6.48m), (proposal.Money("amount"), proposal.Money("gross_amount"), proposal.Money("tax_amount")));
        var lines = proposal.GetProperty("lines").EnumerateArray().ToArray();
        var bonusLine = Assert.Single(lines, l => string.Equals(l.GetProperty("line_type").GetString(), "bonus", StringComparison.Ordinal));
        Assert.Equal(("PRR-3", 80m, 1000m), (bonusLine.GetProperty("reference").GetString(), bonusLine.Money("rebate_amount"), bonusLine.Money("net_amount")));
        Assert.Equal(0m, Assert.Single(lines, l => string.Equals(l.GetProperty("line_type").GetString(), "invoice", StringComparison.Ordinal)).Money("rebate_amount"));
    }

    [Fact]
    public async Task Proposals_AreReadableByMembers_ButWritingNeedsAccess_AndCompaniesAreIsolated()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbPropAccess");
        var other = await factory.SeedInvoicingWorldAsync("RbPropOther");
        var supplier = await factory.AddContactAsync(world.Tenant, "Access Supplier");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "RbPropDenied", TenantRoles.Member, "deny:rebates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var agreement = await client.CreateActiveAgreementAsync("PAC-1", supplier, "purchase", Start, End, Flat(5));
        using var run = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        using var created = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settlement-proposals", new { execution_mode = "credit_note_request", tax_rate = 0 });
        var id = (await created.ReportDataAsync()).GetProperty("id").GetString();
        var body = new { execution_mode = "credit_note_request", tax_rate = 0 };

        using var readerList = await reader.GetAtAsync($"{Root}/settlement-proposals");
        using var readerShow = await reader.GetAtAsync($"{Root}/settlement-proposals/{id}");
        using var readerStore = await reader.PostAsJsonAsync($"{Root}/agreements/{agreement}/settlement-proposals", body);
        using var readerSubmit = await reader.PostAsJsonAsync($"{Root}/settlement-proposals/{id}/submit", new { });
        using var readerApprove = await reader.PostAsJsonAsync($"{Root}/settlement-proposals/{id}/approve", new { });
        using var readerExecute = await reader.PostAsJsonAsync($"{Root}/settlement-proposals/{id}/execute", new { });
        using var readerCancel = await reader.PostAsJsonAsync($"{Root}/settlement-proposals/{id}/cancel", new { });
        using var deniedList = await denied.GetAtAsync($"{Root}/settlement-proposals");
        using var anonymousList = await anonymous.GetAtAsync($"{Root}/settlement-proposals");
        using var foreignList = await foreign.GetAtAsync($"{Root}/settlement-proposals");
        using var foreignShow = await foreign.GetAtAsync($"{Root}/settlement-proposals/{id}");
        using var foreignStore = await foreign.PostAsJsonAsync($"{Root}/agreements/{agreement}/settlement-proposals", body);
        using var foreignSubmit = await foreign.PostAsJsonAsync($"{Root}/settlement-proposals/{id}/submit", new { });

        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSubmit.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerApprove.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerExecute.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCancel.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Empty((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignStore.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignSubmit.StatusCode);
    }

    private static Dictionary<string, object?> Flat(decimal rate) =>
        new(StringComparer.Ordinal) { ["tiers"] = new object[] { new { threshold_amount = 0, rate_percent = rate } } };

    private static Dictionary<string, object?> Accounts(IReadOnlyDictionary<string, Guid> ledger, decimal rate)
    {
        var body = Flat(rate);
        body["accrual_account_id"] = ledger[PostingAccountRoles.Receivables];
        body["income_account_id"] = ledger[PostingAccountRoles.SalesRevenue];
        return body;
    }
}
