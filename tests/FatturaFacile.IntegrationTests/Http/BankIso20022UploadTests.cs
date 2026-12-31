// <copyright file="BankIso20022UploadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.Pain001TestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BankIso20022UploadTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Upload_OfACamtStatement_StoresItAndAnswers201()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankUploadCamt");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString()), CamtEntry.Debit(5m, "fee"));

        using var response = await client.UploadStatementAsync(UploadPath, xml);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("statement", data.GetProperty("type").GetString());
        var statement = data.GetProperty("statement");
        Assert.Equal(("camt053", 2, 1), (statement.GetProperty("source_format").GetString(), statement.GetProperty("total_entries").GetInt32(), statement.GetProperty("reconciled_entries").GetInt32()));
        Assert.Equal(System.Text.Json.JsonValueKind.Null, data.GetProperty("status_report").ValueKind);
        using var list = await client.GetAtAsync(BankingTestSupport.StatementsRoot);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Upload_WithAutoReconcileOff_ReconcilesNothing()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankUploadOff");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.UploadStatementAsync(UploadPath, BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "x")), autoReconcile: "false");

        Assert.Equal(0, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("statement").GetProperty("reconciled_entries").GetInt32());
    }

    [Fact]
    public async Task Upload_OfAStatusReport_SummarisesItAndAnswers200()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankUploadPain002");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.UploadStatementAsync(UploadPath, StatusReport);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("status_report", data.GetProperty("type").GetString());
        var report = data.GetProperty("status_report");
        Assert.Equal(("STS-1", "FF2026", "PART", 1, 1, 0), (report.GetProperty("message_id").GetString(), report.GetProperty("original_message_id").GetString(), report.GetProperty("group_status").GetString(), report.GetProperty("accepted").GetInt32(), report.GetProperty("rejected").GetInt32(), report.GetProperty("pending").GetInt32()));
        Assert.Equal("AC04", report.GetProperty("transactions")[1].GetProperty("reason_code").GetString());
        using var list = await client.GetAtAsync(BankingTestSupport.StatementsRoot);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Theory]
    [InlineData("pain001.xml", CreditTransferFile, "payment_initiation_file")]
    [InlineData("broken.xml", "<broken", "invalid_camt_file")]
    [InlineData("cbi.xml", "CBI FLAT FILE", "unsupported_statement_format")]
    public async Task Upload_OfAFileThatIsNotAcceptedAnswers422(string fileName, string content, string code)
    {
        var world = await factory.SeedPurchasesWorldAsync("BankUploadBad" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.UploadStatementAsync(UploadPath, content, fileName);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Upload_OfASecondCopyOfTheSameStatement_Answers422()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankUploadDuplicate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "dup"));

        using var first = await client.UploadStatementAsync(UploadPath, xml);
        using var second = await client.UploadStatementAsync(UploadPath, xml);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal("duplicate_bank_statement", (await second.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Upload_RejectsAMissingFileAWrongExtensionABadFlagAndAnyPaymentBatch()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankUploadInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var none = await client.PostAsync(new Uri(UploadPath, UriKind.Relative), new MultipartFormDataContent().Readable());
        using var extension = await client.UploadStatementAsync(UploadPath, "<a/>", "statement.txt");
        using var flag = await client.UploadStatementAsync(UploadPath, StatusReport, autoReconcile: "maybe");
        using var batch = await client.PostAsync(new Uri(UploadPath, UriKind.Relative), new MultipartFormDataContent { { new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(StatusReport)), "file", "r.xml" }, { new StringContent(Guid.NewGuid().ToString()), "payment_batch_id" } });
        using var badBatch = await client.PostAsync(new Uri(UploadPath, UriKind.Relative), new MultipartFormDataContent { { new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(StatusReport)), "file", "r.xml" }, { new StringContent("x"), "payment_batch_id" } });

        Assert.All(new[] { none, extension, flag, batch, badBatch }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["file"], await UsTaxTestSupport.UsTaxErrorKeysAsync(none));
        Assert.Equal(["file"], await UsTaxTestSupport.UsTaxErrorKeysAsync(extension));
        Assert.Equal(["auto_reconcile"], await UsTaxTestSupport.UsTaxErrorKeysAsync(flag));
        Assert.Equal(["payment_batch_id"], await UsTaxTestSupport.UsTaxErrorKeysAsync(batch));
        Assert.Equal(["payment_batch_id"], await UsTaxTestSupport.UsTaxErrorKeysAsync(badBatch));
    }

    [Fact]
    public async Task Upload_StoresTheStatementUnderTheTenantOfTheUploader()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankUploadTenant");
        var other = await factory.SeedPurchasesWorldAsync("BankUploadTenantOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "iso"));

        using var upload = await client.UploadStatementAsync(UploadPath, xml);
        var id = (await upload.ReadJsonAsync()).GetProperty("data").GetProperty("statement").GetProperty("id").GetString();
        using var theirs = await intruder.GetAtAsync($"{BankingTestSupport.StatementsRoot}/{id}");
        using var theirList = await intruder.GetAtAsync(BankingTestSupport.StatementsRoot);
        using var sameFile = await intruder.UploadStatementAsync(UploadPath, xml);

        Assert.Equal(HttpStatusCode.NotFound, theirs.StatusCode);
        Assert.Equal(0, (await theirList.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.Created, sameFile.StatusCode);
    }

    [Fact]
    public async Task Upload_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankUploadIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "upload-" + Guid.NewGuid().ToString("N");
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "idem"));

        using var first = await client.UploadStatementAsync(UploadPath, xml, idempotencyKey: key);
        using var replay = await client.UploadStatementAsync(UploadPath, xml, idempotencyKey: key);
        using var list = await client.GetAtAsync(BankingTestSupport.StatementsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }
}
