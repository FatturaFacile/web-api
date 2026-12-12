// <copyright file="TreasuryPaymentProposalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The payment proposals: the invoices they select and leave out, the early payment discounts, the approval by a second person, the
/// rejection, and the refusals.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryPaymentProposalsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Proposals = "/api/v1/treasury/payment-proposals";
    private const string Accounts = "/api/v1/treasury/bank-accounts";
    private const string SupplierIban = "IT60X0542811101000000123456";
    private const string BankIban = "CH9300762011623852957";

    private static DateOnly Now => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Propose_SelectsTheDueInvoices_AndReportsTheOnesLeftOut()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPropSelect");
        var paid = await factory.AddBankedSupplierAsync(world.Tenant, "Banked", SupplierIban);
        var noIban = await factory.AddBankedSupplierAsync(world.Tenant, "No IBAN", null);
        var qrOnly = await factory.AddBankedSupplierAsync(world.Tenant, "Qr", null);
        var due = await factory.AddOpenInvoiceAsync(world.Tenant, paid, "DUE-1", Now.AddDays(-20), Now.AddDays(10));
        _ = await factory.AddOpenInvoiceAsync(world.Tenant, paid, "LATE-1", Now.AddDays(-20), Now.AddDays(90));
        _ = await factory.AddOpenInvoiceAsync(world.Tenant, paid, "CN-1", Now.AddDays(-20), Now.AddDays(5), documentType: "TD04");
        _ = await factory.AddOpenInvoiceAsync(world.Tenant, paid, "PAID-1", Now.AddDays(-20), Now.AddDays(5), paid: 122m);
        _ = await factory.AddOpenInvoiceAsync(world.Tenant, paid, "USD-1", Now.AddDays(-20), Now.AddDays(5), currency: "USD");
        var blocked = await factory.AddOpenInvoiceAsync(world.Tenant, paid, "BLOCK-1", Now.AddDays(-20), Now.AddDays(5));
        await factory.BlockInvoiceAsync(blocked);
        _ = await factory.AddOpenInvoiceAsync(world.Tenant, noIban, "NOIBAN-1", Now.AddDays(-20), Now.AddDays(5));
        var qr = await factory.AddOpenInvoiceAsync(world.Tenant, qrOnly, "QR-1", Now.AddDays(-20), Now.AddDays(6), qrPayload: "SPC\r\n0200\r\n1\r\nCH93 0076 2011 6238 5295 7\r\nS");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client);

        using var created = await client.PostAsJsonAsync(Proposals, Body(bank, Now.AddDays(30), "sepa_pain_001_it"));
        var json = await created.ReadJsonAsync();
        var data = json.GetProperty("data");
        var excluded = json.GetProperty("meta").GetProperty("excluded");
        using var again = await client.PostAsJsonAsync(Proposals, Body(bank, Now.AddDays(30), "sepa_pain_001_it"));
        using var shown = await client.GetAtAsync($"{Proposals}/{data.Id()}");
        using var list = await client.GetAtAsync(Proposals);
        using var drafts = await client.GetAtAsync(Proposals + "?status=draft");
        using var converted = await client.GetAtAsync(Proposals + "?status=converted");
        using var values = await client.GetAtAsync(Proposals + "?grid_values=status");
        using var badStatus = await client.GetAtAsync(Proposals + "?status=gone");
        using var unknown = await client.GetAtAsync($"{Proposals}/{Guid.NewGuid()}");
        var lines = data.GetProperty("lines").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("draft", 2, 244m, 0m, "EUR", "sepa_pain_001_it"), (data.GetProperty("status").GetString(), data.GetProperty("item_count").GetInt32(), data.GetProperty("total_amount").AsDecimal(), data.GetProperty("total_discount").AsDecimal(), data.GetProperty("currency").GetString(), data.GetProperty("format").GetString()));
        Assert.StartsWith("PP-" + Now.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture), data.GetProperty("proposal_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(2, lines.Count);
        Assert.All(lines, l => Assert.Equal("due", l.GetProperty("selection_reason").GetString()));
        Assert.Contains(due.ToString(), lines.Select(l => l.GetProperty("passive_invoice_id").GetString()));
        Assert.Contains(qr.ToString(), lines.Select(l => l.GetProperty("passive_invoice_id").GetString()));
        Assert.Equal(("NOIBAN-1", "supplier_without_iban"), (excluded[0].GetProperty("invoice_number").GetString(), excluded[0].GetProperty("reason").GetString()));
        Assert.Equal(1, excluded.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        (await again.ReadJsonAsync()).AssertErrors("due_until");
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines").GetArrayLength());
        var listed = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();
        Assert.False(listed.TryGetProperty("lines", out var listedLines) && listedLines.ValueKind != JsonValueKind.Null);
        Assert.Single((await drafts.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await converted.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Propose_TakesTheEarlyPaymentDiscount_WhenItIsStillOpen()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPropDiscount");
        var term = await factory.AddDiscountTermAsync(world.Tenant, "D2-30", 2m, 30);
        var supplier = await factory.AddBankedSupplierAsync(world.Tenant, "Discounting", SupplierIban, term);
        var partial = await factory.AddBankedSupplierAsync(world.Tenant, "Partial", SupplierIban, term);
        var invoice = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "DISC-1", Now.AddDays(-5), Now.AddDays(60));
        _ = await factory.AddOpenInvoiceAsync(world.Tenant, partial, "DISC-2", Now.AddDays(-5), Now.AddDays(60), paid: 22m);
        _ = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "DISC-3", Now.AddDays(-60), Now.AddDays(60));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client);

        using var without = await client.PostAsJsonAsync(Proposals, new { bank_account_id = bank, execution_date = Now.Day(), due_until = Now.AddDays(1).Day(), include_discounts = false, format = "iso_pain_001_ch" });
        using var created = await client.PostAsJsonAsync(Proposals, new { bank_account_id = bank, execution_date = Now.Day(), due_until = Now.AddDays(1).Day(), format = "iso_pain_001_ch", supplier_ids = new[] { supplier.ToString() } });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var line = data.GetProperty("lines").EnumerateArray().Single();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, without.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal((2.44m, 119.56m, true), (data.GetProperty("total_discount").AsDecimal(), data.GetProperty("total_amount").AsDecimal(), data.GetProperty("include_discounts").GetBoolean()));
        Assert.Equal(("discount", invoice.ToString(), 122m, 2.44m, 119.56m), (line.GetProperty("selection_reason").GetString(), line.GetProperty("passive_invoice_id").GetString(), line.GetProperty("open_amount").AsDecimal(), line.GetProperty("discount_amount").AsDecimal(), line.GetProperty("amount").AsDecimal()));
        Assert.Equal(Now.AddDays(25).Day(), line.GetProperty("discount_deadline").GetString());
    }

    [Fact]
    public async Task Approve_NeedsASecondPerson_AndRevalidatesTheInvoices()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPropApprove");
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"approver-{Guid.NewGuid():N}@api.test");
        var supplier = await factory.AddBankedSupplierAsync(world.Tenant, "Banked", SupplierIban);
        _ = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "APR-1", Now.AddDays(-10), Now.AddDays(5));
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author);
        var proposal = await ProposeAsync(author, bank);

        using var self = await author.PostAsJsonAsync($"{Proposals}/{proposal}/approve", new { });
        using var approved = await approver.PostAsJsonAsync($"{Proposals}/{proposal}/approve", new { });
        using var twice = await approver.PostAsJsonAsync($"{Proposals}/{proposal}/approve", new { });
        using var rejectApproved = await approver.PostAsJsonAsync($"{Proposals}/{proposal}/reject", new { reason = "Too late" });
        using var unknown = await approver.PostAsJsonAsync($"{Proposals}/{Guid.NewGuid()}/approve", new { });
        var data = (await approved.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        (await self.ReadJsonAsync()).AssertErrors("approver");
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("converted", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("payment_batch_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("approved_by").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        (await twice.ReadJsonAsync()).AssertErrors("proposal");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectApproved.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        var second = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "APR-2", Now.AddDays(-10), Now.AddDays(5));
        var changed = await ProposeAsync(author, bank, Now.AddDays(40));
        await factory.BlockInvoiceAsync(second);
        using var stale = await approver.PostAsJsonAsync($"{Proposals}/{changed}/approve", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stale.StatusCode);
    }

    [Fact]
    public async Task Approve_RefusesAnInvoiceThatLostItsIban_AndRejectFreesTheInvoices()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPropReject");
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"rejecter-{Guid.NewGuid():N}@api.test");
        var supplier = await factory.AddBankedSupplierAsync(world.Tenant, "Banked", SupplierIban);
        _ = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "REJ-1", Now.AddDays(-10), Now.AddDays(5));
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author);
        var proposal = await ProposeAsync(author, bank);

        using var noReason = await other.PostAsJsonAsync($"{Proposals}/{proposal}/reject", new { });
        using var longReason = await other.PostAsJsonAsync($"{Proposals}/{proposal}/reject", new { reason = new string('r', 1001) });
        using var rejected = await other.PostAsJsonAsync($"{Proposals}/{proposal}/reject", new { reason = "Not this week" });
        using var rejectedTwice = await other.PostAsJsonAsync($"{Proposals}/{proposal}/reject", new { reason = "Again" });
        using var approveRejected = await other.PostAsJsonAsync($"{Proposals}/{proposal}/approve", new { });
        using var unknown = await other.PostAsJsonAsync($"{Proposals}/{Guid.NewGuid()}/reject", new { reason = "x" });
        var again = await ProposeAsync(author, bank);
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");

        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        (await longReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(("rejected", "Not this week"), (data.GetProperty("status").GetString(), data.GetProperty("rejection_reason").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectedTwice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, approveRejected.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.NotEqual(proposal, again);
    }

    [Fact]
    public async Task Propose_RefusesInvalidFormsAndUnknownAccounts_AndTheModuleGuardsIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPropBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var bank = await OpenBankAsync(client);
        var closed = await OpenBankAsync(client, "DE89370400440532013000");
        using var close = await client.PutAsJsonAsync($"{Accounts}/{closed}", new { is_active = false });
        var many = Enumerable.Range(0, 501).Select(_ => Guid.NewGuid().ToString()).ToArray();

        using var empty = await client.PostAsJsonAsync(Proposals, new { });
        using var invalid = await client.PostAsJsonAsync(Proposals, new { bank_account_id = Guid.NewGuid(), execution_date = Now.AddDays(-1).Day(), due_until = Now.Day(), format = "zip", supplier_ids = new[] { "nope", Guid.NewGuid().ToString() } });
        using var tooMany = await client.PostAsJsonAsync(Proposals, new { bank_account_id = bank, execution_date = Now.Day(), due_until = Now.Day(), format = "sepa_pain_001_it", supplier_ids = many });
        using var wrongType = await client.PostAsJsonAsync(Proposals, new { bank_account_id = 5, execution_date = 1, due_until = true, format = 3, include_discounts = "maybe", supplier_ids = "x" });
        using var onClosed = await client.PostAsJsonAsync(Proposals, Body(closed, Now.AddDays(30), "sepa_pain_001_it"));
        using var noInvoices = await client.PostAsJsonAsync(Proposals, Body(bank, Now.AddDays(30), "sepa_pain_001_it"));
        using var deniedList = await denied.GetAtAsync(Proposals);
        using var readerWrite = await reader.PostAsJsonAsync(Proposals, Body(bank, Now.AddDays(30), "sepa_pain_001_it"));
        using var readerList = await reader.GetAtAsync(Proposals);

        (await empty.ReadJsonAsync()).AssertErrors("bank_account_id", "execution_date", "due_until", "format");
        (await invalid.ReadJsonAsync()).AssertErrors("bank_account_id", "execution_date", "format", "supplier_ids.0", "supplier_ids.1");
        (await tooMany.ReadJsonAsync()).AssertErrors("supplier_ids");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, onClosed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noInvoices.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
    }

    private static object Body(string bank, DateOnly dueUntil, string format) =>
        new { bank_account_id = bank, execution_date = Now.Day(), due_until = dueUntil.Day(), format };

    private static async Task<string> OpenBankAsync(HttpClient client, string iban = BankIban)
    {
        using var response = await client.PostAsJsonAsync(Accounts, new { bank_name = "Bank " + iban[..4], iban, currency = "EUR" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string> ProposeAsync(HttpClient client, string bank, DateOnly? dueUntil = null)
    {
        using var response = await client.PostAsJsonAsync(Proposals, Body(bank, dueUntil ?? Now.AddDays(30), "sepa_pain_001_it"));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }
}
