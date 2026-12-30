// <copyright file="SupplierInvoicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SupplierInvoicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PurchasesTestSupport.SupplierInvoicesRoot;

    [Fact]
    public async Task Index_FiltersBySupplierDocumentTypeAndPaymentStatus()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvIndex");
        var other = await factory.AddContactAsync(world.Tenant, "Other Supplier", ContactTypes.Supplier);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "A-1" });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "A-2", DocumentType = "TD04" });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "A-3", Paid = 50m });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, other, new PassiveInvoiceSeed { Number = "B-1", Paid = 122m });

        using var all = await client.GetAtAsync(Root + "?sort_by=invoice_number&sort_dir=asc");
        using var bySupplier = await client.GetAtAsync($"{Root}?supplier_id={other}");
        using var byType = await client.GetAtAsync(Root + "?document_type=TD04");
        using var byStatus = await client.GetAtAsync(Root + "?payment_status=partially_paid");
        using var paid = await client.GetAtAsync(Root + "?payment_status=paid&supplier_id=" + world.Supplier);
        using var blank = await client.GetAtAsync(Root + "?document_type=%20&payment_status=%20");
        using var values = await client.GetAtAsync(Root + "?grid_values=payment_status");
        var allBody = await all.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(["A-1", "A-2", "A-3", "B-1"], allBody.Strings("invoice_number"));
        Assert.Equal("Other Supplier", allBody.GetProperty("data")[3].GetProperty("supplier_name").GetString());
        Assert.Equal(["B-1"], (await bySupplier.ReadJsonAsync()).Strings("invoice_number"));
        Assert.Equal(["A-2"], (await byType.ReadJsonAsync()).Strings("invoice_number"));
        Assert.Equal(["A-3"], (await byStatus.ReadJsonAsync()).Strings("invoice_number"));
        Assert.Equal(0, (await paid.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(4, (await blank.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("payment_status", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task Show_ReturnsTheDocumentWithTheSupplierName()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier);

        using var show = await client.GetAtAsync($"{Root}/{invoice.Id}");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        var data = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal("INV-SEED-1", data.GetProperty("invoice_number").GetString());
        Assert.StartsWith("Seed Supplier", data.GetProperty("supplier_name").GetString(), StringComparison.Ordinal);
        Assert.Equal(122m, data.GetProperty("total_amount").AsDecimal());
        Assert.Equal("unpaid", data.GetProperty("payment_status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Lines_ListsTheLinesInOrderOrNotFound()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvLines");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier);

        var lines = await client.GetDataAsync($"{Root}/{invoice.Id}/lines");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}/lines");

        Assert.Equal(["Line 1", "Line 2"], lines.EnumerateArray().Select(l => l.GetProperty("description").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task CostAccount_OverridesTheDocumentAndEveryLine()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvCost");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier);
        var account = (await factory.PostingAccountsAsync(world.Tenant))[PostingAccountRoles.PurchaseExpense];

        using var response = await client.PutAtAsync($"{Root}/{invoice.Id}/cost-account", new { cost_account_id = account });
        var lines = await client.GetDataAsync($"{Root}/{invoice.Id}/lines");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(account.ToString(), data.GetProperty("cost_account_id").GetString());
        Assert.Equal("manual", data.GetProperty("cost_account_source").GetString());
        Assert.All(lines.EnumerateArray(), line => Assert.Equal(account.ToString(), line.GetProperty("cost_account_id").GetString()));
    }

    [Fact]
    public async Task CostAccount_WithLineIds_OnlyTouchesThoseLines()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvCostLines");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier);
        var account = (await factory.PostingAccountsAsync(world.Tenant))[PostingAccountRoles.PurchaseExpense];

        using var response = await client.PutAtAsync($"{Root}/{invoice.Id}/cost-account", new { cost_account_id = account, line_ids = new[] { invoice.LineIds[0] } });
        var lines = (await client.GetDataAsync($"{Root}/{invoice.Id}/lines")).EnumerateArray().ToList();
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("cost_account_id").ValueKind);
        Assert.Equal(account.ToString(), lines[0].GetProperty("cost_account_id").GetString());
        Assert.Equal(JsonValueKind.Null, lines[1].GetProperty("cost_account_id").ValueKind);
    }

    [Fact]
    public async Task CostAccount_WithInvalidValues_ReportsThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvCostInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier);
        var foreign = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "INV-FOREIGN" });

        using var empty = await client.PutAtAsync($"{Root}/{invoice.Id}/cost-account", new { });
        using var unknownAccount = await client.PutAtAsync($"{Root}/{invoice.Id}/cost-account", new { cost_account_id = Guid.Empty });
        using var badLines = await client.PutAtAsync($"{Root}/{invoice.Id}/cost-account", new { cost_account_id = Guid.CreateVersion7(), line_ids = new[] { "nope", foreign.LineIds[0].ToString(), invoice.LineIds[0].ToString() } });
        using var missing = await client.PutAtAsync($"{Root}/{Guid.CreateVersion7()}/cost-account", new { cost_account_id = (await factory.PostingAccountsAsync(world.Tenant))[PostingAccountRoles.PurchaseExpense] });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("cost_account_id"));
        Assert.True((await unknownAccount.ReadJsonAsync()).HasError("cost_account_id"));
        var lineErrors = await badLines.ReadJsonAsync();
        Assert.True(lineErrors.HasError("line_ids.0"));
        Assert.True(lineErrors.HasError("line_ids.1"));
        Assert.False(lineErrors.HasError("line_ids.2"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Competence_SetsAndClearsThePeriodOfALine()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvCompetence");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier);
        var path = $"{Root}/{invoice.Id}/lines/{invoice.LineIds[0]}/competence";

        using var set = await client.PutAtAsync(path, new { competence_start_date = "2026-01-01", competence_end_date = "2026-03-31" });
        using var cleared = await client.PutAtAsync(path, new { });
        var setData = (await set.ReadJsonAsync()).GetProperty("data");
        var clearedData = (await cleared.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, set.StatusCode);
        Assert.Equal("2026-01-01", setData.GetProperty("competence_start_date").GetString());
        Assert.Equal("2026-03-31", setData.GetProperty("competence_end_date").GetString());
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("competence_start_date").ValueKind);
    }

    [Fact]
    public async Task Competence_RefusesIncompleteReversedAndMistypedPeriodsAndUnknownRows()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvCompetenceRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier);
        var other = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "INV-OTHER" });
        var path = $"{Root}/{invoice.Id}/lines/{invoice.LineIds[0]}/competence";

        using var onlyStart = await client.PutAtAsync(path, new { competence_start_date = "2026-01-01" });
        using var onlyEnd = await client.PutAtAsync(path, new { competence_end_date = "2026-01-01" });
        using var reversed = await client.PutAtAsync(path, new { competence_start_date = "2026-03-01", competence_end_date = "2026-01-01" });
        using var typed = await client.PutAtAsync(path, new { competence_start_date = "soon", competence_end_date = 4 });
        using var foreignLine = await client.PutAtAsync($"{Root}/{invoice.Id}/lines/{other.LineIds[0]}/competence", new { });
        using var missingInvoice = await client.PutAtAsync($"{Root}/{Guid.CreateVersion7()}/lines/{invoice.LineIds[0]}/competence", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, onlyStart.StatusCode);
        Assert.True((await onlyStart.ReadJsonAsync()).HasError("competence_end_date"));
        Assert.True((await onlyEnd.ReadJsonAsync()).HasError("competence_start_date"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("competence_end_date"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("competence_start_date"));
        Assert.True(typedBody.HasError("competence_end_date"));
        Assert.Equal(HttpStatusCode.NotFound, foreignLine.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingInvoice.StatusCode);
    }

    [Fact]
    public async Task MarkPaid_RecordsThePaymentOfTheOpenBalance()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvPaid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var unpaid = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "P-1" });
        var partial = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "P-2", Paid = 50m });

        // The paid total of a document is the sum of its payments
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var earlier = new SupplierPayment(partial.Id, 50m, new DateOnly(2026, 3, 10), SupplierPayment.PaymentType);
            earlier.AssignTenant(world.Tenant);
            _ = ctx.Set<SupplierPayment>().Add(earlier);
            return await ctx.SaveChangesAsync();
        });

        using var full = await client.PostAtAsync($"{Root}/{unpaid.Id}/mark-paid");
        using var rest = await client.PostAtAsync($"{Root}/{partial.Id}/mark-paid");
        var fullData = (await full.ReadJsonAsync()).GetProperty("data");
        var restData = (await rest.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, full.StatusCode);
        Assert.Equal("paid", fullData.GetProperty("payment_status").GetString());
        Assert.Equal(122m, fullData.GetProperty("total_paid").AsDecimal());
        Assert.Equal("paid", restData.GetProperty("payment_status").GetString());
        Assert.Equal(122m, restData.GetProperty("total_paid").AsDecimal());
    }

    [Fact]
    public async Task MarkPaid_WithNothingOpen_JustFlagsTheDocumentPaid()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvPaidZero");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var zero = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "Z-1", Net = 0m });

        using var response = await client.PostAtAsync($"{Root}/{zero.Id}/mark-paid");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("paid", (await response.ReadJsonAsync()).GetProperty("data").GetProperty("payment_status").GetString());
    }

    [Fact]
    public async Task MarkPaid_RefusesCreditNotesPaidBlockedAndMissingDocuments()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvPaidRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var creditNote = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "C-1", DocumentType = "TD04" });
        var paid = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "C-2", Paid = 122m });
        var blocked = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "C-3", ApprovalStatus = "pending" });

        using var credit = await client.PostAtAsync($"{Root}/{creditNote.Id}/mark-paid");
        using var already = await client.PostAtAsync($"{Root}/{paid.Id}/mark-paid");
        using var gated = await client.PostAtAsync($"{Root}/{blocked.Id}/mark-paid");
        using var missing = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/mark-paid");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, credit.StatusCode);
        Assert.True((await credit.ReadJsonAsync()).HasError("invoice"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, already.StatusCode);
        Assert.True((await already.ReadJsonAsync()).HasError("invoice"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, gated.StatusCode);
        Assert.True((await gated.ReadJsonAsync()).HasError("invoice"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task TreasuryAndLedgerGates_ApplyToTheirWriteEndpoints()
    {
        var world = await factory.SeedPurchasesWorldAsync("SupInvGates");
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier);
        using var noTreasury = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var noLedger = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);

        using var markPaid = await noTreasury.PostAtAsync($"{Root}/{invoice.Id}/mark-paid");
        using var costAccount = await noLedger.PutAtAsync($"{Root}/{invoice.Id}/cost-account", new { cost_account_id = Guid.CreateVersion7() });
        using var competence = await noLedger.PutAtAsync($"{Root}/{invoice.Id}/lines/{invoice.LineIds[0]}/competence", new { });
        using var showWithoutTreasury = await noTreasury.GetAtAsync($"{Root}/{invoice.Id}");
        using var showWithoutLedger = await noLedger.GetAtAsync($"{Root}/{invoice.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, markPaid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, costAccount.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, competence.StatusCode);
        Assert.Equal(HttpStatusCode.OK, showWithoutTreasury.StatusCode);
        Assert.Equal(HttpStatusCode.OK, showWithoutLedger.StatusCode);
    }
}
