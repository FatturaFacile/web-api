// <copyright file="BankIso20022Tests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BankIso20022Tests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = BankingTestSupport.Iso20022Root + "/import";

    [Fact]
    public async Task Import_ReturnsTheSummaryOfTheImport()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankIsoImport");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString()), CamtEntry.Debit(5m, "x"));

        using var response = await client.UploadStatementAsync(Path, xml);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("camt053", "EUR", 2, 0, 1), (data.GetProperty("format").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("entries").GetInt32(), data.GetProperty("duplicates").GetInt32(), data.GetProperty("reconciled").GetInt32()));
        Assert.Equal((100m, 150m), (data.GetProperty("opening_balance").AsDecimal(), data.GetProperty("closing_balance").AsDecimal()));
        Assert.NotEqual(Guid.Empty.ToString(), data.GetProperty("statement_id").GetString());
    }

    [Fact]
    public async Task Import_WithAutoReconcileOff_ReconcilesNothing()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankIsoOff");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString()));

        using var response = await client.UploadStatementAsync(Path, xml, autoReconcile: "0");

        Assert.Equal(0, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("reconciled").GetInt32());
    }

    [Theory]
    [InlineData("statement.xml", "<broken")]
    [InlineData("statement.txt", "<a/>")]
    [InlineData("statement.xml", "CBI FLAT FILE")]
    public async Task Import_OfAnInvalidFile_IsRejectedWith422(string fileName, string content)
    {
        var world = await factory.SeedPurchasesWorldAsync("BankIsoBad" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.UploadStatementAsync(Path, content, fileName);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Import_WithoutAFile_IsRejectedWith422()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankIsoNoFile");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsync(new Uri(Path, UriKind.Relative), new MultipartFormDataContent().Readable());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("file"));
    }
}
