// <copyright file="TreasurySddCollectionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The SEPA Direct Debit notices, collection batches and SEDA alignment.</summary>
/// <param name="factory">The API host.</param>
public sealed class TreasurySddCollectionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Sdd = "/api/v1/treasury/sdd";
    private const string Accounts = "/api/v1/treasury/bank-accounts";
    private const string DebtorIban = "IT60X0542811101000000123456";
    private const string CreditorIban = "CH9300762011623852957";
    private const string CreditorId = "IT66ZZZA1B2C3D4E5F6G7H8";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    private static DateOnly CollectionDate => TargetCalendar.AddBusinessDays(Today, 20);

    [Fact]
    public async Task Batch_GoesFromNoticeToSettlement()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrSddFlow");
        var bankLedger = await factory.AddLedgerAccountAsync(world.Tenant, "1052", "asset");
        var customers = await factory.AddLedgerAccountAsync(world.Tenant, "1401", "asset");
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Acme Srl", DebtorIban);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "SD-1", Today.AddDays(-20), Today.AddDays(1), 122m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var configure = await client.PutAsJsonAsync("/api/v1/settings/preferences/banking", new { ledger_defaults = new { sdd_receivables_account_code = "1401" } });
        var bank = await OpenBankAsync(client, bankLedger);
        var mandate = await MandateAsync(client, customer, "RUM-1");
        var date = CollectionDate.Day();

        var candidate = await SingleAsync(client, $"{Sdd}/candidates?collection_date={date}&scheme=CORE&customer_id={customer}");
        var receivable = candidate.GetProperty("receivable_item_id").GetString()!;
        var form = new { bank_account_id = bank, scheme = "CORE", collection_date = date, receivable_item_ids = new[] { receivable }, creditor_identifier = CreditorId };
        using var notNotified = await client.PostAsJsonAsync($"{Sdd}/batches", form);
        using var tooLate = await client.PostAsJsonAsync($"{Sdd}/prenotifications", new { receivable_item_id = receivable, collection_date = Today.AddDays(2).Day(), channel = "document" });
        using var emailed = await client.PostAsJsonAsync($"{Sdd}/prenotifications", new { receivable_item_id = receivable, collection_date = date });
        using var generated = await client.PostAsJsonAsync($"{Sdd}/prenotifications/generate", new { collection_date = date, scheme = "CORE", channel = "document" });
        using var notices = await client.GetAtAsync($"{Sdd}/prenotifications?mandate_id={mandate}");
        using var badCreditor = await client.PostAsJsonAsync($"{Sdd}/batches", new { bank_account_id = bank, scheme = "CORE", collection_date = date, receivable_item_ids = new[] { receivable } });
        using var created = await client.PostAsJsonAsync($"{Sdd}/batches", form);
        var batch = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Sdd}/batches/{batch.Id()}";
        using var busy = await client.PostAsJsonAsync($"{Sdd}/batches", form);
        using var noFile = await client.GetAtAsync(path + "/download");
        using var early = await client.PostEmptyAsync(path + "/settle");
        using var exported = await client.PostEmptyAsync(path + "/export");
        using var again = await client.PostEmptyAsync(path + "/export");
        using var file = await client.GetAtAsync(path + "/download");
        using var submitted = await client.PostEmptyAsync(path + "/submit");
        using var cancel = await client.PostEmptyAsync(path + "/cancel");
        using var settled = await client.PostEmptyAsync(path + "/settle");
        using var replay = await client.PostEmptyAsync(path + "/settle");
        using var listed = await client.GetAtAsync($"{Sdd}/batches?status=settled");
        using var shown = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.OK, configure.StatusCode);
        Assert.False(candidate.GetProperty("notice_valid").GetBoolean());
        Assert.Equal("treasury_sdd_prenotification_missing", (await notNotified.ReadJsonAsync()).RuleCode());
        Assert.Equal("treasury_sdd_notice_too_late", (await tooLate.ReadJsonAsync()).RuleCode());
        Assert.Equal("failed", Text((await emailed.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(1, (await generated.ReadJsonAsync()).GetProperty("data").GetProperty("sent").GetInt32());
        Assert.Equal(2, (await notices.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("treasury_sdd_creditor_id_invalid", (await badCreditor.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("draft", 1, 122m), (Text(batch, "status"), batch.GetProperty("items_count").GetInt32(), batch.GetProperty("total_amount").AsDecimal()));
        Assert.Equal("treasury_sdd_receivable_not_collectable", (await busy.ReadJsonAsync()).RuleCode());
        Assert.Equal("treasury_sdd_batch_not_exported", (await noFile.ReadJsonAsync()).RuleCode());
        Assert.Equal("treasury_sdd_batch_not_submitted", (await early.ReadJsonAsync()).RuleCode());
        Assert.Equal("exported", Text((await exported.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        var xml = await file.Content.ReadAsStringAsync();
        Assert.Contains("RUM-1", xml, StringComparison.Ordinal);
        Assert.Equal("submitted", Text((await submitted.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("treasury_sdd_batch_sent", (await cancel.ReadJsonAsync()).RuleCode());
        var done = (await settled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("settled", "collected"), (Text(done, "status"), Text(done.GetProperty("items")[0], "status")));
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(122m, await factory.NetDebitAsync(bankLedger));
        Assert.Equal(-122m, await factory.NetDebitAsync(customers));
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, "sdd_collection_item"));
    }

    [Fact]
    public async Task Cancel_GivesTheMandateBack_AndSedaAlignsIt()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrSddSeda");
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Beta Srl", DebtorIban);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "SD-2", Today.AddDays(-20), Today.AddDays(1), 50m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client, ledger: null);
        var mandate = await MandateAsync(client, customer, "RUM-2");
        var mandatePath = $"{Sdd}/mandates/{mandate}";
        var date = CollectionDate.Day();
        var receivable = (await SingleAsync(client, $"{Sdd}/candidates?collection_date={date}&scheme=CORE")).GetProperty("receivable_item_id").GetString()!;

        using var created = await client.PostAsJsonAsync($"{Sdd}/batches", new
        {
            bank_account_id = bank,
            scheme = "CORE",
            collection_date = date,
            receivable_item_ids = new[] { receivable },
            creditor_identifier = CreditorId,
            waive_prenotification = true,
        });
        var path = $"{Sdd}/batches/{(await created.ReadJsonAsync()).GetProperty("data").Id()}";
        using var exported = await client.PostEmptyAsync(path + "/export");
        var used = (await (await client.GetAtAsync(mandatePath)).ReadJsonAsync()).GetProperty("data");
        using var cancelled = await client.PostEmptyAsync(path + "/cancel");
        var restored = (await (await client.GetAtAsync(mandatePath)).ReadJsonAsync()).GetProperty("data");

        using var modification = await client.PostAsJsonAsync(mandatePath + "/seda", new { type = "modification" });
        using var activation = await client.PostAsJsonAsync(mandatePath + "/seda", new { type = "activation" });
        var request = (await activation.ReadJsonAsync()).GetProperty("data");
        using var download = await client.GetAtAsync($"{Sdd}/seda-messages/{request.Id()}/download");
        using var nothing = await client.PostAsJsonAsync($"{Sdd}/seda-responses", new { });
        using var badFile = await UploadAsync(client, "<Document/>");
        using var report = await UploadAsync(client, $"<Document><MndtAccptncRpt><UndrlygAccptncDtls><OrgnlMsgInf><MsgId>{Text(request, "reference")}</MsgId></OrgnlMsgInf><AccptncRslt><Accptd>true</Accptd></AccptncRslt></UndrlygAccptncDtls><UndrlygAccptncDtls><OrgnlMsgId>NOPE</OrgnlMsgId></UndrlygAccptncDtls></MndtAccptncRpt></Document>");
        using var manual = await client.PostAsJsonAsync($"{Sdd}/seda-responses", new { message_id = request.Id(), accepted = false, code = "MD01" });
        using var messages = await client.GetAtAsync($"{Sdd}/seda-messages?mandate_id={mandate}");
        using var confirmed = await client.GetAtAsync(mandatePath);
        using var noDocument = await client.GetAtAsync(mandatePath + "/document");
        using var upload = new MultipartFormDataContent { { new ByteArrayContent("%PDF-test"u8.ToArray()), "document", "mandate.pdf" } };
        using var attached = await client.PostAsync(new Uri(mandatePath + "/document", UriKind.Relative), upload);
        using var document = await client.GetAtAsync(mandatePath + "/document");

        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
        Assert.Equal((1, "RCUR"), (used.GetProperty("collections_count").GetInt32(), Text(used, "next_sequence_type")));
        Assert.Equal("cancelled", Text((await cancelled.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal((0, "FRST"), (restored.GetProperty("collections_count").GetInt32(), Text(restored, "next_sequence_type")));
        Assert.Equal("treasury_sdd_seda_not_allowed", (await modification.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Created, activation.StatusCode);
        Assert.Contains("MndtInitnReq", await download.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        (await nothing.ReadJsonAsync()).AssertErrors("file", "message_id");
        Assert.Equal("treasury_sdd_seda_file_invalid", (await badFile.ReadJsonAsync()).RuleCode());
        var imported = (await report.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((1, 0, "NOPE"), (imported.GetProperty("accepted").GetInt32(), imported.GetProperty("rejected").GetInt32(), imported.GetProperty("unmatched")[0].GetString()));
        Assert.Equal("accepted", Text((await manual.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(2, (await messages.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("confirmed", Text((await confirmed.ReadJsonAsync()).GetProperty("data"), "seda_status"));
        Assert.Equal("treasury_sdd_no_document", (await noDocument.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.OK, attached.StatusCode);
        Assert.Equal("%PDF-test", await document.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Forms_AreRefused_AndTheRoutesAreGuarded()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrSddGuard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var candidates = await client.GetAtAsync($"{Sdd}/candidates?customer_id=x");
        using var notice = await client.PostAsJsonAsync($"{Sdd}/prenotifications", new { });
        using var run = await client.PostAsJsonAsync($"{Sdd}/prenotifications/generate", new { collection_date = Today.Day(), channel = "fax" });
        using var batch = await client.PostAsJsonAsync($"{Sdd}/batches", new { cbi_cuc = "1", receivable_item_ids = new[] { "x" } });
        using var missing = await client.GetAtAsync($"{Sdd}/batches/{Guid.NewGuid()}");
        using var missingMessage = await client.GetAtAsync($"{Sdd}/seda-messages/{Guid.NewGuid()}/download");
        using var deniedList = await denied.GetAtAsync($"{Sdd}/batches");
        using var readerWrite = await reader.PostEmptyAsync($"{Sdd}/batches/{Guid.NewGuid()}/export");

        (await candidates.ReadJsonAsync()).AssertErrors("collection_date", "scheme", "customer_id");
        (await notice.ReadJsonAsync()).AssertErrors("receivable_item_id", "collection_date");
        (await run.ReadJsonAsync()).AssertErrors("collection_date", "scheme", "channel");
        (await batch.ReadJsonAsync()).AssertErrors("bank_account_id", "scheme", "collection_date", "cbi_cuc", "receivable_item_ids.0");
        Assert.Equal("treasury_sdd_batch_not_found", (await missing.ReadJsonAsync()).RuleCode());
        Assert.Equal("treasury_sdd_seda_message_not_found", (await missingMessage.ReadJsonAsync()).RuleCode());
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (deniedList.StatusCode, readerWrite.StatusCode));
    }

    private static string? Text(JsonElement row, string name) => row.GetProperty(name).GetString();

    private static async Task<JsonElement> SingleAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        return Assert.Single((await response.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    private static async Task<string> OpenBankAsync(HttpClient client, Guid? ledger)
    {
        using var response = await client.PostAsJsonAsync(Accounts, new { bank_name = "Bank", iban = CreditorIban, currency = "EUR", gl_account_id = ledger });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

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
        using var form = new MultipartFormDataContent { { new ByteArrayContent(Encoding.UTF8.GetBytes(xml)), "file", "report.xml" } };
        return await client.PostAsync(new Uri($"{Sdd}/seda-responses", UriKind.Relative), form);
    }
}
