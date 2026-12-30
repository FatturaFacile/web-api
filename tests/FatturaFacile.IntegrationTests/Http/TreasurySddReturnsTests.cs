// <copyright file="TreasurySddReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The returned direct debits: a single return, a pain.002 import, the listing and the guards.</summary>
/// <param name="factory">The API host.</param>
public sealed class TreasurySddReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Sdd = "/api/v1/treasury/sdd";
    private const string Returns = Sdd + "/returns";
    private const string DebtorIban = "IT60X0542811101000000123456";
    private const string CreditorIban = "CH9300762011623852957";
    private const string CreditorId = "IT66ZZZA1B2C3D4E5F6G7H8";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Returns_AreRecordedOneByOne_AndImportedFromAReport()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrSddRet");
        var bankLedger = await factory.AddLedgerAccountAsync(world.Tenant, "1052", "asset");
        _ = await factory.AddLedgerAccountAsync(world.Tenant, "1401", "asset");
        var first = await factory.AddRibaCustomerAsync(world.Tenant, "Acme Srl", DebtorIban);
        var second = await factory.AddRibaCustomerAsync(world.Tenant, "Beta Srl", DebtorIban);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, first, "SR-1", Today.AddDays(-20), Today.AddDays(1), 122m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, second, "SR-2", Today.AddDays(-20), Today.AddDays(1), 61m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var configure = await client.PutAsJsonAsync("/api/v1/settings/preferences/banking", new { ledger_defaults = new { sdd_receivables_account_code = "1401" } });
        using var account = await client.PostAsJsonAsync("/api/v1/treasury/bank-accounts", new { bank_name = "Bank", iban = CreditorIban, currency = "EUR", gl_account_id = bankLedger });
        var bank = (await account.ReadJsonAsync()).GetProperty("data").Id();
        _ = await MandateAsync(client, first, "RUM-R1");
        _ = await MandateAsync(client, second, "RUM-R2");
        var date = TargetCalendar.AddBusinessDays(Today, 20).Day();
        using var candidates = await client.GetAtAsync($"{Sdd}/candidates?collection_date={date}&scheme=CORE");
        var receivables = (await candidates.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(c => c.GetProperty("receivable_item_id").GetString()!).ToArray();
        using var created = await client.PostAsJsonAsync($"{Sdd}/batches", new { bank_account_id = bank, scheme = "CORE", collection_date = date, receivable_item_ids = receivables, creditor_identifier = CreditorId, waive_prenotification = true });
        var path = $"{Sdd}/batches/{(await created.ReadJsonAsync()).GetProperty("data").Id()}";
        using var exported = await client.PostEmptyAsync(path + "/export");
        using var submitted = await client.PostEmptyAsync(path + "/submit");
        using var settled = await client.PostEmptyAsync(path + "/settle");
        var items = (await settled.ReadJsonAsync()).GetProperty("data").GetProperty("items").EnumerateArray().ToList();
        var toRecord = items[0];
        var toImport = items[1];
        var endToEnd = toImport.GetProperty("end_to_end_id").GetString();

        using var recorded = await client.PostAsJsonAsync(Returns, new { collection_item_id = toRecord.Id(), reason_code = "AM04", description = "No funds", value_date = Today.Day() });
        using var repeated = await client.PostAsJsonAsync(Returns, new { collection_item_id = toRecord.Id(), reason_code = "AM04" });
        using var imported = await UploadAsync(client, Report(endToEnd!, "AC04", "NOT-A-DEBIT"));
        using var replay = await UploadAsync(client, Report(endToEnd!, "AC04", "NOT-A-DEBIT"));
        using var listed = await client.GetAtAsync(Returns);
        var row = (await recorded.ReadJsonAsync()).GetProperty("data");
        var result = (await imported.ReadJsonAsync()).GetProperty("data");
        var again = (await replay.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, configure.StatusCode);
        Assert.Equal(HttpStatusCode.OK, settled.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        Assert.Equal(("AM04", "No funds"), (row.GetProperty("reason_code").GetString(), row.GetProperty("reason_description").GetString()));
        // Recording the same debit again books nothing: the return already on file is answered
        Assert.Equal(HttpStatusCode.Created, repeated.StatusCode);
        Assert.Equal(row.Id(), (await repeated.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.OK, imported.StatusCode);
        Assert.Equal((1, 0, "NOT-A-DEBIT"), (result.GetProperty("processed").GetInt32(), result.GetProperty("already_processed").GetInt32(), result.GetProperty("unmatched")[0].GetString()));
        Assert.Equal((0, 1), (again.GetProperty("processed").GetInt32(), again.GetProperty("already_processed").GetInt32()));
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0m, await factory.NetDebitAsync(bankLedger));
    }

    [Fact]
    public async Task Returns_RefuseInvalidInput_AndAreGuarded()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrSddRetBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);

        using var empty = await client.PostAsJsonAsync(Returns, new { });
        using var bad = await client.PostAsJsonAsync(Returns, new { collection_item_id = Guid.NewGuid(), reason_code = "x", bank_fee = -1 });
        using var unknown = await client.PostAsJsonAsync(Returns, new { collection_item_id = Guid.NewGuid(), reason_code = "AM04" });
        using var noFile = await client.PostAsync(new Uri(Returns + "/import", UriKind.Relative), new MultipartFormDataContent().Readable());
        using var notXml = await UploadAsync(client, "plain text");
        using var readerWrite = await reader.PostAsJsonAsync(Returns, new { });
        using var readerImport = await UploadAsync(reader, "<Document/>");
        using var deniedList = await denied.GetAtAsync(Returns);
        using var list = await client.GetAtAsync(Returns);

        (await empty.ReadJsonAsync()).AssertErrors("collection_item_id", "reason_code");
        (await bad.ReadJsonAsync()).AssertErrors("reason_code", "bank_fee");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        (await noFile.ReadJsonAsync()).AssertErrors("file");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notXml.StatusCode);
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (readerWrite.StatusCode, readerImport.StatusCode, deniedList.StatusCode));
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    private static string Report(string endToEnd, string reason, string unknown) =>
        "<Document><CstmrPmtStsRpt><GrpHdr><MsgId>RET-1</MsgId></GrpHdr><OrgnlGrpInfAndSts><OrgnlMsgId>BATCH</OrgnlMsgId><GrpSts>PART</GrpSts></OrgnlGrpInfAndSts>"
        + "<OrgnlPmtInfAndSts>"
        + $"<TxInfAndSts><OrgnlEndToEndId>{endToEnd}</OrgnlEndToEndId><TxSts>RJCT</TxSts><StsRsnInf><Rsn><Cd>{reason}</Cd></Rsn></StsRsnInf></TxInfAndSts>"
        + $"<TxInfAndSts><OrgnlEndToEndId>{unknown}</OrgnlEndToEndId><TxSts>RJCT</TxSts><StsRsnInf><Rsn><Cd>MD01</Cd></Rsn></StsRsnInf></TxInfAndSts>"
        + "</OrgnlPmtInfAndSts></CstmrPmtStsRpt></Document>";

    private static async Task<string> MandateAsync(HttpClient client, Guid customer, string reference)
    {
        using var response = await client.PostAsJsonAsync($"{Sdd}/mandates", new
        {
            customer_id = customer,
            mandate_reference = reference,
            scheme = "CORE",
            signature_date = Today.Day(),
            debtor_name = "Debtor",
            debtor_iban = DebtorIban,
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string xml)
    {
        using var form = new MultipartFormDataContent { { new ByteArrayContent(Encoding.UTF8.GetBytes(xml)), "file", "pain002.xml" } };
        return await client.PostAsync(new Uri($"{Returns}/import", UriKind.Relative), form);
    }
}
