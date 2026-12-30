// <copyright file="TreasuryPaymentBatchesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The payment batches: the creation, the approval by a second person, the export of the pain.001 file, the outcome (manual
/// confirmation and pain.002 report), the cancellation, the batch an approved payment proposal creates, the cash forecast of the batches,
/// and the refusals.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed partial class TreasuryPaymentBatchesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Batches = "/api/v1/treasury/payment-batches";
    private const string Accounts = "/api/v1/treasury/bank-accounts";
    private const string Proposals = "/api/v1/treasury/payment-proposals";
    private const string Forecasts = "/api/v1/treasury/cash-forecasts";
    private const string SupplierIban = "IT60X0542811101000000123456";
    private const string SecondIban = "DE89370400440532013000";
    private const string BankIban = "CH9300762011623852957";

    private static DateOnly Now => DateOnly.FromDateTime(DateTime.UtcNow);

    [GeneratedRegex("<MsgId>(?<value>[^<]+)</MsgId>", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MessageIdPattern { get; }

    [GeneratedRegex("<EndToEndId>(?<value>[^<]+)</EndToEndId>", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex EndToEndPattern { get; }

    [Fact]
    public async Task Create_StoresTheBatch_AndListsShowsAndDownloadsIt()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrBatchCreate");
        var supplier = await factory.AddBankedSupplierAsync(world.Tenant, "Banked", SupplierIban);
        var invoice = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "B-1", Now.AddDays(-5), Now.AddDays(5));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client);
        var reference = "REF-" + Guid.NewGuid().ToString("N")[..8];

        using var created = await client.PostAsJsonAsync(Batches, new
        {
            bank_account_id = bank,
            batch_reference = reference,
            payment_method = "swiss_qr_pain001",
            execution_date = Now.AddDays(3).Day(),
            currency = "EUR",
            lines = new object[]
            {
                new { recipient_name = "Banked", recipient_iban = SupplierIban, amount = 122m, invoice_id = invoice, remittance_reference = "Invoice B-1" },
                new { recipient_name = "Rent", recipient_iban = SecondIban, recipient_bic = "COBADEFFXXX", amount = 50.5m, currency = "EUR" },
            },
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.Id();
        using var plain = await client.PostAsJsonAsync(Batches, new { bank_account_id = bank, lines = new[] { new { recipient_name = "Solo", recipient_iban = SupplierIban, amount = 10m } } });
        var plainData = (await plain.ReadJsonAsync()).GetProperty("data");
        using var shown = await client.GetAtAsync($"{Batches}/{id}");
        using var list = await client.GetAtAsync(Batches);
        using var drafts = await client.GetAtAsync(Batches + "?status=draft");
        using var approved = await client.GetAtAsync(Batches + "?status=approved&bank_account_id=" + bank);
        using var values = await client.GetAtAsync(Batches + "?grid_values=status");
        using var badStatus = await client.GetAtAsync(Batches + "?status=gone");
        using var badAccount = await client.GetAtAsync(Batches + "?bank_account_id=nope");
        using var xml = await client.GetAtAsync($"{Batches}/{id}/download-xml");
        using var unknown = await client.GetAtAsync($"{Batches}/{Guid.NewGuid()}");
        using var unknownXml = await client.GetAtAsync($"{Batches}/{Guid.NewGuid()}/download-xml");
        var lines = data.GetProperty("lines").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal((reference, "draft", "swiss_qr_pain001", 2, 172.5m, "EUR"), (data.GetProperty("batch_reference").GetString(), data.GetProperty("status").GetString(), data.GetProperty("payment_method").GetString(), data.GetProperty("item_count").GetInt32(), data.GetProperty("total_amount").AsDecimal(), data.GetProperty("currency").GetString()));
        Assert.Equal(2, lines.Count);
        Assert.Equal(("Banked", "pending", 1), (lines[0].GetProperty("recipient_name").GetString(), lines[0].GetProperty("status").GetString(), lines[0].GetProperty("line_number").GetInt32()));
        Assert.Equal("COBADEFFXXX", lines[1].GetProperty("recipient_bic").GetString());
        Assert.StartsWith("PAY-", plainData.GetProperty("batch_reference").GetString(), StringComparison.Ordinal);
        Assert.Equal("sepa_credit_transfer", plainData.GetProperty("payment_method").GetString());
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines").GetArrayLength());
        Assert.Equal(2, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await drafts.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Empty((await approved.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badAccount.StatusCode);
        Assert.Equal(HttpStatusCode.OK, xml.StatusCode);
        Assert.Equal("application/xml", xml.Content.Headers.ContentType?.MediaType);
        Assert.Contains("<EndToEndId>", await xml.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownXml.StatusCode);
    }

    [Fact]
    public async Task Workflow_NeedsASecondPerson_AndTheConfirmationSettlesTheInvoice()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrBatchFlow");
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"batch-approver-{Guid.NewGuid():N}@api.test");
        var supplier = await factory.AddBankedSupplierAsync(world.Tenant, "Banked", SupplierIban);
        var invoice = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "FLOW-1", Now.AddDays(-5), Now.AddDays(5));
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author);
        var batch = await CreateBatchAsync(author, bank, invoice);

        using var early = await author.PostAsJsonAsync($"{Batches}/{batch}/export", new { });
        using var earlyConfirm = await author.PostAsJsonAsync($"{Batches}/{batch}/confirm", new { });
        using var notPending = await author.PostAsJsonAsync($"{Batches}/{batch}/approve", new { });
        using var submitted = await author.PostAsync($"{Batches}/{batch}/submit-approval", content: null);
        using var submittedTwice = await author.PostAsync($"{Batches}/{batch}/submit-approval", content: null);
        using var self = await author.PostAsJsonAsync($"{Batches}/{batch}/approve", new { });
        using var approved = await approver.PostAsJsonAsync($"{Batches}/{batch}/approve", new { });
        using var exported = await author.PostAsJsonAsync($"{Batches}/{batch}/export", new { protocol = "manual_upload" });
        using var exportedTwice = await author.PostAsJsonAsync($"{Batches}/{batch}/execute", new { });
        var afterExport = await InvoiceAsync(invoice);
        using var confirmed = await author.PostAsJsonAsync($"{Batches}/{batch}/confirm", new { bank_reference = "BANK-1", value_date = Now.Day() });
        using var confirmedTwice = await author.PostAsJsonAsync($"{Batches}/{batch}/confirm", new { });
        using var cancelSettled = await author.PostAsJsonAsync($"{Batches}/{batch}/cancel", new { });
        using var shown = await author.GetAtAsync($"{Batches}/{batch}");
        var afterConfirm = await InvoiceAsync(invoice);
        var balance = await BalanceAsync(bank);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        (await early.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyConfirm.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notPending.StatusCode);
        Assert.Equal("pending_approval", (await submitted.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submittedTwice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        (await self.ReadJsonAsync()).AssertErrors("approver");
        Assert.Equal("approved", (await approved.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var export = (await exported.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
        Assert.Equal("exported", export.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, export.GetProperty("execution_id").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exportedTwice.StatusCode);
        Assert.Equal(0m, afterExport.TotalPaid);
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        Assert.Equal("executed", (await confirmed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, confirmedTwice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelSettled.StatusCode);
        Assert.Equal("executed", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0].GetProperty("status").GetString());
        Assert.Equal(122m, afterConfirm.TotalPaid);
        Assert.Equal(-122m, balance);
    }

    [Fact]
    public async Task Pain002_ExecutesTheAcceptedPayments_AndClosesTheRejectedOnes()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrBatchPain002");
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"pain-approver-{Guid.NewGuid():N}@api.test");
        var supplier = await factory.AddBankedSupplierAsync(world.Tenant, "Banked", SupplierIban);
        var first = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "P2-1", Now.AddDays(-5), Now.AddDays(5));
        var second = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "P2-2", Now.AddDays(-5), Now.AddDays(5));
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author);
        var batch = await CreateBatchAsync(author, bank, first, second);
        var other = await CreateBatchAsync(author, bank);
        await ApproveAndExportAsync(author, approver, batch);
        await ApproveAndExportAsync(author, approver, other);
        var file = await DownloadAsync(author, batch);
        var message = MessageIdOf(file);
        var ids = EndToEndIdsOf(file);

        using var noXml = await author.PostAsJsonAsync($"{Batches}/{batch}/pain002", new { });
        using var wrongMessage = await author.PostAsJsonAsync($"{Batches}/{other}/pain002", new { xml = Report(message, "PART", (ids[0], "ACCP", null)) });
        using var unknownBatch = await author.PostAsJsonAsync($"{Batches}/{Guid.NewGuid()}/pain002", new { xml = Report(message, "PART", (ids[0], "ACCP", null)) });
        using var broken = await author.PostAsJsonAsync($"{Batches}/{batch}/pain002", new { xml = "<broken" });
        using var applied = await author.PostAsJsonAsync($"{Batches}/{batch}/pain002", new { xml = Report(message, "PART", (ids[0], "ACCP", null), (ids[1], "RJCT", "AC04")) });
        using var again = await author.PostAsJsonAsync($"{Batches}/{batch}/pain002", new { xml = Report(message, "ACCP", (ids[0], "ACCP", null)) });
        var data = (await applied.ReadJsonAsync()).GetProperty("data");
        var statuses = data.GetProperty("lines").EnumerateArray().Select(l => (l.GetProperty("status").GetString(), l.GetProperty("error_code").GetString())).ToList();
        var paidFirst = await InvoiceAsync(first);
        var paidSecond = await InvoiceAsync(second);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noXml.StatusCode);
        (await noXml.ReadJsonAsync()).AssertErrors("xml");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongMessage.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownBatch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, broken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
        Assert.Equal("partially_executed", data.GetProperty("status").GetString());
        Assert.Contains(("executed", null), statuses);
        Assert.Contains(("rejected", "AC04"), statuses);
        Assert.Equal(122m, paidFirst.TotalPaid);
        Assert.Equal(0m, paidSecond.TotalPaid);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
    }

    [Fact]
    public async Task Pain002_FallsBackToTheGroupStatus_WhenTheReportNamesNoPayment()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrBatchPain002Group");
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"group-approver-{Guid.NewGuid():N}@api.test");
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author);
        var accepted = await CreateBatchAsync(author, bank);
        var rejected = await CreateBatchAsync(author, bank);
        var waiting = await CreateBatchAsync(author, bank);
        await ApproveAndExportAsync(author, approver, accepted);
        await ApproveAndExportAsync(author, approver, rejected);
        await ApproveAndExportAsync(author, approver, waiting);

        using var all = await author.PostAsJsonAsync($"{Batches}/{accepted}/pain002", new { xml = Report(MessageIdOf(await DownloadAsync(author, accepted)), "ACCP") });
        using var none = await author.PostAsJsonAsync($"{Batches}/{rejected}/pain002", new { xml = Report(MessageIdOf(await DownloadAsync(author, rejected)), "RJCT") });
        using var pending = await author.PostAsJsonAsync($"{Batches}/{waiting}/pain002", new { xml = Report(MessageIdOf(await DownloadAsync(author, waiting)), "PDNG") });

        Assert.Equal("executed", (await all.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("rejected", (await none.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("exported", (await pending.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Cancel_ClosesTheDraft_AndRibaBatchesAreKeptOutOfTheCreditTransferRoutes()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrBatchCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client);
        var draft = await CreateBatchAsync(client, bank);
        var riba = await CreateBatchAsync(client, bank, method: "riba");

        using var cancelled = await client.PostAsJsonAsync($"{Batches}/{draft}/cancel", new { reason = "Wrong supplier" });
        using var noBody = await client.PostAsync($"{Batches}/{riba}/cancel", content: null);
        using var longReason = await client.PostAsJsonAsync($"{Batches}/{draft}/cancel", new { reason = new string('r', 501) });
        using var unknown = await client.PostAsJsonAsync($"{Batches}/{Guid.NewGuid()}/cancel", new { });
        var ribaAgain = await CreateBatchAsync(client, bank, method: "riba");
        _ = await client.PostAsync($"{Batches}/{ribaAgain}/submit-approval", content: null);
        using var ribaConfirm = await client.PostAsJsonAsync($"{Batches}/{ribaAgain}/confirm", new { bank_reference = "BANK-1" });
        using var ribaExport = await client.PostAsJsonAsync($"{Batches}/{ribaAgain}/export", new { });

        var data = (await cancelled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("rejected", "cancelled"), (data.GetProperty("status").GetString(), data.GetProperty("lines")[0].GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.OK, noBody.StatusCode);
        (await longReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ribaConfirm.StatusCode);
        (await ribaConfirm.ReadJsonAsync()).AssertErrors("payment_method");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ribaExport.StatusCode);
    }

    [Fact]
    public async Task Create_RefusesInvalidForms_UnclearedInvoices_AndTheGuards()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrBatchBad");
        var other = await factory.SeedItalianPurchasesWorldAsync("TrBatchOther");
        var supplier = await factory.AddBankedSupplierAsync(world.Tenant, "Banked", SupplierIban);
        var blocked = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "BAD-1", Now.AddDays(-5), Now.AddDays(5));
        await factory.BlockInvoiceAsync(blocked);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var bank = await OpenBankAsync(client);
        var closed = await OpenBankAsync(client, SecondIban);
        using var close = await client.PutAsJsonAsync($"{Accounts}/{closed}", new { is_active = false });
        var mine = await CreateBatchAsync(client, bank);
        var line = new { recipient_name = "Solo", recipient_iban = SupplierIban, amount = 10m };

        using var empty = await client.PostAsJsonAsync(Batches, new { });
        using var noLines = await client.PostAsJsonAsync(Batches, new { bank_account_id = bank, lines = Array.Empty<object>() });
        using var invalid = await client.PostAsJsonAsync(Batches, new { bank_account_id = bank, batch_reference = new string('b', 61), payment_method = "cheque", currency = "EURO", lines = new object[] { new { recipient_name = string.Empty, recipient_iban = "IT00", amount = 0m, currency = "E", recipient_bic = new string('b', 12), remittance_reference = new string('r', 200) }, new { recipient_name = "X", recipient_iban = new string('A', 50), amount = 1m } } });
        using var wrongType = await client.PostAsJsonAsync(Batches, new { bank_account_id = 5, batch_reference = 1, execution_date = true, lines = new object[] { new { recipient_name = 1, amount = "x", invoice_id = "nope" }, "text" } });
        using var uncleared = await client.PostAsJsonAsync(Batches, new { bank_account_id = bank, lines = new object[] { new { recipient_name = "Banked", recipient_iban = SupplierIban, amount = 122m, invoice_id = blocked } } });
        using var onClosed = await client.PostAsJsonAsync(Batches, new { bank_account_id = closed, lines = new[] { line } });
        using var unknownAccount = await client.PostAsJsonAsync(Batches, new { bank_account_id = Guid.NewGuid(), lines = new[] { line } });
        using var taken = await client.PostAsJsonAsync(Batches, new { bank_account_id = bank, batch_reference = await ReferenceOfAsync(client, mine), lines = new[] { line } });
        using var crossShow = await foreign.GetAtAsync($"{Batches}/{mine}");
        using var crossSubmit = await foreign.PostAsync($"{Batches}/{mine}/submit-approval", content: null);
        using var crossList = await foreign.GetAtAsync(Batches);
        using var deniedList = await denied.GetAtAsync(Batches);
        using var readerWrite = await reader.PostAsJsonAsync(Batches, new { bank_account_id = bank, lines = new[] { line } });
        using var readerList = await reader.GetAtAsync(Batches);

        (await empty.ReadJsonAsync()).AssertErrors("bank_account_id", "lines");
        (await noLines.ReadJsonAsync()).AssertErrors("lines");
        (await invalid.ReadJsonAsync()).AssertErrors("batch_reference", "payment_method", "currency", "lines.0.recipient_name", "lines.0.recipient_iban", "lines.0.amount", "lines.0.currency", "lines.0.recipient_bic", "lines.0.remittance_reference", "lines.1.recipient_iban");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, uncleared.StatusCode);
        (await uncleared.ReadJsonAsync()).AssertErrors("lines");
        Assert.Equal(HttpStatusCode.NotFound, onClosed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownAccount.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("batch_reference");
        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossSubmit.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
    }

    [Fact]
    public async Task Proposal_ApprovalCreatesAnApprovedBatch_AndTheConfirmationTakesTheDiscount()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrBatchProposal");
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"prop-approver-{Guid.NewGuid():N}@api.test");
        var term = await factory.AddDiscountTermAsync(world.Tenant, "D2-30", 2m, 30);
        var supplier = await factory.AddBankedSupplierAsync(world.Tenant, "Discounting", SupplierIban, term);
        var invoice = await factory.AddOpenInvoiceAsync(world.Tenant, supplier, "PB-1", Now.AddDays(-5), Now.AddDays(60));
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author);
        using var proposed = await author.PostAsJsonAsync(Proposals, new { bank_account_id = bank, execution_date = Now.Day(), due_until = Now.AddDays(1).Day(), format = "iso_pain_001_ch" });
        var proposal = (await proposed.ReadJsonAsync()).GetProperty("data").Id();

        using var approved = await approver.PostAsJsonAsync($"{Proposals}/{proposal}/approve", new { });
        var batch = (await approved.ReadJsonAsync()).GetProperty("data").GetProperty("payment_batch_id").GetString()!;
        using var shown = await author.GetAtAsync($"{Batches}/{batch}");
        using var forecast = await author.PostAsJsonAsync(Forecasts + "/generate", new { });
        var forecastId = (await forecast.ReadJsonAsync()).GetProperty("data").Id();
        using var forecastShown = await author.GetAtAsync($"{Forecasts}/{forecastId}");
        using var exported = await author.PostAsJsonAsync($"{Batches}/{batch}/export", new { });
        using var confirmed = await author.PostAsJsonAsync($"{Batches}/{batch}/confirm", new { bank_reference = "BANK-CH-1" });
        var paid = await InvoiceAsync(invoice);
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        var forecastLines = (await forecastShown.ReadJsonAsync()).GetProperty("data").GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("source_reference").GetString()).ToList();

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.False(string.IsNullOrEmpty(batch));
        Assert.Equal(("approved", "swiss_qr_pain001", 119.56m, 1), (data.GetProperty("status").GetString(), data.GetProperty("payment_method").GetString(), data.GetProperty("total_amount").AsDecimal(), data.GetProperty("item_count").GetInt32()));
        Assert.Contains(forecastLines, r => r!.StartsWith("BATCH-", StringComparison.Ordinal));
        Assert.DoesNotContain(forecastLines, r => r!.StartsWith("AP-", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        Assert.Equal(122m, paid.TotalPaid);
    }

    private static string MessageIdOf(string xml) => MessageIdPattern.Match(xml).Groups["value"].Value;

    private static List<string> EndToEndIdsOf(string xml) => [.. EndToEndPattern.Matches(xml).Select(m => m.Groups["value"].Value)];

    private static string Report(string message, string group, params (string EndToEnd, string Status, string? Reason)[] payments)
    {
        var rows = string.Concat(payments.Select(p => $"<TxInfAndSts><OrgnlEndToEndId>{p.EndToEnd}</OrgnlEndToEndId><TxSts>{p.Status}</TxSts>{(p.Reason is null ? string.Empty : $"<StsRsnInf><Rsn><Cd>{p.Reason}</Cd></Rsn></StsRsnInf>")}</TxInfAndSts>"));
        return "<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:pain.002.001.03\"><CstmrPmtStsRpt><GrpHdr><MsgId>STS-" + Guid.NewGuid().ToString("N")[..8] + "</MsgId></GrpHdr>"
            + $"<OrgnlGrpInfAndSts><OrgnlMsgId>{message}</OrgnlMsgId><GrpSts>{group}</GrpSts></OrgnlGrpInfAndSts>"
            + $"<OrgnlPmtInfAndSts>{rows}</OrgnlPmtInfAndSts></CstmrPmtStsRpt></Document>";
    }

    private static async Task<string> OpenBankAsync(HttpClient client, string iban = BankIban)
    {
        using var response = await client.PostAsJsonAsync(Accounts, new { bank_name = "Bank " + iban[..4], iban, currency = "EUR" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string> CreateBatchAsync(HttpClient client, string bank, Guid? first = null, Guid? second = null, string? method = null)
    {
        var lines = new List<object>();
        if (first is not null)
        {
            lines.Add(new { recipient_name = "Banked", recipient_iban = SupplierIban, amount = 122m, invoice_id = first });
        }

        if (second is not null)
        {
            lines.Add(new { recipient_name = "Banked", recipient_iban = SupplierIban, amount = 122m, invoice_id = second });
        }

        if (lines.Count == 0)
        {
            lines.Add(new { recipient_name = "Free", recipient_iban = SecondIban, amount = 25m });
        }

        using var response = await client.PostAsJsonAsync(Batches, new { bank_account_id = bank, payment_method = method, execution_date = Now.Day(), lines });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task ApproveAndExportAsync(HttpClient author, HttpClient approver, string batch)
    {
        using var submitted = await author.PostAsync($"{Batches}/{batch}/submit-approval", content: null);
        using var approved = await approver.PostAsJsonAsync($"{Batches}/{batch}/approve", new { });
        using var exported = await author.PostAsJsonAsync($"{Batches}/{batch}/export", new { });
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
    }

    private static async Task<string> DownloadAsync(HttpClient client, string batch)
    {
        using var response = await client.GetAtAsync($"{Batches}/{batch}/download-xml");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync();
    }

    private static async Task<string> ReferenceOfAsync(HttpClient client, string batch)
    {
        using var response = await client.GetAtAsync($"{Batches}/{batch}");
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("batch_reference").GetString()!;
    }

    private Task<PassiveInvoice> InvoiceAsync(Guid id) =>
        factory.InGlobalScopeAsync(ctx => ctx.PassiveInvoices.IgnoreQueryFilters().AsNoTracking().SingleAsync(i => i.Id == id));

    private Task<decimal> BalanceAsync(string bank)
    {
        var id = Guid.Parse(bank);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.Set<BankAccount>().IgnoreQueryFilters().AsNoTracking().SingleAsync(a => a.Id == id)).CurrentBalance);
    }
}
