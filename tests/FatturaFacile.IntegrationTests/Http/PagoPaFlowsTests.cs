// <copyright file="PagoPaFlowsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Banking;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The flows of the settlement (FdR) of PagoPA and their reconciliation with the bank, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PagoPaFlowsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Flows = PagoPaSettlementTestSupport.Flows;
    private const string Receipts = PagoPaSettlementTestSupport.Receipts;
    private const string Reconciliation = PagoPaSettlementTestSupport.Reconciliation;
    private const string Positions = PagoPaTestSupport.Root + "/debt-positions";
    private const string BankingDebit = BankingVocabulary.Debit;

    /// <summary>The lines of a flow are matched with the positions by their payment identifier, and what does not match is told in the notes.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Import_MatchesTheLines()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaFlowImport");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var exact = await client.CreatePositionAsync(config);
        var wrong = await client.CreatePositionAsync(config, body => body["amount_cents"] = 1000);
        var plan = await client.CreatePositionAsync(config, body =>
        {
            body["amount_cents"] = 10000;
            body["installments"] = new object[]
            {
                new { amount_cents = 4000, due_date = "2026-07-31" },
                new { amount_cents = 6000, due_date = "2026-08-31" },
            };
        });
        var installment = plan.GetProperty("installments")[0];
        var json = PagoPaSettlementTestSupport.FlowJson(
            "F-1",
            12200 + 900 + 4000 + 300,
            (exact.GetProperty("iuv").GetString()!, 12200),
            (wrong.GetProperty("iuv").GetString()!, 900),
            (installment.GetProperty("iuv").GetString()!, 4000),
            ("NOBODYIUV01", 300));

        var flow = await client.ImportFlowAsync(config, json);
        var again = await client.ImportFlowAsync(config, json);
        using var shown = await client.GetAtAsync($"{Flows}/{flow.Id()}");
        using var listed = await client.GetAtAsync(Flows);

        Assert.Equal(flow.Id(), again.Id());
        Assert.Equal("F-1", flow.GetProperty("flow_id").GetString());
        Assert.Equal("2026-05-05", flow.GetProperty("flow_date").GetString());
        Assert.Equal("IUR-F-1", flow.GetProperty("iur").GetString());
        Assert.Equal("2026-05-06", flow.GetProperty("regulation_date").GetString());
        Assert.Equal("PSP1", flow.GetProperty("psp_id").GetString());
        Assert.Equal("Bank", flow.GetProperty("psp_name").GetString());
        Assert.Equal(4, flow.GetProperty("total_payments_count").GetInt32());
        Assert.Equal(17400, flow.GetProperty("total_amount_cents").GetInt64());
        Assert.Equal("discrepancy", flow.GetProperty("reconciliation_status").GetString());
        Assert.Equal(0, flow.GetProperty("discrepancy_cents").GetInt64());
        Assert.Equal(JsonValueKind.Null, flow.GetProperty("matched_bank_transaction_id").ValueKind);
        var notes = flow.GetProperty("discrepancy_notes").EnumerateArray().Select(n => n.GetString()).ToArray();
        Assert.Equal(2, notes.Length);
        Assert.Contains("matches no debt position", notes[1], StringComparison.Ordinal);
        var items = flow.GetProperty("items").EnumerateArray().ToDictionary(i => i.GetProperty("iuv").GetString()!, i => i);
        Assert.Equal("matched", items[exact.GetProperty("iuv").GetString()!].GetProperty("match_status").GetString());
        Assert.Equal(exact.Id(), items[exact.GetProperty("iuv").GetString()!].GetProperty("debt_position_id").GetString());
        Assert.Equal("amount_mismatch", items[wrong.GetProperty("iuv").GetString()!].GetProperty("match_status").GetString());
        var planned = items[installment.GetProperty("iuv").GetString()!];
        Assert.Equal("matched", planned.GetProperty("match_status").GetString());
        Assert.Equal(installment.GetProperty("id").GetString(), planned.GetProperty("installment_id").GetString());
        Assert.Equal(plan.Id(), planned.GetProperty("debt_position_id").GetString());
        var unmatched = items["NOBODYIUV01"];
        Assert.Equal("unmatched", unmatched.GetProperty("match_status").GetString());
        Assert.Equal(JsonValueKind.Null, unmatched.GetProperty("debt_position_id").ValueKind);
        Assert.Equal("0", unmatched.GetProperty("outcome_code").GetString());
        Assert.Equal(flow.Id(), (await shown.HubDataAsync()).Id());
        var row = Assert.Single((await listed.HubDataAsync()).EnumerateArray());
        Assert.Equal(flow.Id(), row.Id());
        Assert.Equal(JsonValueKind.Null, row.GetProperty("items").ValueKind);
    }

    /// <summary>A flow in XML, sent as a file, is imported, and what is not a flow is refused.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Import_ReadsFilesAndValidatesTheRequest()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaFlowFile");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        const string xml = "<FlussoRiversamento><identificativoFlusso>XML-1</identificativoFlusso><identificativoUnivocoRegolamento>IUR-XML</identificativoUnivocoRegolamento>"
            + "<numeroTotalePagamenti>1</numeroTotalePagamenti><importoTotalePagamenti>10.00</importoTotalePagamenti>"
            + "<datiSingoliPagamenti><identificativoUnivocoVersamento>IUVXML0001</identificativoUnivocoVersamento><singoloImportoPagato>10.00</singoloImportoPagato></datiSingoliPagamenti></FlussoRiversamento>";
        using var form = new MultipartFormDataContent
        {
            { new StringContent(config), "config_id" },
            { new StringContent(xml, Encoding.UTF8, "application/xml"), "file", "flow.xml" },
        };

        using var imported = await client.PostAsync(new Uri(Flows + "/import", UriKind.Relative), form);
        using var empty = await client.PostJsonAsync(Flows + "/import", new { });
        using var unknownConfig = await client.PostJsonAsync(Flows + "/import", new { config_id = Guid.NewGuid(), payload = "{}" });
        using var notAFlow = await client.PostJsonAsync(Flows + "/import", new { config_id = config, payload = /*lang=json,strict*/ """{"flow_id":"X"}""" });

        var flow = await imported.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal("XML-1", flow.GetProperty("flow_id").GetString());
        Assert.Equal(1000, flow.GetProperty("total_amount_cents").GetInt64());
        Assert.Equal("unmatched", Assert.Single(flow.GetProperty("items").EnumerateArray()).GetProperty("match_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("config_id"));
        Assert.True((await unknownConfig.ReadJsonAsync()).HasError("config_id"));
        Assert.True((await notAFlow.ReadJsonAsync()).HasError("payload"));
    }

    /// <summary>The credit of the bank that agrees with the flow closes it, and the receipts and the debt positions it settles with it.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Reconcile_ClosesAFlowWithTheCreditOfItsAmount()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaFlowReconcile");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var position = await client.CreatePositionAsync(config);
        var iuv = position.GetProperty("iuv").GetString()!;
        using var receipt = await client.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, iuv, 12200));
        _ = await receipt.HubDataAsync(HttpStatusCode.Created);
        var flow = await client.ImportFlowAsync(config, PagoPaSettlementTestSupport.FlowJson("F-2", 12200, (iuv, 12200)));
        var credit = await factory.AddBankCreditAsync(world.Tenant, 122.00m, reference: "Riversamento IUR-F-2");
        _ = await factory.AddBankCreditAsync(world.Tenant, 55m);
        _ = await factory.AddBankCreditAsync(world.Tenant, 122.00m, BankingDebit);

        using var reconciled = await client.PostJsonAsync($"{Flows}/{flow.Id()}/reconcile", new { });
        using var again = await client.PostJsonAsync($"{Flows}/{flow.Id()}/reconcile", new { });
        using var shownPosition = await client.GetAtAsync($"{Positions}/{position.Id()}");
        using var receipts = await client.GetAtAsync(Receipts);

        var data = await reconciled.HubDataAsync();
        Assert.Equal("reconciled_ledger", data.GetProperty("reconciliation_status").GetString());
        Assert.Equal(credit.ToString(), data.GetProperty("matched_bank_transaction_id").GetString());
        Assert.Equal(0, data.GetProperty("discrepancy_cents").GetInt64());
        Assert.Equal(0, data.GetProperty("discrepancy_notes").GetArrayLength());
        Assert.Equal(credit.ToString(), (await again.HubDataAsync()).GetProperty("matched_bank_transaction_id").GetString());
        Assert.Equal("reconciled_fdr", (await shownPosition.HubDataAsync()).GetProperty("payment_status").GetString());
        Assert.Equal("reconciled", Assert.Single((await receipts.HubDataAsync()).EnumerateArray()).GetProperty("reconciliation_status").GetString());
        var line = await factory.ReadBankLineAsync(credit);
        Assert.True(line.Reconciled);
        Assert.Equal(Guid.Parse(flow.Id()), line.MatchedDocumentId);
    }

    /// <summary>A credit that differs from the flow is a discrepancy: the flow keeps the credit, the credit is not reconciled.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Reconcile_ReportsADiscrepancy()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaFlowDiscrepancy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var position = await client.CreatePositionAsync(config);
        var flow = await client.ImportFlowAsync(config, PagoPaSettlementTestSupport.FlowJson("F-3", 12200, (position.GetProperty("iuv").GetString()!, 12200)));
        var credit = await factory.AddBankCreditAsync(world.Tenant, 100m);

        using var response = await client.PostJsonAsync($"{Flows}/{flow.Id()}/reconcile", new { bank_statement_line_id = credit });
        using var board = await client.GetAtAsync(Reconciliation + "/board");

        var data = await response.HubDataAsync();
        Assert.Equal("discrepancy", data.GetProperty("reconciliation_status").GetString());
        Assert.Equal(-2200, data.GetProperty("discrepancy_cents").GetInt64());
        Assert.Equal(credit.ToString(), data.GetProperty("matched_bank_transaction_id").GetString());
        Assert.Contains("differs from the flow by -2200 cents", data.GetProperty("discrepancy_notes")[0].GetString(), StringComparison.Ordinal);
        Assert.False((await factory.ReadBankLineAsync(credit)).Reconciled);
        var listed = Assert.Single((await board.HubDataAsync()).GetProperty("bank_credits").EnumerateArray());
        Assert.Equal(flow.Id(), listed.GetProperty("matched_flow_id").GetString());
        Assert.Equal(10000, listed.GetProperty("amount_cents").GetInt64());
    }

    /// <summary>A flow whose lines are not all known is matched with the credit but not closed, and a flow without a credit keeps its discrepancy.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Reconcile_KeepsAFlowOpenWhileSomethingIsUnknown()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaFlowOpen");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var unknownLine = await client.ImportFlowAsync(config, PagoPaSettlementTestSupport.FlowJson("F-4", 300, ("NOBODYIUV02", 300)));
        var lonely = await client.ImportFlowAsync(config, PagoPaSettlementTestSupport.FlowJson("F-5", 700, ("NOBODYIUV03", 700)));
        _ = await factory.AddBankCreditAsync(world.Tenant, 3m, reference: "IUR-F-4");

        using var matched = await client.PostJsonAsync($"{Flows}/{unknownLine.Id()}/reconcile", new { });
        using var noCredit = await client.PostJsonAsync($"{Flows}/{lonely.Id()}/reconcile", new { });

        var open = await matched.HubDataAsync();
        Assert.Equal("matched_iur", open.GetProperty("reconciliation_status").GetString());
        Assert.Contains("matches no debt position", open.GetProperty("discrepancy_notes")[0].GetString(), StringComparison.Ordinal);
        var alone = await noCredit.HubDataAsync();
        Assert.Equal("discrepancy", alone.GetProperty("reconciliation_status").GetString());
        Assert.Equal(JsonValueKind.Null, alone.GetProperty("matched_bank_transaction_id").ValueKind);
        Assert.Contains("matches no debt position", alone.GetProperty("discrepancy_notes")[0].GetString(), StringComparison.Ordinal);
    }

    /// <summary>A credit that is not one of the company, is a debit, or already belongs to another flow is refused, and so is a flow that does not exist.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Reconcile_RefusesWhatCannotBeMatched()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaFlowRefused");
        var stranger = await factory.SeedInvoicingWorldAsync("PagoPaFlowRefusedOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var first = await client.ImportFlowAsync(config, PagoPaSettlementTestSupport.FlowJson("F-6", 100, ("NOBODYIUV04", 100)));
        var second = await client.ImportFlowAsync(config, PagoPaSettlementTestSupport.FlowJson("F-7", 100, ("NOBODYIUV05", 100)));
        var credit = await factory.AddBankCreditAsync(world.Tenant, 1m);
        var debit = await factory.AddBankCreditAsync(world.Tenant, 1m, BankingDebit);
        var foreign = await factory.AddBankCreditAsync(stranger.Tenant, 1m);
        using var taken = await client.PostJsonAsync($"{Flows}/{first.Id()}/reconcile", new { bank_statement_line_id = credit });
        _ = await taken.HubDataAsync();

        using var reused = await client.PostJsonAsync($"{Flows}/{second.Id()}/reconcile", new { bank_statement_line_id = credit });
        using var asDebit = await client.PostJsonAsync($"{Flows}/{second.Id()}/reconcile", new { bank_statement_line_id = debit });
        using var otherCompany = await client.PostJsonAsync($"{Flows}/{second.Id()}/reconcile", new { bank_statement_line_id = foreign });
        using var unknownLine = await client.PostJsonAsync($"{Flows}/{second.Id()}/reconcile", new { bank_statement_line_id = Guid.NewGuid() });
        using var typed = await client.PostJsonAsync($"{Flows}/{second.Id()}/reconcile", new { bank_statement_line_id = "x" });
        using var unknownFlow = await client.PostJsonAsync($"{Flows}/{Guid.NewGuid()}/reconcile", new { });
        using var unknownShow = await client.GetAtAsync($"{Flows}/{Guid.NewGuid()}");

        foreach (var response in new[] { reused, asDebit, otherCompany, unknownLine, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("bank_statement_line_id"));
        }

        Assert.Equal(HttpStatusCode.NotFound, unknownFlow.StatusCode);
        Assert.Equal("pagopa_fdr_flow_not_found", (await unknownFlow.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknownShow.StatusCode);
    }

    /// <summary>The manual reconciliation names the flow in its body; without a flow it is not found, and a flow that does not exist is a field error.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Manual_ReconcilesTheFlowOfTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaFlowManual");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var position = await client.CreatePositionAsync(config);
        var flow = await client.ImportFlowAsync(config, PagoPaSettlementTestSupport.FlowJson("F-8", 12200, (position.GetProperty("iuv").GetString()!, 12200)));
        var credit = await factory.AddBankCreditAsync(world.Tenant, 122m);

        using var manual = await client.PostJsonAsync(Reconciliation + "/manual", new { fdr_flow_id = flow.Id(), bank_statement_line_id = credit });
        using var withoutFlow = await client.PostJsonAsync(Reconciliation + "/manual", new { });
        using var withoutBody = await client.PostAsync(new Uri(Reconciliation + "/manual", UriKind.Relative), content: null);
        using var unknown = await client.PostJsonAsync(Reconciliation + "/manual", new { fdr_flow_id = Guid.NewGuid() });
        using var typed = await client.PostJsonAsync(Reconciliation + "/manual", new { fdr_flow_id = "x" });

        var data = await manual.HubDataAsync();
        Assert.Equal("reconciled_ledger", data.GetProperty("reconciliation_status").GetString());
        Assert.Equal(credit.ToString(), data.GetProperty("matched_bank_transaction_id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, withoutFlow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, withoutBody.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).HasError("fdr_flow_id"));
        Assert.True((await typed.ReadJsonAsync()).HasError("fdr_flow_id"));
    }

    /// <summary>The board lists what is still open, and what is closed leaves it.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Board_ListsWhatIsOpen()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaBoard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var open = await client.CreatePositionAsync(config);
        var paid = await client.CreatePositionAsync(config, body => body["amount_cents"] = 5000);
        var draft = await client.CreatePositionAsync(config);
        using var published = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { open.Id(), paid.Id() } });
        _ = await published.HubDataAsync();
        using var receipt = await client.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, paid.GetProperty("iuv").GetString()!, 5000));
        _ = await receipt.HubDataAsync(HttpStatusCode.Created);
        var flow = await client.ImportFlowAsync(config, PagoPaSettlementTestSupport.FlowJson("F-9", 5000, (paid.GetProperty("iuv").GetString()!, 5000)));
        var credit = await factory.AddBankCreditAsync(world.Tenant, 50m, reference: "IUR-F-9");
        _ = await factory.AddBankCreditAsync(world.Tenant, 7m, BankingDebit);

        using var before = await client.GetAtAsync(Reconciliation + "/board");
        using var reconciled = await client.PostJsonAsync($"{Flows}/{flow.Id()}/reconcile", new { });
        _ = await reconciled.HubDataAsync();
        using var after = await client.GetAtAsync(Reconciliation + "/board");

        var first = await before.HubDataAsync();
        Assert.Equal(open.Id(), Assert.Single(first.GetProperty("open_positions").EnumerateArray()).Id());
        Assert.NotEqual(draft.Id(), open.Id());
        Assert.Equal("matched", Assert.Single(first.GetProperty("pending_receipts").EnumerateArray()).GetProperty("reconciliation_status").GetString());
        Assert.Equal(flow.Id(), Assert.Single(first.GetProperty("open_flows").EnumerateArray()).Id());
        Assert.Equal(credit.ToString(), Assert.Single(first.GetProperty("bank_credits").EnumerateArray()).Id());
        var closed = await after.HubDataAsync();
        Assert.Equal(0, closed.GetProperty("pending_receipts").GetArrayLength());
        Assert.Equal(0, closed.GetProperty("open_flows").GetArrayLength());
        Assert.Equal(0, closed.GetProperty("bank_credits").GetArrayLength());
        Assert.Equal(open.Id(), Assert.Single(closed.GetProperty("open_positions").EnumerateArray()).Id());
    }

    /// <summary>The routes need the PagoPA module and a signed in user, and the flows of another company are invisible.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Flows_NeedTheModuleAndStayInTheCompany()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaFlowAccess");
        var stranger = await factory.SeedInvoicingWorldAsync("PagoPaFlowStranger");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(stranger.OwnerEmail);
        var config = await owner.CreateConfigAsync();
        var flow = await owner.ImportFlowAsync(config, PagoPaSettlementTestSupport.FlowJson("F-10", 100, ("NOBODYIUV06", 100)));
        using var denied = await factory.CreateBearerClientAsync(await factory.AddPagoPaDeniedMemberAsync(world.Tenant));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var deniedList = await denied.GetAtAsync(Flows);
        using var deniedShow = await denied.GetAtAsync($"{Flows}/{flow.Id()}");
        using var deniedImport = await denied.PostJsonAsync(Flows + "/import", new { config_id = config, payload = "{}" });
        using var deniedReconcile = await denied.PostJsonAsync($"{Flows}/{flow.Id()}/reconcile", new { });
        using var deniedManual = await denied.PostJsonAsync(Reconciliation + "/manual", new { });
        using var deniedBoard = await denied.GetAtAsync(Reconciliation + "/board");
        using var anonymousBoard = await anonymous.GetAtAsync(Reconciliation + "/board");
        using var strangerShow = await other.GetAtAsync($"{Flows}/{flow.Id()}");
        using var strangerList = await other.GetAtAsync(Flows);
        using var strangerReconcile = await other.PostJsonAsync($"{Flows}/{flow.Id()}/reconcile", new { });

        foreach (var response in new[] { deniedList, deniedShow, deniedImport, deniedReconcile, deniedManual, deniedBoard })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousBoard.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerReconcile.StatusCode);
        Assert.Empty((await strangerList.HubDataAsync()).EnumerateArray());
    }
}
